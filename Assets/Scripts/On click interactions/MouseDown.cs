using System;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class MouseDown : MonoBehaviour
{
    private Renderer _renderer;
    [SerializeField] private GameObject groundInteractions;
    [HideInInspector] public GameObject buttons;
    [HideInInspector] public Vector3 mousePos;
    [SerializeField] Canvas canvas;
    [HideInInspector] public bool interactionTriggered = false;
    [HideInInspector] public Vector3 objectPosition;
    public Camera mainCamera;
    public Ray reycastClick;
    public Vector3 targetposition;

    public void Start()
    {
        objectPosition = transform.position;
        _renderer = GetComponent<Renderer>();
    }

    public void OnMouseDown()
    {
        if (!interactionTriggered)
        {
            //Get Mouse position for location
            reycastClick = mainCamera.ScreenPointToRay(Input.mousePosition);
            

            //
            mousePos = Input.mousePosition;
            Debug.Log(canvas.scaleFactor + "Mouse Pos " + mousePos);
            Vector2 startPos = mousePos;
            Vector3 canvasPosition = new Vector3(startPos.x, startPos.y, 0f);
            Debug.Log("Mouse Down on " + gameObject.name + ", spawning at " + canvasPosition);
            GameObject buttons = Instantiate(groundInteractions, canvasPosition, Quaternion.identity);
            buttons.transform.SetParent(GameObject.Find("Canvas").transform, true);
            interactionTriggered = true; //stop multiple interaction buttons spawning at once
           
        }

    }

   
}