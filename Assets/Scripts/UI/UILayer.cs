using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class UILayer : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image image;
    public TextMeshProUGUI text;

    RectTransform imageRect;

    Vector2 startMousePos;
    Vector3 startLayerPos;

    public int layerIndex;
    [HideInInspector] public UILayer aboveLayer;
    [HideInInspector] public UILayer belowLayer;

    public ShakerConfig shakerConfig;
    public Vector3 picConfig = new Vector3(1, 0, 0); // x: scale, y: posX, z: posY

    public void SetInfo(Sprite sprite, string info)
    {
        if (info != null) text.text = info;
        if (sprite != null) 
        {
            image.sprite = sprite;
            if (imageRect == null) imageRect = image.GetComponent<RectTransform>();
            imageRect.sizeDelta = new Vector2(sprite.texture.width, sprite.texture.height) / Mathf.Max(sprite.texture.width, sprite.texture.height) * 32f;
        }
        else
        {
            shakerConfig = new ShakerConfig();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startMousePos = eventData.position;
        startLayerPos = transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta = eventData.position - startMousePos;
        transform.position = startLayerPos + new Vector3(delta.x, delta.y, 0);
        if (aboveLayer != null && transform.position.y > aboveLayer.transform.position.y) UIManager.Instance.ReSortLayers(this);
        if (belowLayer != null && transform.position.y < belowLayer.transform.position.y) UIManager.Instance.ReSortLayers(this);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        UIManager.Instance.ResetLayerPos(this);
        ShakerBuilder.Instance.RebuildLayers();
    }

    public void OnChosen(bool chosen)
    {
        if (!chosen) return;
        UIManager.Instance.selectedLayer = this;
        if (shakerConfig != null)
            Inspector.Instance.ShowShakerConfig(text.text);
        else
            Inspector.Instance.ShowPicConfig(text.text);
    }

    public Texture2D GetTexture()
    {
        return image.sprite.texture;
    }

    public string GetInfo()
    {
        return text.text;
    }
}
