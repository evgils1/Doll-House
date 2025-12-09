using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public interface Inv_Interactable
{
    void Inv_Interact();
}
public class Inv_Interactor : MonoBehaviour
{
    public Transform interactorSource;
    public float interactorRange;
    public LayerMask interactorLayerMask;

    private List<Inv_Interactable> inventory = new List<Inv_Interactable>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            CheckInteract();
        }
    }

    public void CheckInteract()
    {
        Collider[] colliders = Physics.OverlapSphere(interactorSource.position, interactorRange, interactorLayerMask);
        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<Inv_Interactable>(out var interactObj))
            {
                float distance = Vector3.Distance(interactorSource.position, collider.transform.position);
                if (distance <= interactorRange && !inventory.Contains(interactObj))
                {
                    interactObj.Inv_Interact();
                    inventory.Add(interactObj);
                }
            }
        }
    }
}
