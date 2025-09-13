using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public void Awake()
    {
        Instance = this;
    }

    [HideInInspector] public List<UILayer> uiLayers = new List<UILayer>();
    public Dictionary<UILayer, RectTransform> layerToRect = new Dictionary<UILayer, RectTransform>();
    public UILayer uiLayerPrefab;
    public TextureSender textureSenderPrefab;
    public RectTransform dragLine;

    [HideInInspector] public UILayer selectedLayer;

    int shakerLayersCount = 0;

    public UILayer AddLayer(Sprite sprite, string info, bool rebuildImmediately = true)
    {
        UILayer newLayer = Instantiate(uiLayerPrefab, uiLayerPrefab.transform.parent);
        newLayer.SetInfo(sprite, info);
        newLayer.layerIndex = uiLayers.Count;
        if (uiLayers.Count > 0)
        {
            newLayer.belowLayer = uiLayers[uiLayers.Count - 1];
            uiLayers[uiLayers.Count - 1].aboveLayer = newLayer;
        }
        newLayer.gameObject.SetActive(true);
        uiLayers.Add(newLayer);
        if (rebuildImmediately) ReBuildLayersLayout(true);
        uiLayerPrefab.transform.parent.GetComponent<RectTransform>().sizeDelta += new Vector2(0, 50);
        return newLayer;
    }

    public void RemoveLayer()
    {
        if (selectedLayer == null) return;
        uiLayers.Remove(selectedLayer);
        Destroy(selectedLayer.gameObject);
        selectedLayer = null;
        ReSortLayers();
        ShakerBuilder.Instance.RebuildLayers();
    }

    public void ClearLayers()
    {
        for (int i = uiLayers.Count - 1; i >= 0; i--)
        {
            if (uiLayers[i] != null)
            {
                Destroy(uiLayers[i].gameObject);
            }
        }
        uiLayers.Clear();
        layerToRect.Clear();
        selectedLayer = null;
        shakerLayersCount = 0;
        uiLayerPrefab.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 100);
        ShakerBuilder.Instance.RebuildLayers();
        Inspector.Instance.HideAll();
    }

    public void ReBuildLayersLayout(bool immediate = false, UILayer except = null)
    {
        int sortedIndex = 0;
        for (int i = uiLayers.Count - 1; i >= 0; i--)
        {
            Vector2 targetPos = new Vector2(93, -25 - sortedIndex * 50);
            if (uiLayers[i] != except)
            {
                if (immediate) GetRect(uiLayers[i]).anchoredPosition = targetPos;
                else 
                {
                    GetRect(uiLayers[i]).DOKill();
                    GetRect(uiLayers[i]).DOAnchorPos(targetPos, 0.25f).SetEase(Ease.OutExpo);
                }
            }
            sortedIndex++;
        }
    }
    
    public void ResetLayerPos(UILayer layer, bool immediate = false)
    {
        Vector2 targetPos = new Vector2(93, -25 - (uiLayers.Count - layer.layerIndex - 1) * 50);
        if (immediate) GetRect(layer).anchoredPosition = targetPos;
        else 
        {
            GetRect(layer).DOKill();
            GetRect(layer).DOAnchorPos(targetPos, 0.25f).SetEase(Ease.OutExpo);
        }
    }

    public void ReSortLayers(UILayer except = null)
    {
        uiLayers = uiLayers.OrderBy(layer => layer.transform.position.y).ToList();
        for (int i = 0; i < uiLayers.Count; i++)
        {
            uiLayers[i].layerIndex = i;
            if (i > 0) uiLayers[i].belowLayer = uiLayers[i - 1];
            else uiLayers[i].belowLayer = null;
            if (i < uiLayers.Count - 1) uiLayers[i].aboveLayer = uiLayers[i + 1];
            else uiLayers[i].aboveLayer = null;
        }
        ReBuildLayersLayout(false, except);
    }

    public void ImportLayers()
    {
        List<Sprite> sprites = FileManager.GetSpritesFromFileDialog();
        if (sprites == null || sprites.Count == 0) return;
        for (int i = 0; i < sprites.Count; i++)
        {
            AddLayer(sprites[i], sprites[i].name, false);
        }
        ReBuildLayersLayout(true);
        ShakerBuilder.Instance.RebuildLayers();
    }

    public void AddShakerLayer()
    {
        AddLayer(null, "流沙层" + shakerLayersCount++);
        ShakerBuilder.Instance.RebuildLayers();
    }

    public void ImportSources()
    {
        List<Sprite> sprites = FileManager.GetSpritesFromFileDialog();
        if (sprites == null || sprites.Count == 0) return;
        for (int i = 0; i < sprites.Count; i++)
        {
            AddSource(sprites[i]);
        }
    }

    public void AddSource(Sprite sprite)
    {
        TextureSender sender = Instantiate(textureSenderPrefab, textureSenderPrefab.transform.parent);
        sender.GetComponent<UnityEngine.UI.Image>().sprite = sprite;
        sender.gameObject.SetActive(true);
        textureSenderPrefab.transform.parent.GetComponent<RectTransform>().sizeDelta += new Vector2(0, 11);
    }


    RectTransform GetRect(UILayer layer)
    {
        if (layerToRect.ContainsKey(layer)) return layerToRect[layer];
        RectTransform rect = layer.GetComponent<RectTransform>();
        layerToRect[layer] = rect;
        return rect;
    }
}
