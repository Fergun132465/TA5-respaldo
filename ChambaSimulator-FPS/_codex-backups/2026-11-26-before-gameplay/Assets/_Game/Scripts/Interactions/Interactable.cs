
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField]
    private string interactionPrompt = "Interactuar";

    public virtual string GetInteractionPrompt()
    {
        return interactionPrompt;
    }

    public abstract void Interact();
}
