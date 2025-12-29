using System;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class MouseDown : MonoBehaviour
{
    private Renderer _renderer;
    [SerializeField]
    private GameObject groundInteractions;
    [SerializeField]
    RectTransform canvas;
    [SerializeField]
    private Camera uiCamera;

    private void Start()
    {
        _renderer = GetComponent<Renderer>();
    }
    private void OnMouseDown()
    {
        Vector2 anchoredPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, Input.mousePosition, uiCamera, out anchoredPos);
        groundInteractions.anchoredPosition = anchoredPos;
    }
}
