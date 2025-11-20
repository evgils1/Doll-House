using DG.Tweening;
using UnityEditor.Build;
using UnityEngine;

public class OutsideApartmentTeleporter : MonoBehaviour, IInteractable
{
    //Script to allow player to enter & exit apartment building 
    private Vector3 playerPosition;
    [SerializeField]
    private int zPositionGuide; //Determine which side of the door the player is (in the Z axis)
    [SerializeField]
    private int xPositionGuide; // ^^ in the x axis

    //New axis positions
    [SerializeField]
    private int zPositionOut, xPositionOut, zPositionIn, xPositionIn;

    public bool CanInteract()
    {
        Debug.Log("Can interact");
        return true;
    }

    public bool Interact(Interactor interactor)
        //if Z is > a tp inside if z is < a tp outside
    {
        GameObject player = GameObject.Find("First Person Controller");
        GameObject obj = this.gameObject;
        playerPosition = player.transform.position; //get full position
        if (obj.tag == "Z Teleporter")
        {
            if (playerPosition.z <= zPositionGuide)
            {
                player.transform.position = new Vector3(playerPosition.x, (playerPosition.y + 1), zPositionIn);
            }
            else
            {
                player.transform.position = new Vector3(playerPosition.x, playerPosition.y, zPositionOut);
            }
        }
        else if (obj.tag == "X Teleporter")
        {
            if (playerPosition.x <= xPositionGuide)
            {
                player.transform.position = new Vector3(xPositionIn, playerPosition.y, playerPosition.z);
            }
            else
            {
                player.transform.position = new Vector3(xPositionOut, playerPosition.y, playerPosition.z);
            }
        }

            return true;
    }
}


