using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

public class CryptoBoardController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown pairDropdown;
    public Button refreshButton;
    public TMP_Text priceText;
    public TMP_Text updatedText;

    // Coinbase spot price endpoint
    private const string BaseUrl = "https://api.coinbase.com/v2/prices/";

    [Serializable]
    private class SpotResponse
    {
        public SpotData data;
    }

    [Serializable]
    private class SpotData
    {
        public string amount;
        public string currency;
    }

    void Awake()
    {
        if (refreshButton != null)
            refreshButton.onClick.AddListener(OnRefreshClicked);
    }

    void OnDestroy()
    {
        if (refreshButton != null)
            refreshButton.onClick.RemoveListener(OnRefreshClicked);
    }

    void Start()
    {

        OnRefreshClicked();
    }

    void OnRefreshClicked()
    {
        StartCoroutine(FetchPrice());
    }

    IEnumerator FetchPrice()
    {
        if (priceText) priceText.text = "Loading...";
        if (updatedText) updatedText.text = "";

        string pair = pairDropdown != null
            ? pairDropdown.options[pairDropdown.value].text.Trim()
            : "BTC-USD";

        string url = BaseUrl + pair + "/spot";

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                if (priceText) priceText.text = "Error: " + req.error;
                if (updatedText) updatedText.text = url;
                yield break;
            }

            string json = req.downloadHandler.text;

            SpotResponse resp;
            try
            {
                resp = JsonUtility.FromJson<SpotResponse>(json);
            }
            catch
            {
                if (priceText) priceText.text = "Error: JSON parse";
                if (updatedText) updatedText.text = json;
                yield break;
            }

            if (resp == null || resp.data == null)
            {
                if (priceText) priceText.text = "Error: empty data";
                yield break;
            }

            // форматування до 2 знаків після крапки
            string amountStr = resp.data.amount;
            if (decimal.TryParse(amountStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
                amountStr = val.ToString("0.00", CultureInfo.InvariantCulture);

            if (priceText) priceText.text = $"{pair}: {amountStr} {resp.data.currency}";
            if (updatedText) updatedText.text = "Updated: " + DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
