using DG.Tweening;
using UnityEditor.Build;
using UnityEngine;

public class OutsideApartmentTeleporter : MonoBehaviour, IInteractable
{
    //Script to allow player to enter & exit apartment building 
    [SerializeField]
    private Vector3 playerPosition;
    public bool CanInteract()
    {
        return true;
    }

    public bool Interact(Interactor interactor)
        //if Z is > a tp inside if z is < a tp outside
    {
        GameObject player = GameObject.Find("First Person Controller");
        playerPosition = player.transform.position; //get full position
        if (playerPosition.z <= 728)    
        {
            Debug.Log("Going inside!");
            player.transform.position = new Vector3(playerPosition.x, playerPosition.y, 732);
        }
        else
        {
            Debug.Log("Get OUT!");
            player.transform.position = new Vector3(playerPosition.x, playerPosition.y, 726);
        }
           

        return true;
    }
}


