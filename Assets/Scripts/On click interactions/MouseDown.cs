using System;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class MouseDown : MonoBehaviour
{
    private Renderer _renderer;
    [SerializeField]
    private GameObject groundInteractions;
    [SerializeField]
    Canvas canvas;

    private void Start()
    {
        _renderer = GetComponent<Renderer>();
    }
    private void OnMouseDown()
    {
        Vector3 MousePos = Input.mousePosition;
        Debug.Log(canvas.scaleFactor + "Mouse Pos " + MousePos);
        Vector2 startPos = MousePos * canvas.scaleFactor;
        Vector3 canvasPosition = new Vector3(startPos.x, startPos.y, 0f);
        Debug.Log("Mouse Down on " + gameObject.name + ", spawning at " + canvasPosition);
        GameObject buttons = Instantiate(groundInteractions, canvasPosition, Quaternion.identity);
        buttons.transform.SetParent(GameObject.Find("Canvas").transform, true);


    }
}