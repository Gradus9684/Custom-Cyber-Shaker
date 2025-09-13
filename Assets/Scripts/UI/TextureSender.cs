using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TextureSender : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{   
    Sprite sprite;
    Vector2 startMousePos;

    public RectTransform dragLine => UIManager.Instance.dragLine;

    void Start()
    {
        sprite = GetComponent<Image>().sprite;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startMousePos = new Vector2(transform.position.x, transform.position.y);
        dragLine.gameObject.SetActive(true);
        dragLine.position = startMousePos;
        dragLine.sizeDelta = new Vector2(0, 4);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta = eventData.position - startMousePos;
        dragLine.sizeDelta = new Vector2(delta.magnitude, 4);
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        dragLine.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        dragLine.gameObject.SetActive(false);
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        foreach (RaycastResult result in results)
        {
            TextureReciever reciever = result.gameObject.GetComponent<TextureReciever>();
            if (reciever != null)
            {
                reciever.RecieveTexture(sprite);
                break;
            }
        }
    }
}
