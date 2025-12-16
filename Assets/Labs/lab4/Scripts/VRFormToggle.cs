using UnityEngine;
using UnityEngine.InputSystem;

public class VRFormToggle : MonoBehaviour
{
    public GameObject canvasRoot;              // MainFormCanvas
    public Transform head;                     // Main Camera
    public InputActionReference toggleAction;  // кнопка
    public float distance = 1.2f;
    public Vector3 offset = new Vector3(0, -0.2f, 0);

    void OnEnable()
    {
        toggleAction.action.performed += OnToggle;
        toggleAction.action.Enable();
    }

    void OnDisable()
    {
        toggleAction.action.performed -= OnToggle;
        toggleAction.action.Disable();
    }

    void OnToggle(InputAction.CallbackContext _)
    {
        bool show = !canvasRoot.activeSelf;
        canvasRoot.SetActive(show);
        if (show) Reposition();
    }

    void Reposition()
    {
        Vector3 fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        if (fwd.sqrMagnitude < 0.01f) fwd = head.forward;

        canvasRoot.transform.position = head.position + fwd * distance + offset;
        canvasRoot.transform.rotation = Quaternion.LookRotation(fwd, Vector3.up);
    }
}
