using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class Controller_Gravity : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Vector2 lastMousePos;
    float lastLength;

    public TextMeshProUGUI infoText;

    public void OnBeginDrag(PointerEventData eventData)
    {
        lastMousePos = eventData.position;
        infoText.gameObject.SetActive(true);
        infoText.text = CameraController.Instance.globalGravityScale.ToString("F2");
    }
    public void OnDrag(PointerEventData eventData)
    {
        float deltaY = eventData.position.y - lastMousePos.y;
        CameraController.Instance.globalGravityScale -= deltaY * 0.01f;
        infoText.text = CameraController.Instance.globalGravityScale.ToString("F2");
        lastMousePos = eventData.position;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        infoText.gameObject.SetActive(false);
    }
    public void ResetGravity()
    {
        CameraController.Instance.globalGravityScale = 1;
        StartCoroutine(ShowResetTip());
    }

    IEnumerator ShowResetTip()
    {
        infoText.gameObject.SetActive(true);
        infoText.text = "Gravity reset to 1";
        yield return new WaitForSeconds(2);
        infoText.gameObject.SetActive(false);
    }
}
