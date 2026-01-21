using System.Collections;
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
    private bool pathRequested = false;

    [Header("Interactable Objects")]
    [SerializeField] private GameObject fridge;
    [SerializeField] private GameObject shower;
    [SerializeField] private GameObject toilet;
    [SerializeField] private GameObject masterBed;
    [SerializeField] private GameObject smallBed;
    [SerializeField] private GameObject doubleBed;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterSelector = FindObjectOfType<CharacterSelection>();
        mouseDown = FindObjectOfType<MouseDown>();
        characterManager = FindObjectOfType<CharacterManagerSimplified>();
        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        animator = selectedCharacter.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        characterSelector = FindObjectOfType<CharacterSelection>();
        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        characterManager = selectedCharacter.GetComponent<CharacterManagerSimplified>();
        animator = selectedCharacter.GetComponent<Animator>();

    }
       
        // Implement interaction logic here
        //need to check for tag to see what interaction to do
    
    public void Chat()
    {
        StartCoroutine(FinishTalking());

    }

    public void Fun()
    {
        StartCoroutine(FinishPlaying());
    }

    public void Eat()
    {
        targetPosition = fridge.transform.Find("Target Position").gameObject;
        animator.SetBool("Walking", true);
        targetDestination = targetPosition.transform.position;
        NavLinkManager.Instance.RequestPath(physicalStats, targetDestination);
        Debug.Log("eating from fridge");

        StartCoroutine(FinishEating());
    }

    public void Shower()
    {
        targetPosition = shower.transform.Find("Target Position").gameObject;
        animator.SetBool("Walking", true);
        targetDestination = targetPosition.transform.position;
        NavLinkManager.Instance.RequestPath(physicalStats, targetDestination);
        Debug.Log("Showering");

        StartCoroutine(FinishShowering());
    }
    public void UseToilet()
    {
        targetPosition = toilet.transform.Find("Target Position").gameObject;
        Debug.Log("Target Position: " + targetPosition.transform.position);
        animator.SetBool("Walking", true);
        targetDestination = targetPosition.transform.position;
        NavLinkManager.Instance.RequestPath(physicalStats, targetDestination);
        Debug.Log("Using toilet");

        StartCoroutine(FinishBladder());
    }

    public void Sleep()
    {
        Debug.Log("Sleeping");
        StartCoroutine(FinishSleeping());
    }

    IEnumerator FinishTalking()
    {
        animator.SetBool("Talking on the Phone", true);
        characterManager.IncreaseSocial(60);
        characterManager.IncreaseFun(45);
        characterManager.IncreaseSocialSkill(75);
        yield return new WaitForSeconds(15);
        animator.SetBool("Talking on the Phone", false);

    }

    IEnumerator FinishPlaying()
    {
        animator.SetBool("Texting", true);
        characterManager.IncreaseFun(70);
        characterManager.IncreaseSocialSkill(35);
        yield return new WaitForSeconds(10);
        animator.SetBool("Texting", false);
    }
    IEnumerator FinishSleeping()
    {
        animator.SetBool("Walking", false);
        //animator.SetBool("Sleeping", true);
        characterManager.IncreaseEnergy(100);
        yield return new WaitForSeconds(30);
        Debug.Log("Sleeping complete");

    }
    IEnumerator FinishBladder()
    {
        animator.SetBool("Walking", false);
        animator.SetBool("Sitting idle", true);
        characterManager.IncreaseBladder(100);
        yield return new WaitForSeconds(10);
        animator.SetBool("Sitting idle", false);
        Debug.Log("Using toilet complete");
    }
    IEnumerator FinishShowering()
    {
        animator.SetBool("Walking", false);
        //animator.SetBool("Showering", true);
        characterManager.IncreaseHygiene(75);
        characterManager.IncreaseFun(5);
        characterManager.IncreaseCleaningSkill(40);
        yield return new WaitForSeconds(15);
        Debug.Log("Showering complete");

    }
    IEnumerator FinishEating()
    {
        animator.SetBool("Walking", false);
        animator.SetBool("Eating", true);
        characterManager.IncreaseHunger(750);
        characterManager.IncreaseCookingSkill(55);
        characterManager.IncreaseFun(10);
        yield return new WaitForSeconds(6);
        animator.SetBool("Eating", false);
        Debug.Log("Eating complete");
    }
}
