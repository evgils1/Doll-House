using FlexiblePathfindingSystem3D;
using JetBrains.Annotations;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class GroundInteractions : MonoBehaviour
{ 
    CharacterSelection characterSelector;
    MouseDown mouseDown;
    GameObject selectedCharacter;
    Animator animator;
    NavMeshAgent agent;

    private Quaternion lookRotation;
    private float rotationSpeed = 5f;
    private Vector3 direction;
    private float stoppingDistance = 0.1f;

    // movement state
    private bool isMoving;
    private Vector3 targetPosition;



    private void Start()
    {
        characterSelector = FindObjectOfType<CharacterSelection>();
        mouseDown = FindObjectOfType<MouseDown>();
    }

    private void Update()
    {
        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        NavMeshAgent agent = selectedCharacter.GetComponent<NavMeshAgent>();
        if (!isMoving)
            return;

        if (selectedCharacter == null)
        {
            Debug.LogWarning("GroundInteractions: selectedCharacter is null, stopping movement.");
            isMoving = false;
            return;
        }

        // MoveTowards produces deterministic movement until reaching the target.

        selectedCharacter.transform.rotation = Quaternion.Slerp(selectedCharacter.transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        selectedCharacter.transform.position = Vector3.MoveTowards(selectedCharacter.transform.position,targetPosition,agent.speed * Time.deltaTime);


        // Stop when close enough
        float dist = agent.remainingDistance;
        Debug.Log("Remaining Distance: " + dist);
        if (dist != Mathf.Infinity && agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance <= 0.001 )
        {
            agent.ResetPath();
            isMoving = false;
            mouseDown.interactionTriggered = false;
            animator.SetBool("Walking", false);
            animator.SetBool("Running", false);
        }
    }

    public void GoHere()
    {

        Camera cam = Camera.main;
        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        animator = selectedCharacter.GetComponent<Animator>();
        agent = selectedCharacter.GetComponent<NavMeshAgent>();

        Ray ray = cam.ScreenPointToRay(mouseDown.mousePos);
        float planeY = selectedCharacter.transform.position.y;
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, planeY, 0f));
        if (groundPlane.Raycast(ray, out float enter))
        {
            targetPosition = ray.GetPoint(enter);
            Debug.Log(targetPosition);
            agent.SetDestination(targetPosition);

            /*direction = (hitPoint - selectedCharacter.transform.position).normalized;
            lookRotation = Quaternion.LookRotation(direction);
            targetPosition = new Vector3(hitPoint.x, selectedCharacter.transform.position.y, hitPoint.z);*/
            animator.SetBool("Walking", true);
        }

        Destroy(GameObject.Find("Floor interaction buttons(Clone)"));
        isMoving = true;
    }

    public void RunHere()
    {

        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        animator = selectedCharacter.GetComponent<Animator>();
        agent = selectedCharacter.GetComponent<NavMeshAgent>();

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("GroundInteractions: no main camera found.");
            return;
        }
        /*
                Ray ray = cam.ScreenPointToRay(mouseDown.mousePos);
                float planeY = selectedCharacter.transform.position.y;
                Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, planeY, 0f));
                if (groundPlane.Raycast(ray, out float enter))
                {
                    Vector3 hitPoint = ray.GetPoint(enter);
                    direction = (hitPoint - selectedCharacter.transform.position).normalized;
                   // lookRotation = Quaternion.LookRotation(direction);
                    targetPosition = new Vector3(hitPoint.x, selectedCharacter.transform.position.y, hitPoint.z);
                    animator.SetBool("Running", true);
                }
                else
                {
                    // Fallback: keep current position or use a default
                    targetPosition = selectedCharacter.transform.position;
                    Debug.LogWarning("GroundInteractions: raycast didn't hit plane. Using current position as target.");
                }
        */
        

        isMoving = true;
    }
}