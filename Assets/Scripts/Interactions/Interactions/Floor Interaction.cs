using DG.Tweening;
using UnityEngine;

public class FloorInteraction : MonoBehaviour, IInteractable
{
   
    public bool CanInteract()
    {
        return true;
    }

    public bool Interact(Interactor interactor)
    {
        //show all button interactions here
        Debug.Log("Floor interacted with");
        return true;
    }

    public void Testbutton()
    {
        Debug.Log("Test button pressed");
    }
}
