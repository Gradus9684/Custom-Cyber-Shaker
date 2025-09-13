using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextureReciever : MonoBehaviour
{
    public Image image;
    public bool isMainTex;
    public ShakerConfig shakerConfig => UIManager.Instance.selectedLayer.shakerConfig;
    public void RecieveTexture(Sprite sprite)
    {
        image.sprite = sprite;
        if (isMainTex)
        {
            shakerConfig.mainTex = sprite;
            UIManager.Instance.selectedLayer.SetInfo(sprite, null);
        }
        else
        {
            shakerConfig.maskTex = sprite;
        }
    }
}
