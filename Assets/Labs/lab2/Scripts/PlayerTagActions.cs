using UnityEngine;
using TMPro;

public class PlayerTagActions : MonoBehaviour
{
    public Transform respawnPoint;
    public TMP_Text statusText;

    public int fontSize = 64;
    public float yOffset = 40f;

    bool inDanger;
    bool inGoal;

    void OnTriggerEnter(Collider other) => SetState(other.gameObject, true);
    void OnTriggerExit(Collider other) => SetState(other.gameObject, false);

    void OnCollisionEnter(Collision col) => SetState(col.gameObject, true);
    void OnCollisionExit(Collision col) => SetState(col.gameObject, false);

    void SetState(GameObject other, bool inside)
    {
        if (other.CompareTag("Danger"))
        {
            inDanger = inside;
            if (inside)
            {
                var rb = GetComponent<Rigidbody>();
                if (rb) rb.linearVelocity = Vector3.zero;
                if (respawnPoint) transform.position = respawnPoint.position;
            }
            UpdateText();
            return;
        }

        if (other.CompareTag("Goal"))
        {
            inGoal = inside;
            UpdateText();
            return;
        }

        if (inside && other.CompareTag("Pickup"))
        {
            Destroy(other);
        }
    }

    void UpdateText()
    {
        string msg = inDanger ? "НЕБЕЗПЕКА" : (inGoal ? "ФІНІШ" : "");
        if (statusText) statusText.text = msg;
    }

    void OnGUI()
    {
        string msg = inDanger ? "НЕБЕЗПЕКА" : (inGoal ? "ФІНІШ" : "");
        if (string.IsNullOrEmpty(msg)) return;

        var style = new GUIStyle(GUI.skin.label);
        style.fontSize = fontSize;
        style.alignment = TextAnchor.UpperCenter;

        var rect = new Rect(0, yOffset, Screen.width, 120);

        var shadow = new GUIStyle(style);
        shadow.normal.textColor = Color.black;
        GUI.Label(new Rect(rect.x + 3, rect.y + 3, rect.width, rect.height), msg, shadow);

        style.normal.textColor = Color.white;
        GUI.Label(rect, msg, style);
    }
}
