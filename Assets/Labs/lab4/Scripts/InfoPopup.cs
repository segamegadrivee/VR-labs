using UnityEngine;
using TMPro;

public class InfoPopup : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text bodyText;

    [Header("Spawn near head")]
    public float distance = 0.7f;   // наскільки попереду обличчя
    public float upOffset = -0.05f; // трохи вниз/вгору
    public float rightOffset = 0.18f; // трохи вправо

    [Header("Rotation")]
    public bool forceFlip180 = true; // якщо текст колись стане дзеркальним

    private Transform head;

    public void Show(InspectInfo info, Transform _targetTransform)
    {
        titleText.text = info.title;
        bodyText.text = info.description;

        head = GetHead();
        if (!head)
        {
            Debug.LogError("InfoPopup: Head/Camera not found.");
            return;
        }

        PlaceNearHead();
        FaceHead();
    }

    void LateUpdate()
    {
        if (!head) return;

        // щоб попап залишався біля обличчя навіть якщо рухаєшся
        PlaceNearHead();
        FaceHead();
    }

    Transform GetHead()
    {
        if (Camera.main) return Camera.main.transform;

        // fallback: будь-яка активна камера
        var cams = Object.FindObjectsOfType<Camera>();
        foreach (var c in cams)
            if (c && c.isActiveAndEnabled && c.gameObject.activeInHierarchy)
                return c.transform;

        return null;
    }

    void PlaceNearHead()
    {
        Vector3 fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        if (fwd.sqrMagnitude < 0.0001f) fwd = head.forward;

        transform.position =
            head.position
            + fwd * distance
            + head.right * rightOffset
            + Vector3.up * upOffset;
    }

    void FaceHead()
    {
        Vector3 dir = head.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) dir = head.forward;

        Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
        if (forceFlip180) look *= Quaternion.Euler(0f, 180f, 0f);

        transform.rotation = look;
    }

    public void Close()
    {
        Destroy(gameObject);
    }
}
