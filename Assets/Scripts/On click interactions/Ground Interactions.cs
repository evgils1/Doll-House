using UnityEngine;

public class GroundInteractions : MonoBehaviour
{
    public float speed;

    CharacterSelection characterSelector;
    MouseDown mouseDown;
    GameObject selectedCharacter;
    Animator animator;

    private Quaternion lookRotation;
    private float rotationSpeed = 5f;
    private Vector3 direction;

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
        selectedCharacter.transform.position = Vector3.MoveTowards(selectedCharacter.transform.position,targetPosition,speed * Time.deltaTime);


        // Stop when close enough
        if (Vector3.Distance(selectedCharacter.transform.position, targetPosition) < 0.01f)
        {
            isMoving = false;
            mouseDown.interactionTriggered = false;
            animator.SetBool("Walking", false);
        }
    }

    public void GoHere()
    {
        speed = 2f;
        Camera cam = Camera.main;
        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        animator = selectedCharacter.GetComponent<Animator>();

        Ray ray = cam.ScreenPointToRay(mouseDown.mousePos);
        float planeY = selectedCharacter.transform.position.y;
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, planeY, 0f));
        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            direction = (hitPoint - selectedCharacter.transform.position).normalized;
            lookRotation = Quaternion.LookRotation(direction);
            targetPosition = new Vector3(hitPoint.x, selectedCharacter.transform.position.y, hitPoint.z);
            animator.SetBool("Walking", true);
        }

        Destroy(GameObject.Find("Floor interaction buttons(Clone)"));
        isMoving = true;
    }

    public void RunHere()
    {
        speed = 5f;
        if (characterSelector == null || mouseDown == null)
        {
            Debug.LogError("GroundInteractions: missing references. Ensure CharacterSelection and MouseDown exist in the scene.");
            return;
        }

        if (characterSelector.characters == null || characterSelector.characters.Length == 0)
        {
            Debug.LogError("GroundInteractions: characters array is null or empty.");
            return;
        }

        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        if (selectedCharacter == null)
        {
            Debug.LogError("GroundInteractions: selected character is null.");
            return;
        }


        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("GroundInteractions: no main camera found.");
            return;
        }

        Ray ray = cam.ScreenPointToRay(mouseDown.mousePos);
        float planeY = selectedCharacter.transform.position.y;
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, planeY, 0f));
        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            direction = (hitPoint - selectedCharacter.transform.position).normalized;
            lookRotation = Quaternion.LookRotation(direction);
            targetPosition = new Vector3(hitPoint.x, selectedCharacter.transform.position.y, hitPoint.z);
        }
        else
        {
            // Fallback: keep current position or use a default
            targetPosition = selectedCharacter.transform.position;
            Debug.LogWarning("GroundInteractions: raycast didn't hit plane. Using current position as target.");
        }

        isMoving = true;
    }
}