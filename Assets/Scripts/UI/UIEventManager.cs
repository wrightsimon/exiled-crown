using UnityEngine;

public class UIEventManager : MonoBehaviour
{
    public delegate void InteractionEndedHandler(Interactable interactable);
    public static event InteractionEndedHandler OnInteractionEnded;

    public static void InteractionEnded(Interactable interactable)
    {
        if (OnInteractionEnded != null)
        {
            OnInteractionEnded(interactable);
        }
    }
}
