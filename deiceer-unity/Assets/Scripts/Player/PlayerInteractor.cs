using DeICEer.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeICEer.Player
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private float range = 3f;
        [SerializeField] private LayerMask mask = ~0;

        public IInteractable Current { get; private set; }
        public string CurrentPrompt => Current != null && Current.CanInteract ? Current.Prompt : string.Empty;

        private void Awake()
        {
            if (viewCamera == null) viewCamera = GetComponentInChildren<Camera>();
        }

        private void Update()
        {
            Current = null;
            if (viewCamera == null) return;

            var ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            if (Physics.Raycast(ray, out var hit, range, mask, QueryTriggerInteraction.Collide))
            {
                Current = hit.collider.GetComponentInParent<IInteractable>();
            }

            var mouse = Mouse.current;
            var keyboard = Keyboard.current;
            var pressed = (mouse != null && mouse.leftButton.wasPressedThisFrame) ||
                          (keyboard != null && keyboard.eKey.wasPressedThisFrame);
            if (pressed && Current != null && Current.CanInteract)
                Current.Interact(this);
        }
    }
}
