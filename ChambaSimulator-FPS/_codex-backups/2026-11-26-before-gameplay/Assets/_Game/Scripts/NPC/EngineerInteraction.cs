
using UnityEngine;

public class EngineerInteraction : Interactable
{
    public override string GetInteractionPrompt()
    {
        return "Hablar con el ingeniero";
    }

    public override void Interact()
    {
        Debug.Log(
            "Ingeniero: ¿Buscas trabajo? Entregame tu CV."
        );
    }
}
