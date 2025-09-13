using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inspector : MonoBehaviour
{
    public static Inspector Instance;
    private void Awake()
    {
        Instance = this;
    }

    public ShakerConfig shakerConfig => UIManager.Instance.selectedLayer.shakerConfig;

// Shaker Config UI Elements
    public GameObject shakerConfigPanel;

    public TMP_InputField input_particleCount;
    public TMP_InputField input_particleSize;
    public TMP_InputField input_rectSize_x1;
    public TMP_InputField input_rectSize_y1;
    public TMP_InputField input_rectSize_x2;
    public TMP_InputField input_rectSize_y2;
    public TMP_InputField input_forceRange;
    public TMP_InputField input_forceStrength;
    public Toggle toggle_useRotate;
    public TMP_InputField input_rotateSpeed;
    public TMP_Dropdown dropdown_showMode;
    public TMP_InputField input_flip_x;
    public TMP_InputField input_flip_y;
    public TMP_InputField input_flip_z;
    public TMP_InputField input_flip_w;
    public TMP_InputField input_gravityScale;
    public Image mainTexImage;
    public Image maskTexImage;

// Picture Config UI Elements
    public GameObject picConfigPanel;

    public TMP_InputField input_scale;
    public TMP_InputField input_posX;
    public TMP_InputField input_posY;


    public void Start()
    {
// Shaker Config UI Elements Listeners
        input_particleCount.onEndEdit.AddListener(delegate { SetParticleCount(); });
        input_particleSize.onEndEdit.AddListener(delegate { SetParticleSize(); });
        input_rectSize_x1.onEndEdit.AddListener(delegate { SetRectSizeX1(); });
        input_rectSize_y1.onEndEdit.AddListener(delegate { SetRectSizeY1(); });
        input_rectSize_x2.onEndEdit.AddListener(delegate { SetRectSizeX2(); });
        input_rectSize_y2.onEndEdit.AddListener(delegate { SetRectSizeY2(); });
        input_forceRange.onEndEdit.AddListener(delegate { SetForceRange(); });
        input_forceStrength.onEndEdit.AddListener(delegate { SetForceStrength(); });
        toggle_useRotate.onValueChanged.AddListener(delegate { SetUseRotate(); });
        input_rotateSpeed.onEndEdit.AddListener(delegate { SetRotateSpeed(); });
        dropdown_showMode.onValueChanged.AddListener(delegate { SetShowMode(); });
        input_flip_x.onEndEdit.AddListener(delegate { SetFlipX(); });
        input_flip_y.onEndEdit.AddListener(delegate { SetFlipY(); });
        input_flip_z.onEndEdit.AddListener(delegate { SetFlipZ(); });
        input_flip_w.onEndEdit.AddListener(delegate { SetFlipW(); });
        input_gravityScale.onEndEdit.AddListener(delegate { SetGravityScale(); });
// Picture Config UI Elements Listeners
        input_scale.onEndEdit.AddListener(delegate { SetPicScale(); });
        input_posX.onEndEdit.AddListener(delegate { SetPicPosX(); });
        input_posY.onEndEdit.AddListener(delegate { SetPicPosY(); });
    }





// Shaker Config UI Methods
    public void SetParticleCount()
    {
        string val = input_particleCount.text;
        if (int.TryParse(val, out int count))
        {
            int fixedCount = Mathf.Max(1, count);
            shakerConfig.particleCount = fixedCount;
            input_particleCount.text = fixedCount.ToString();
        }
        else
        {
            input_particleCount.text = shakerConfig.particleCount.ToString();
        }
    }
    public void SetParticleSize()
    {
        string val = input_particleSize.text;
        if (float.TryParse(val, out float size))
        {
            float fixedSize = Mathf.Max(1f, size);
            shakerConfig.particleSize = fixedSize;
            input_particleSize.text = fixedSize.ToString("F2");
        }
        else
        {
            input_particleSize.text = shakerConfig.particleSize.ToString("F2");
        }
    }
    public void SetRectSizeX1()
    {
        string val = input_rectSize_x1.text;
        if (float.TryParse(val, out float sizeX))
        {
            float fixedSizeX = sizeX;
            shakerConfig.rectSize.x = fixedSizeX;
            input_rectSize_x1.text = fixedSizeX.ToString("F2");
        }
        else
        {
            input_rectSize_x1.text = shakerConfig.rectSize.x.ToString("F2");
        }
    }
    public void SetRectSizeY1()
    {
        string val = input_rectSize_y1.text;
        if (float.TryParse(val, out float sizeY))
        {
            float fixedSizeY = sizeY;
            shakerConfig.rectSize.y = fixedSizeY;
            input_rectSize_y1.text = fixedSizeY.ToString("F2");
        }
        else
        {
            input_rectSize_y1.text = shakerConfig.rectSize.y.ToString("F2");
        }
    }
    public void SetRectSizeX2()
    {
        string val = input_rectSize_x2.text;
        if (float.TryParse(val, out float sizeX))
        {
            float fixedSizeX = sizeX;
            shakerConfig.rectSize.z = fixedSizeX;
            input_rectSize_x2.text = fixedSizeX.ToString("F2");
        }
        else
        {
            input_rectSize_x2.text = shakerConfig.rectSize.z.ToString("F2");
        }
    }
    public void SetRectSizeY2()
    {
        string val = input_rectSize_y2.text;
        if (float.TryParse(val, out float sizeY))
        {
            float fixedSizeY = sizeY;
            shakerConfig.rectSize.w = fixedSizeY;
            input_rectSize_y2.text = fixedSizeY.ToString("F2");
        }
        else
        {
            input_rectSize_y2.text = shakerConfig.rectSize.w.ToString("F2");
        }
    }
    public void SetForceRange()
    {
        string val = input_forceRange.text;
        if (int.TryParse(val, out int range))
        {
            int fixedRange = Mathf.Max(1, range);
            shakerConfig.forceRange = fixedRange;
            input_forceRange.text = fixedRange.ToString();
        }
        else
        {
            input_forceRange.text = shakerConfig.forceRange.ToString();
        }
    }
    public void SetForceStrength()
    {
        string val = input_forceStrength.text;
        if (float.TryParse(val, out float strength))
        {
            float fixedStrength = Mathf.Max(0f, strength);
            shakerConfig.forceStrength = fixedStrength;
            input_forceStrength.text = fixedStrength.ToString("F2");
        }
        else
        {
            input_forceStrength.text = shakerConfig.forceStrength.ToString("F2");
        }
    }
    public void SetUseRotate()
    {
        shakerConfig.useRotate = toggle_useRotate.isOn;
    }
    public void SetRotateSpeed()
    {
        string val = input_rotateSpeed.text;
        if (float.TryParse(val, out float speed))
        {
            float fixedSpeed = Mathf.Max(0f, speed);
            shakerConfig.rotateSpeed = fixedSpeed;
            input_rotateSpeed.text = fixedSpeed.ToString("F2");
        }
        else
        {
            input_rotateSpeed.text = shakerConfig.rotateSpeed.ToString("F2");
        }
    }
    public void SetShowMode()
    {
        shakerConfig.showMode = dropdown_showMode.value;
    }
    public void SetFlipX()
    {
        string val = input_flip_x.text;
        if (int.TryParse(val, out int x))
        {
            shakerConfig.flip.x = x;
            input_flip_x.text = x.ToString("F0");
        }
        else
        {
            input_flip_x.text = shakerConfig.flip.x.ToString("F0");
        }
    }
    public void SetFlipY()
    {
        string val = input_flip_y.text;
        if (int.TryParse(val, out int y))
        {
            shakerConfig.flip.y = y;
            input_flip_y.text = y.ToString("F0");
        }
        else
        {
            input_flip_y.text = shakerConfig.flip.y.ToString("F0");
        }
    }
    public void SetFlipZ()
    {
        string val = input_flip_z.text;
        if (int.TryParse(val, out int z))
        {
            shakerConfig.flip.z = z;
            input_flip_z.text = z.ToString("F0");
        }
        else
        {
            input_flip_z.text = shakerConfig.flip.z.ToString("F0");
        }
    }
    public void SetFlipW()
    {
        string val = input_flip_w.text;
        if (int.TryParse(val, out int w))
        {
            shakerConfig.flip.w = w;
            input_flip_w.text = w.ToString("F0");
        }
        else
        {
            input_flip_w.text = shakerConfig.flip.w.ToString("F0");
        }
    }
    public void SetGravityScale()
    {
        string val = input_gravityScale.text;
        if (float.TryParse(val, out float scale))
        {
            shakerConfig.gravityScale = scale;
            input_gravityScale.text = scale.ToString("F2");
        }
        else
        {
            input_gravityScale.text = shakerConfig.gravityScale.ToString("F2");
        }
    }

    public void ShowShakerConfig(string name)
    {
        picConfigPanel.SetActive(false);
        shakerConfigPanel.SetActive(true);
        shakerConfigPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = name;
        input_particleCount.text = shakerConfig.particleCount.ToString();
        input_particleSize.text = shakerConfig.particleSize.ToString("F2");
        input_rectSize_x1.text = shakerConfig.rectSize.x.ToString("F2");
        input_rectSize_y1.text = shakerConfig.rectSize.y.ToString("F2");
        input_rectSize_x2.text = shakerConfig.rectSize.z.ToString("F2");
        input_rectSize_y2.text = shakerConfig.rectSize.w.ToString("F2");
        input_forceRange.text = shakerConfig.forceRange.ToString();
        input_forceStrength.text = shakerConfig.forceStrength.ToString("F2");
        toggle_useRotate.isOn = shakerConfig.useRotate;
        input_rotateSpeed.text = shakerConfig.rotateSpeed.ToString("F2");
        dropdown_showMode.value = shakerConfig.showMode;
        input_flip_x.text = shakerConfig.flip.x.ToString("F0");
        input_flip_y.text = shakerConfig.flip.y.ToString("F0");
        input_flip_z.text = shakerConfig.flip.z.ToString("F0");
        input_flip_w.text = shakerConfig.flip.w.ToString("F0");
        input_gravityScale.text = shakerConfig.gravityScale.ToString("F2");

        mainTexImage.sprite = shakerConfig.mainTex;
        maskTexImage.sprite = shakerConfig.maskTex;
    }
// Picture Config UI Methods
    public void SetPicScale()
    {
        string val = input_scale.text;
        if (float.TryParse(val, out float scale))
        {
            float fixedScale = Mathf.Max(0.1f, scale);
            UIManager.Instance.selectedLayer.picConfig.x = fixedScale;
            input_scale.text = fixedScale.ToString("F2");
        }
        else
        {
            input_scale.text = UIManager.Instance.selectedLayer.picConfig.x.ToString("F2");
        }
    }
    public void SetPicPosX()
    {
        string val = input_posX.text;
        if (float.TryParse(val, out float posX))
        {
            UIManager.Instance.selectedLayer.picConfig.y = posX;
            input_posX.text = posX.ToString("F2");
        }
        else
        {
            input_posX.text = UIManager.Instance.selectedLayer.picConfig.y.ToString("F2");
        }
    }
    public void SetPicPosY()
    {
        string val = input_posY.text;
        if (float.TryParse(val, out float posY))
        {
            UIManager.Instance.selectedLayer.picConfig.z = posY;
            input_posY.text = posY.ToString("F2");
        }
        else
        {
            input_posY.text = UIManager.Instance.selectedLayer.picConfig.z.ToString("F2");
        }
    }
    public void ShowPicConfig(string name)
    {
        shakerConfigPanel.SetActive(false);
        picConfigPanel.SetActive(true);
        picConfigPanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = name;
        input_scale.text = UIManager.Instance.selectedLayer.picConfig.x.ToString("F2");
        input_posX.text = UIManager.Instance.selectedLayer.picConfig.y.ToString("F2");
        input_posY.text = UIManager.Instance.selectedLayer.picConfig.z.ToString("F2");
    }


    public void HideAll()
    {
        shakerConfigPanel.SetActive(false);
        picConfigPanel.SetActive(false);
    }
}
