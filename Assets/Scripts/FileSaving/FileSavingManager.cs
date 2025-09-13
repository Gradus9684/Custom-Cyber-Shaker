using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FileSavingManager : MonoBehaviour
{
    public static FileSavingManager Instance;
    private void Awake()
    {
        Instance = this;
    }

    public string fileExtension = "cshaker";
    public string fileTypeDescription = "Custom Cyber Shaker File";
    public string defaultFileName = "NewShaker";

    public string lastFilePath = "";

    public void NewFile()
    {
        UIManager.Instance.ClearLayers();
        lastFilePath = "";
    }

    public void SaveNewFile()
    {
        string path = SFB.StandaloneFileBrowser.SaveFilePanel(fileTypeDescription, "", defaultFileName, fileExtension);
        if (string.IsNullOrEmpty(path))
        {
            Debug.Log("No file selected for saving.");
            return;
        }
        lastFilePath = path;
        byte[] bytes = GetDataFromRuntime();
        System.IO.File.WriteAllBytes(path, bytes);

        // save filepath for next run to open immediately
        string configPath = Application.persistentDataPath + "/lastfile.txt";
        System.IO.File.WriteAllText(configPath, lastFilePath);
    }

    public void SaveFile()
    {
        if (string.IsNullOrEmpty(lastFilePath))
        {
            SaveNewFile();
            return;
        }
        byte[] bytes = GetDataFromRuntime();
        System.IO.File.WriteAllBytes(lastFilePath, bytes);
    }

    public void OpenFile(string path = "")
    {
        if (string.IsNullOrEmpty(path))
        {
            string[] paths = SFB.StandaloneFileBrowser.OpenFilePanel("Open File", "", fileExtension, false);
            if (paths == null || paths.Length == 0)
            {
                Debug.Log("No file selected.");
                return;
            }
            path = paths[0];
        }
        if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
        {
            Debug.LogError("Invalid file path: " + path);
            return;
        }
        lastFilePath = path;
        byte[] bytes = System.IO.File.ReadAllBytes(path);
        ReadFile(bytes);

        // save filepath for next run to open immediately
        string configPath = Application.persistentDataPath + "/lastfile.txt";
        System.IO.File.WriteAllText(configPath, lastFilePath);
    }

    public void OpenLastFile()
    {
        string configPath = Application.persistentDataPath + "/lastfile.txt";
        if (System.IO.File.Exists(configPath))
        {
            string path = System.IO.File.ReadAllText(configPath);
            if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
            {
                OpenFile(path);
            }
        }
    }

    public byte[] GetDataFromRuntime()
    {
        List<byte> bytes = new List<byte>();
        List<UILayer> ui_layers = UIManager.Instance.uiLayers;
        bytes.AddRange(BitConverter.GetBytes(ui_layers.Count));
        for (int i = 0; i < ui_layers.Count; i++)
        {
            // flag for shaker or pic
            ShakerConfig shakerConfig = ui_layers[i].shakerConfig;
            int isShaker = (shakerConfig == null) ? 0 : 1;
            bytes.AddRange(BitConverter.GetBytes(isShaker));
            //info string
            string info = ui_layers[i].GetInfo();
            byte[] infoBytes = Encoding.UTF8.GetBytes(info);
            bytes.AddRange(BitConverter.GetBytes(infoBytes.Length));
            if (infoBytes.Length > 0) bytes.AddRange(infoBytes);

            if (isShaker == 0)
            {
                //picture data
                Texture2D tex = ui_layers[i].GetTexture();
                byte[] texBytes = TextureToBytes(tex);
                int width = (tex == null) ? 0 : tex.width;
                int height = (tex == null) ? 0 : tex.height;
                bytes.AddRange(BitConverter.GetBytes(width));
                bytes.AddRange(BitConverter.GetBytes(height));
                bytes.AddRange(BitConverter.GetBytes(texBytes.Length));
                if (texBytes.Length > 0) bytes.AddRange(texBytes);
                //picConfig
                bytes.AddRange(BitConverter.GetBytes(ui_layers[i].picConfig.x));
                bytes.AddRange(BitConverter.GetBytes(ui_layers[i].picConfig.y));
                bytes.AddRange(BitConverter.GetBytes(ui_layers[i].picConfig.z));
            }
            else
            {
                //shakerConfig
                //mainTex
                Texture2D mainTex = shakerConfig.mainTex?.texture;
                byte[] mainTexBytes = TextureToBytes(mainTex);
                int mainWidth = (mainTex == null) ? 0 : mainTex.width;
                int mainHeight = (mainTex == null) ? 0 : mainTex.height;
                int mainLength = (mainTexBytes == null) ? 0 : mainTexBytes.Length;
                bytes.AddRange(BitConverter.GetBytes(mainWidth));
                bytes.AddRange(BitConverter.GetBytes(mainHeight));
                bytes.AddRange(BitConverter.GetBytes(mainLength));
                if (mainLength > 0) bytes.AddRange(mainTexBytes);
                //maskTex
                Texture2D maskTex = shakerConfig.maskTex?.texture;
                byte[] maskTexBytes = TextureToBytes(maskTex);
                int maskWidth = (maskTex == null) ? 0 : maskTex.width;
                int maskHeight = (maskTex == null) ? 0 : maskTex.height;
                int maskLength = (maskTexBytes == null) ? 0 : maskTexBytes.Length;
                bytes.AddRange(BitConverter.GetBytes(maskWidth));
                bytes.AddRange(BitConverter.GetBytes(maskHeight));
                bytes.AddRange(BitConverter.GetBytes(maskLength));
                if (maskLength > 0) bytes.AddRange(maskTexBytes);
                //other config
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.particleCount));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.rectSize.x));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.rectSize.y));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.rectSize.z));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.rectSize.w));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.forceRange));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.forceStrength));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.particleSize));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.useRotate));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.rotateSpeed));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.showMode));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.flip.x));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.flip.y));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.flip.z));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.flip.w));
                bytes.AddRange(BitConverter.GetBytes(shakerConfig.gravityScale));
            }
        }
        return bytes.ToArray();
    }

    public void ReadFile(byte[] bytes)
    {
        UIManager.Instance.ClearLayers();
        int index = 0;
        int layerCount = BitConverter.ToInt32(bytes, index);
        index += 4;
        for (int i = 0; i < layerCount; i++)
        {
            int isShaker = BitConverter.ToInt32(bytes, index);
            index += 4;
            //info string
            int infoLength = BitConverter.ToInt32(bytes, index);
            index += 4;
            string info = "";
            if (infoLength > 0)
            {
                info = Encoding.UTF8.GetString(bytes, index, infoLength);
                index += infoLength;
            }

            if (isShaker == 0)
            {
                //picture data
                int width = BitConverter.ToInt32(bytes, index);
                index += 4;
                int height = BitConverter.ToInt32(bytes, index);
                index += 4;
                int texLength = BitConverter.ToInt32(bytes, index);
                index += 4;
                byte[] texBytes = null;
                if (texLength > 0)
                {
                    texBytes = new byte[texLength];
                    Array.Copy(bytes, index, texBytes, 0, texLength);
                    index += texLength;
                }
                Texture2D tex = BytesToTexture(texBytes, width, height);
                //picConfig
                float scale = BitConverter.ToSingle(bytes, index);
                index += 4;
                float posX = BitConverter.ToSingle(bytes, index);
                index += 4;
                float posY = BitConverter.ToSingle(bytes, index);
                index += 4;

                Sprite sprite = null;
                if (tex != null)
                    sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100.0f);
                UILayer newLayer = UIManager.Instance.AddLayer(sprite, info, false);
                newLayer.picConfig = new Vector3(scale, posX, posY);
            }
            else
            {
                ShakerConfig shakerConfig = new ShakerConfig();
                //shakerConfig
                //mainTex
                int mainWidth = BitConverter.ToInt32(bytes, index);
                index += 4;
                int mainHeight = BitConverter.ToInt32(bytes, index);
                index += 4;
                int mainTexLength = BitConverter.ToInt32(bytes, index);
                index += 4;
                byte[] mainTexBytes = null;
                if (mainTexLength > 0)
                {
                    mainTexBytes = new byte[mainTexLength];
                    Array.Copy(bytes, index, mainTexBytes, 0, mainTexLength);
                    index += mainTexLength;
                }
                Texture2D mainTex = BytesToTexture(mainTexBytes, mainWidth, mainHeight);
                if (mainTex != null)
                    shakerConfig.mainTex = Sprite.Create(mainTex, new Rect(0, 0, mainTex.width, mainTex.height), new Vector2(0.5f, 0.5f), 100.0f);
                //maskTex
                int maskWidth = BitConverter.ToInt32(bytes, index);
                index += 4;
                int maskHeight = BitConverter.ToInt32(bytes, index);
                index += 4;
                int maskTexLength = BitConverter.ToInt32(bytes, index);
                index += 4;
                byte[] maskTexBytes = null;
                if (maskTexLength > 0)
                {
                    maskTexBytes = new byte[maskTexLength];
                    Array.Copy(bytes, index, maskTexBytes, 0, maskTexLength);
                    index += maskTexLength;
                }
                Texture2D maskTex = BytesToTexture(maskTexBytes, maskWidth, maskHeight);
                if (maskTex != null)
                    shakerConfig.maskTex = Sprite.Create(maskTex, new Rect(0, 0, maskTex.width, maskTex.height), new Vector2(0.5f, 0.5f), 100.0f);
                //add source
                UIManager.Instance.AddSource(shakerConfig.mainTex);
                UIManager.Instance.AddSource(shakerConfig.maskTex);
                //other config
                shakerConfig.particleCount = BitConverter.ToInt32(bytes, index);
                index += 4;
                float rectX = BitConverter.ToSingle(bytes, index);
                index += 4;
                float rectY = BitConverter.ToSingle(bytes, index);
                index += 4;
                float rectW = BitConverter.ToSingle(bytes, index);
                index += 4;
                float rectH = BitConverter.ToSingle(bytes, index);
                index += 4;
                shakerConfig.rectSize = new Vector4(rectX, rectY, rectW, rectH);
                shakerConfig.forceRange = BitConverter.ToInt32(bytes, index);
                index += 4;
                shakerConfig.forceStrength = BitConverter.ToSingle(bytes, index);
                index += 4;
                shakerConfig.particleSize = BitConverter.ToSingle(bytes, index);
                index += 4;
                shakerConfig.useRotate = BitConverter.ToBoolean(bytes, index);
                index += 1;
                shakerConfig.rotateSpeed = BitConverter.ToSingle(bytes, index);
                index += 4;
                shakerConfig.showMode = BitConverter.ToInt32(bytes, index);
                index += 4;
                float flipX = BitConverter.ToSingle(bytes, index);
                index += 4;
                float flipY = BitConverter.ToSingle(bytes, index);
                index += 4;
                float flipZ = BitConverter.ToSingle(bytes, index);
                index += 4;
                float flipW = BitConverter.ToSingle(bytes, index);
                index += 4;
                shakerConfig.flip = new Vector4(flipX, flipY, flipZ, flipW);
                shakerConfig.gravityScale = BitConverter.ToSingle(bytes, index);
                index += 4;
                UILayer newLayer = UIManager.Instance.AddLayer(null, info, false);
                newLayer.shakerConfig = shakerConfig;
            }
        }
        UIManager.Instance.ReBuildLayersLayout(true);
        ShakerBuilder.Instance.RebuildLayers();
    }


    public byte[] TextureToBytes(Texture2D texture)
    {
        if (texture == null) return null;
        return texture.EncodeToPNG(); // 也可以使用EncodeToJPG()
    }
    public Texture2D BytesToTexture(byte[] bytes, int width, int height)
    {
        if (bytes == null || bytes.Length == 0) return null;

        Texture2D texture = new Texture2D(width, height);
        texture.LoadImage(bytes); // 自动识别PNG/JPG格式
        return texture;
    }
}
