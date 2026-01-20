using System;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class MouseDown : MonoBehaviour
{
    private Renderer _renderer;
    [Header("Interaction Buttons")]
    [SerializeField] private GameObject groundInteractions;
    [SerializeField] private GameObject furnitureInteractions;
    [SerializeField] private GameObject socialInteractions;


    [HideInInspector] public GameObject buttons;
    [HideInInspector] public Vector3 mousePos;
    [SerializeField] Canvas canvas;
    [HideInInspector] public bool interactionTriggered = false;
    [HideInInspector] public Vector3 objectPosition;
    public Camera mainCamera;
    public Ray reycastClick;
    public Vector3 targetposition;
    public AudioSource systemSound;
    [HideInInspector] public GameObject currentObject;

    public void Start()
    {
        interactionTriggered = false;
        objectPosition = transform.position;
        _renderer = GetComponent<Renderer>();
    }

    public void OnMouseDown()
    {
        Debug.Log("Registered Mouse Down on " + gameObject.name);
        if (interactionTriggered == false)
        {
            //Get Mouse position for location
            reycastClick = mainCamera.ScreenPointToRay(Input.mousePosition);
            

            //
            mousePos = Input.mousePosition;
            Debug.Log(canvas.scaleFactor + "Mouse Pos " + mousePos);
            Vector2 startPos = mousePos;
            Vector3 canvasPosition = new Vector3(startPos.x, startPos.y, 0f);
            Debug.Log("Mouse Down on " + gameObject.name + ", spawning at " + canvasPosition);
            if (gameObject.CompareTag("Computer") || gameObject.CompareTag("Chair like") || gameObject.CompareTag("Sofa like") || gameObject.CompareTag("Shower") || gameObject.CompareTag("Fridge") || gameObject.CompareTag("Bed") || gameObject.CompareTag("TV"))
            {
                currentObject = gameObject;
                GameObject buttons = Instantiate(furnitureInteractions, canvasPosition, Quaternion.identity);
                buttons.transform.SetParent(GameObject.Find("Canvas").transform, true);
                systemSound.Play();
                interactionTriggered = true; //stop multiple interaction buttons spawning at once
            }
            else if (gameObject.CompareTag("Doll"))
            {
                currentObject = gameObject;
                Debug.Log("Doll interaction clicked");
                GameObject buttons = Instantiate(socialInteractions, canvasPosition, Quaternion.identity);
                buttons.transform.SetParent(GameObject.Find("Canvas").transform, true);
                systemSound.Play();
                interactionTriggered = true; //stop multiple interaction buttons spawning at once
            }
            else if (gameObject.CompareTag("Ground"))
            {
                GameObject buttons = Instantiate(groundInteractions, canvasPosition, Quaternion.identity);
                buttons.transform.SetParent(GameObject.Find("Canvas").transform, true);
                systemSound.Play();
                interactionTriggered = true; //stop multiple interaction buttons spawning at once
            }
           
        }

    }

   
}