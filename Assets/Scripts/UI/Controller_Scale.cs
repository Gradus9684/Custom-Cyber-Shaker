using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Controller_Scale : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform baseTransform;
    Vector2 startMousePos;
    float lastLength;

    public RectTransform scaleLine;

    void Start()
    {
        baseTransform = transform.parent;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        startMousePos = eventData.position;
        lastLength = (startMousePos - new Vector2(baseTransform.position.x, baseTransform.position.y)).magnitude;
        scaleLine.gameObject.SetActive(true);
    }
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 dir = eventData.position - new Vector2(baseTransform.position.x, baseTransform.position.y);
        float length = dir.magnitude;
        float scaleDelta = length - lastLength;
        float targetScake = CameraController.Instance.cam.orthographicSize * (1 - scaleDelta * 0.002f);
        targetScake = Mathf.Max(1, targetScake);
        CameraController.Instance.cam.orthographicSize = targetScake;
        lastLength = length;

        scaleLine.sizeDelta = new Vector2(length * 2, 4);
        scaleLine.right = dir.normalized;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        scaleLine.gameObject.SetActive(false);
    }
}
