//using UnityEditor.Toolbars;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField]
    private float _castDisance = 5f;
    [SerializeField]
    private Vector3 _raycastOffset = new Vector3(0, 1f, 0);

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (DoInteractionTest(out IInteractable interactable))
            {
                if (interactable.CanInteract())
                {
                    Debug.Log("Interacting with " + interactable.ToString());
                    interactable.Interact(this);        //if the object is interactable it will interact once E key is pressed
                }
            }
        }
    }
    private bool DoInteractionTest( out IInteractable interactable)
    {

        interactable = null;

        Ray ray = new Ray(transform.position + _raycastOffset, transform.forward);

        if(Physics.Raycast(ray, out RaycastHit hitInfo, _castDisance)) //if something is hit with ray, then stored
        {
            interactable = hitInfo.collider.GetComponent<IInteractable>(); 

            if (interactable != null)
            {
                return true;
            }
        }

            return false;
    }
  
}
