using UnityEngine;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class FormData
{
    public string userName;
    public float volume;
    public bool hardcore;
}

public class FormDataController : MonoBehaviour
{
    public TMP_InputField nameField;
    public Slider volumeSlider;
    public Toggle hardcoreToggle;

    const string KEY = "lab4_form";

    void OnEnable() => Load();

    public void Save()
    {
        var data = new FormData
        {
            userName = nameField.text,
            volume = volumeSlider.value,
            hardcore = hardcoreToggle.isOn
        };

        PlayerPrefs.SetString(KEY, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(KEY)) return;

        var data = JsonUtility.FromJson<FormData>(PlayerPrefs.GetString(KEY));
        nameField.text = data.userName;
        volumeSlider.value = data.volume;
        hardcoreToggle.isOn = data.hardcore;
    }

    public void Clear()
    {
        PlayerPrefs.DeleteKey(KEY);
    }

    public void CloseForm()
    {
        transform.root.gameObject.SetActive(false); // вимикає Canvas
    }
}
