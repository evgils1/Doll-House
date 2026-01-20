using FlexiblePathfindingSystem3D;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class WorldInteractions : MonoBehaviour
{
    CharacterSelection characterSelector;
    MouseDown mouseDown;
    GameObject selectedCharacter;
    Animator animator;
    NavMeshAgent agent;
    CharacterManagerSimplified characterManager;
    public PhysicalStatsLogic physicalStats;
    private Vector3 targetDestination;
    GameObject targetPosition;

    [Header("Interactable Objects")]
    [SerializeField] private GameObject fridge;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterSelector = FindObjectOfType<CharacterSelection>();
        mouseDown = FindObjectOfType<MouseDown>();
        characterManager = FindObjectOfType<CharacterManagerSimplified>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Use()
    {
        string currentButton = EventSystem.current.currentSelectedGameObject.name;
        if (currentButton == "Computer") 
        {
            Debug.Log(mouseDown.currentObject);
        }
        else if (gameObject.CompareTag("Chair like"))
        {
            Debug.Log(mouseDown.currentObject);

        }
        else if (gameObject.CompareTag("Sofa like")) 
        {
            Debug.Log(mouseDown.currentObject);

        }
        else if (gameObject.CompareTag("Shower"))
        {
            Debug.Log(mouseDown.currentObject);

        }
        else if (currentButton == "Fridge") 
        {
            targetPosition = fridge.transform.Find("Target Position").gameObject;
            targetDestination = targetPosition.transform.position;
            NavLinkManager.Instance.RequestPath(physicalStats, targetDestination);

        }
        else if (gameObject.CompareTag("Bed"))
        {
            characterManager.IncreaseEnergy(10);
            Debug.Log(mouseDown.currentObject);

        }
        else if (gameObject.CompareTag("TV"))
        {
            Debug.Log(mouseDown.currentObject);

        }
       
        // Implement interaction logic here
        //need to check for tag to see what interaction to do
    }
    public void Chat()
    {
        Debug.Log("chat: " + gameObject.name);
        //get other character, approach them and start chat interaction

    }
}
