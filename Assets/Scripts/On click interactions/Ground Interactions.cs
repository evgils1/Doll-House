using UnityEngine;

public class GroundInteractions : MonoBehaviour
{
    public Transform target;
    public float speed;

    [SerializeField]
    private GameObject controlledDoll;
    public void GoHere()
    {
        Debug.Log("Moving to " + target.position);
        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, target.position, step);
    }
 
}
