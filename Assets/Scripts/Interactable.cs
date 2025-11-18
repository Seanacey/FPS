using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string prompt;
    public bool useEvents;

    public void BaseInteract()
    {
        if(useEvents)
        {
            GetComponent<InteractionEvent>().OnInteract.Invoke();
        }

        Interact();
    }

    protected virtual void Interact()
    {

    }
}
