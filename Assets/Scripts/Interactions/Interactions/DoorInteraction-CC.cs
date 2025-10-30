using UnityEngine;
using DG.Tweening;
using System.Runtime.InteropServices.WindowsRuntime;

public class DoorInteraction_CC : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Vector3 _targetRotation = new Vector3(0, -100f, 0f);
    [SerializeField]
    private float rotationSpeed;

    private bool _isOpen = false;

    public bool CanInteract()
    {
        return true;
    }

    public bool Interact(Interactor interactor)
    {
        if (_isOpen)
        {
            transform.DORotate(-_targetRotation, rotationSpeed, RotateMode.WorldAxisAdd);
        }
        else
        {
            transform.DORotate(_targetRotation, rotationSpeed, RotateMode.WorldAxisAdd);
            
        } 
        _isOpen = !_isOpen; //Switch open value

        return true;
    }
   
   
}
