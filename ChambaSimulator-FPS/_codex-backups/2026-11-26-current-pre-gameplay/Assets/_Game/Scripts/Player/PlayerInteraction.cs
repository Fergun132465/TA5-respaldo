
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Interaction Settings")]
    [SerializeField] private float interactionDistance = 3f;

    private Interactable currentInteractable;
    private bool canInteract = true;
    private bool wasCursorLocked;

    private void Update()
    {
        bool cursorLocked =
            Cursor.lockState == CursorLockMode.Locked;

        if (!canInteract || !cursorLocked)
        {
            currentInteractable = null;
            wasCursorLocked = false;
            return;
        }

        DetectInteractable();

        if (wasCursorLocked &&
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryInteract();
        }

        wasCursorLocked = true;
    }

    private void DetectInteractable()
    {
        currentInteractable = null;

        if (playerCamera == null)
        {
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        Debug.DrawRay(
            ray.origin,
            ray.direction * interactionDistance,
            Color.red
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            currentInteractable =
                hit.collider.GetComponentInParent<Interactable>();
        }
    }

    private void TryInteract()
    {
        if (currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }

    public string GetCurrentPrompt()
    {
        if (currentInteractable == null)
        {
            return string.Empty;
        }

        return currentInteractable.GetInteractionPrompt();
    }

    public void SetInteractionEnabled(bool value)
    {
        canInteract = value;
    }
}
