using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class ObjectInfoOpener : MonoBehaviour
{
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor interactor;        // твій Near-Far або Ray interactor
    public InputActionReference infoAction;    // кнопка для інфи
    public InfoPopup popupPrefab;

    public float toggleCooldown = 0.2f;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.IXRHoverInteractable currentHover;
    private InfoPopup currentPopup;
    private Transform currentTarget;
    private float lastToggleTime;

    void Awake()
    {
        if (!interactor) interactor = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor>();
    }

    void OnEnable()
    {
        interactor.hoverEntered.AddListener(OnHoverEnter);
        interactor.hoverExited.AddListener(OnHoverExit);

        infoAction.action.performed += OnInfo;
        infoAction.action.Enable();
    }

    void OnDisable()
    {
        interactor.hoverEntered.RemoveListener(OnHoverEnter);
        interactor.hoverExited.RemoveListener(OnHoverExit);

        infoAction.action.performed -= OnInfo;
        infoAction.action.Disable();
    }

    void OnHoverEnter(HoverEnterEventArgs args) => currentHover = args.interactableObject;

    void OnHoverExit(HoverExitEventArgs args)
    {
        if (currentHover == args.interactableObject) currentHover = null;
    }

    void OnInfo(InputAction.CallbackContext _)
    {


        if (currentPopup != null && currentHover == null)
        {
            CloseCurrent();
            return;
        }


        if (Time.time - lastToggleTime < toggleCooldown) return;
        lastToggleTime = Time.time;

        if (currentHover == null)
        {
            CloseCurrent();
            return;
        }

        var target = currentHover.transform;

        // Якщо вже відкрито для цього ж об'єкта — закриваємо (toggle)
        if (currentPopup != null && currentTarget == target)
        {
            CloseCurrent();
            return;
        }


        CloseCurrent();


        var info = target.GetComponentInParent<InspectInfo>();
        if (!info) return;

        currentTarget = target;
        currentPopup = Instantiate(popupPrefab);
        currentPopup.Show(info, target);
    }

    void CloseCurrent()
    {
        if (currentPopup) Destroy(currentPopup.gameObject);
        currentPopup = null;
        currentTarget = null;
    }
}
