using System;
using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CameraSystem : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera cinemachineVirtualCamera;
    [SerializeField] private bool useEdgeScrolling = false;
    [SerializeField] private bool useDragPanning = true;
    [SerializeField] private bool useRotationDrag = false;
    [SerializeField] private GameObject wallsDown;
    [SerializeField] private GameObject wallsUp;
    [SerializeField] private GameObject Roof;

    [Header("Settings Buttons")]
    [SerializeField] private Button dragPanOn;
    [SerializeField] private Button dragPanOff;
    [SerializeField] private Button edgeScrollOn;
    [SerializeField] private Button edgeScrollOff;


    private bool wallsAreDown = false;
    private bool dragPanning = false;
    private bool rotationDragging = false;
    private bool movingToCharacter = false;
    private Vector2 lastMousePosition;
    private Vector3 followOffset;
    private Vector3 rotateOffset;
    private float minZoom = 5f;
    private float maxZoom = 50f;

    [SerializeField] private GameObject gameController;

    private void Awake()
    {
        Roof.SetActive(true);
        wallsUp.SetActive(true);
        followOffset = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTransposer>().m_FollowOffset;
    }
    void Update()
    { 
        CameraMovement();
        CameraRotation();
        if(useEdgeScrolling)
        {
            CameraMovementEdgeScroll();
        }
        if(useDragPanning)
        {
            CameraMovementDragPan();
        }
        CameraZoom();

        if(movingToCharacter == true)
        {
            Vector3.Lerp(transform.position, gameController.GetComponent<CharacterSelection>().characters[gameController.GetComponent<CharacterSelection>().currentCharacter].transform.position, Time.deltaTime * 5f);
            movingToCharacter = false;
        }
        SetWalls();
        CheckSettings();
    }

    private void CameraMovement()
    {
        Vector3 inputDirection = new Vector3(0, 0, 0);

        //keyboard movement
        if (Input.GetKey(KeyCode.W))
        {
            inputDirection.z += 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputDirection.z -= 1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
             inputDirection.x -= 1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputDirection.x += 1f;
        }

            Vector3 moveDirection = transform.forward * inputDirection.z + transform.right * inputDirection.x;
            float moveSpeed = 10f;
            transform.position += moveDirection * moveSpeed * Time.deltaTime;
        
    }
    private void CameraMovementEdgeScroll()
    {
        Vector3 inputDirection = new Vector3(0, 0, 0);
        int edgeScrollSize = 10;

        if (Input.mousePosition.x < edgeScrollSize)
        {
            inputDirection.x -= 1f;
        }
        if (Input.mousePosition.x > Screen.width - edgeScrollSize)
        {
            inputDirection.x += 1f;
        }
        if (Input.mousePosition.y < edgeScrollSize)
        {
            inputDirection.z -= 1f;
        }
        if (Input.mousePosition.y > Screen.height - edgeScrollSize)
        {
            inputDirection.z += 1f;
        }

        Vector3 moveDirection = transform.forward * inputDirection.z + transform.right * inputDirection.x;
        float moveSpeed = 10f;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }
    private void CameraMovementDragPan() 
    {
        Vector3 inputDirection = new Vector3(0, 0, 0);

        if (Input.GetMouseButtonDown(1))
        {
            dragPanning = true;
            lastMousePosition = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(1))
        {
            dragPanning = false;
        }

        if (dragPanning == true)
        {
            Vector2 mouseDelta = (Vector2)Input.mousePosition - lastMousePosition;

            float panSpeed = 0.25f;
            inputDirection.x = mouseDelta.x * panSpeed;
            inputDirection.z = mouseDelta.y * panSpeed;

            lastMousePosition = Input.mousePosition;
        }


        Vector3 moveDirection = transform.forward * inputDirection.z + transform.right * inputDirection.x;
        float moveSpeed = 10f;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    private void CameraRotation()
    {
        float rotateDirection = 0f;
        if (Input.GetKey(KeyCode.Q))
        {
            rotateDirection += 1f;
        }
        if (Input.GetKey(KeyCode.E))
        {
            rotateDirection -= 1f;
        }
        float rotateSpeed = 100f;
        transform.eulerAngles += new Vector3(0, rotateDirection * rotateSpeed * Time.deltaTime, 0);
    }
    private void CameraZoom()
    {
        Vector3 zoomDirection = followOffset.normalized;
        if (Input.mouseScrollDelta.y > 0)
        {
            followOffset -= zoomDirection * 2f;
        }
        if (Input.mouseScrollDelta.y < 0)
        {
            followOffset += zoomDirection * 2f;
        }

        if (followOffset.magnitude < minZoom)
        {
            followOffset = zoomDirection * minZoom;
        }
        if (followOffset.magnitude > maxZoom)
        {
            followOffset = zoomDirection * maxZoom;
        }
        float zoomSpeed = 10f;
        cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTransposer>().m_FollowOffset = Vector3.Lerp(cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTransposer>().m_FollowOffset, followOffset, Time.deltaTime * zoomSpeed);

    }

    public void FocusOnDoll()
    {
        CharacterSelection characterSelection = gameController.GetComponent<CharacterSelection>();
        int characterButton = Int32.Parse(EventSystem.current.currentSelectedGameObject.name);
        GameObject currentCharacter = characterSelection.characters[characterSelection.currentCharacter];
        if (characterButton == characterSelection.currentCharacter)
        {
            Debug.Log("Camera focusing on character " + characterButton);
            movingToCharacter = true;
        }
    }

    private void SetWalls()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (wallsAreDown == false)
            {
                wallsDown.SetActive(true);
                wallsUp.SetActive(false);
                Roof.SetActive(false);
                wallsAreDown = true;
            }
            else if (wallsAreDown == true)
            {
                wallsDown.SetActive(false);
                wallsUp.SetActive(true);
                Roof.SetActive(true);
                wallsAreDown = false;
            }
        }
    }

    public void ToggleDragPanning()
    {
        if(useDragPanning)
        {
            useDragPanning = false;
        }
        else
        {
            useDragPanning = true;
        }
    }
    public void ToggleEdgeScroll()
    {
        if(useEdgeScrolling)
        {
            useEdgeScrolling = false;
        }
        else
        {
            useEdgeScrolling = true;
        }
    }

    private void CheckSettings()
    {
        if (useDragPanning)
        {
            dragPanOn.interactable = false;
            dragPanOff.interactable = true;
        }
        else
        {
            dragPanOn.interactable = true;
            dragPanOff.interactable = false;
        }
        if (useEdgeScrolling)
        {
            edgeScrollOff.interactable = true;
            edgeScrollOn.interactable = false;
        }
        else
        {
            edgeScrollOn.interactable = true;
            edgeScrollOff.interactable = false;
        }

    }
}
