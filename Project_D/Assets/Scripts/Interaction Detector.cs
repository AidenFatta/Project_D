using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableHere = null;
    public GameObject interactionIcon;
    public event Action leftInteractionZone;
    private PlayerController playerController; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = FindAnyObjectByType<PlayerController>();
        interactionIcon.SetActive(false);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && !playerController.isPaused && !playerController.isFighting)
        {
            interactableHere?.Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable.canInteract())
        {
            interactableHere = interactable;
            interactionIcon.SetActive(true);
        }
    }
     private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactableHere == interactable)
        {
            interactableHere = null;
            interactionIcon.SetActive(false);
            leftInteractionZone?.Invoke();
        }
    }
}
