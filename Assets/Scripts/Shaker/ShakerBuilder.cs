using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShakerBuilder : MonoBehaviour
{
    public static ShakerBuilder Instance;
    private void Awake()
    {
        Instance = this;
    }

    public Mesh stillPicMesh;
    public Shader stillPicShader;
    public Shader shakerShader;

    [HideInInspector] public List<GameObject> layers = new List<GameObject>();
    public GameObject shakerPrefab;

    [HideInInspector] public bool isLoop = false;


    public void Start()
    {

    }

    public void ClearLayers()
    {
        for (int i = layers.Count - 1; i >= 0; i--)
        {
            if (layers[i] != null)
            {
                Destroy(layers[i]);
            }
        }
        layers.Clear();
    }

    public void RebuildLayers()
    {
        ClearLayers();
        List<UILayer> ui_layers = UIManager.Instance.uiLayers;
        for (int i = 0; i < ui_layers.Count; i++)
        {
            if (ui_layers[i].shakerConfig == null)
                this.layers.Add(CreatePic(ui_layers[i], i));
            else
                this.layers.Add(CreateShaker(ui_layers[i], i));
        }
    }

    public GameObject CreatePic(UILayer ui_layer, int index)
    {
        Texture2D tex = ui_layer.image.sprite.texture;

        GameObject go = new GameObject("mesh");
        Vector2 scalexy = new Vector2(tex.width, tex.height) / Mathf.Max(tex.width, tex.height) * 10.24f;
        go.transform.localScale = new Vector3(scalexy.x, scalexy.y, 1);

        MeshFilter mf = go.AddComponent<MeshFilter>();
        mf.mesh = stillPicMesh;

        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        Material mat = new Material(stillPicShader);
        mat.mainTexture = tex;
        mat.renderQueue = 3000 + index; // 确保渲染顺序
        mr.material = mat;

        GameObject goParent = new GameObject(index + "_Pic_" + tex.name);
        go.transform.parent = goParent.transform;
        goParent.transform.position = new Vector3(ui_layer.picConfig.y, ui_layer.picConfig.z, 0);
        goParent.transform.localScale = new Vector3(ui_layer.picConfig.x, ui_layer.picConfig.x, 1);
        goParent.SetActive(true);
        return goParent;
    }

    public GameObject CreateShaker(UILayer ui_layer, int index)
    {
        GameObject go = Instantiate(shakerPrefab);
        go.name = index + "_Shaker";
        ShakerManager sm = go.GetComponent<ShakerManager>();
        sm.Initialize(ui_layer.shakerConfig);
        sm.shakerMaterialSurface = new Material(shakerShader);
        sm.shakerMaterialSurface.renderQueue = 3000 + index; // 确保渲染顺序
        go.SetActive(true);
        return go;
    }

    public void ChangeLoop(bool loop)
    {
        isLoop = loop;
        foreach (ShakerManager sm in FindObjectsOfType<ShakerManager>())
        {
            sm.SetLoop(loop);
        }
    }
}
