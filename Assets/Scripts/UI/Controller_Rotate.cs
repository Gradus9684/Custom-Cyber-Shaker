using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Controller_Rotate : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image show;
    
    Vector2 startMousePos;
    Vector2 startDir;
    Vector2 lastDir;

    float angle = 0;
    public void OnBeginDrag(PointerEventData eventData)
    {
        startMousePos = eventData.position;
        lastDir = startMousePos - new Vector2(show.rectTransform.position.x, show.rectTransform.position.y);
        startDir = lastDir;
        show.gameObject.SetActive(true);
    }
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 dir = eventData.position - new Vector2(show.rectTransform.position.x, show.rectTransform.position.y);
        float angleDelta = Vector2.SignedAngle(lastDir, dir);
        angle -= angleDelta;
        CameraController.Instance.SetRotation(angle);
        float thisTimeDelta = Vector2.SignedAngle(startDir, dir);
        show.fillAmount = Mathf.Clamp01(Mathf.Abs(thisTimeDelta) / 360f);
        show.fillClockwise = thisTimeDelta < 0;
        lastDir = dir;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        show.gameObject.SetActive(false);
    }

    public void Reset()
    {
        angle = 0;
        CameraController.Instance.SetRotation(angle, true);
    }

}
