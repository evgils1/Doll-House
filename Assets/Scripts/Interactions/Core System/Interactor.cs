//using UnityEditor.Toolbars;
using UnityEngine;

public class Interactor : MonoBehaviour
{

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (DoInteractionTest(out IInteractable interactable))
            {
                if (interactable.CanInteract())
                {
                    Debug.Log("Interacting with " + interactable.ToString());
                    interactable.Interact(this);        
                }
            }
        }
    }
    private bool DoInteractionTest( out IInteractable interactable)
    {


        interactable = null;

        return true;
    }
  
}
