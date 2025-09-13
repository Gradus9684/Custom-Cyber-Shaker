using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ShakerManager : MonoBehaviour
{
    int deltaTimeID = Shader.PropertyToID("deltaTime");
    int totalTimeID = Shader.PropertyToID("totalTime");
    int gravityID = Shader.PropertyToID("gravity");
    int particlesID = Shader.PropertyToID("particles");
    int forceRangeID = Shader.PropertyToID("forceRange");
    int forceStrengthID = Shader.PropertyToID("forceStrength");
    int rotationsID = Shader.PropertyToID("rotations");

    int sizeID = Shader.PropertyToID("_Size");
    int showSizeID = Shader.PropertyToID("_ShowSize");
    int rotateSpeedID = Shader.PropertyToID("_RotateSpeed");

    public ComputeShader shakerShader;
    public Material shakerMaterialSurface;
    public Mesh particleMesh;
    [HideInInspector] public Texture2D mainTex;
    [HideInInspector] public Texture2D maskTex;
    public Texture2D noiseTex;
    [HideInInspector] public Vector4 flip = new Vector4(1, 1, 0, 0);
    
    public int particleCount = 1024;
    public Vector3 gravity = new Vector4(0, -9.81f, 0);
    public float gravityScale = 1.0f;
    public Vector3Int gridSize = new Vector3Int(1, 1, 1);
    public int forceRange = 10;
    public float forceStrength = 10.0f;
    public float size = 1.0f;
    public float showSize = 10.0f;
    public bool useRotate = false;
    [Range(0.0f, 0.02f)]public float rotateSpeed = 0.02f;

    public enum EShowMode
    {
        ShowByUV = 0,
        ShowByWorldPos = 1,
        ShowById = 2,
    }

    public EShowMode showMode = EShowMode.ShowByUV;
    Vector4 rect;
    

    struct ShakerParticle
    {
        public Vector3Int gridPosition;
        public Vector3 innerPosition;
        public Vector3 velocity;
    }
    ShakerParticle[] particles;
    int[] gridOccupied;

    ComputeBuffer particleBuffer;
    ComputeBuffer gridBuffer;
    ComputeBuffer directionBuffer;
    ComputeBuffer rotationBuffer;

    public void Initialize(ShakerConfig config)
    {
        particleCount = config.particleCount;
        rect = config.rectSize;
        gridSize = new Vector3Int
        (
            Mathf.CeilToInt((config.rectSize.z - config.rectSize.x) * 50.0f), 
            Mathf.CeilToInt((config.rectSize.w - config.rectSize.y) * 50.0f),
            4
        );
        forceRange = config.forceRange;
        forceStrength = config.forceStrength;
        size = config.particleSize;
        showSize = config.rectSize.z - config.rectSize.x;
        useRotate = config.useRotate;
        rotateSpeed = config.rotateSpeed / 100.0f;
        showMode = (EShowMode)config.showMode;

        mainTex = config.mainTex?.texture;
        maskTex = config.maskTex?.texture;
        flip = config.flip;
        gravityScale = config.gravityScale;
    }

    // Start is called before the first frame update
    void Start()
    {
        shakerShader = Instantiate(shakerShader);

        particles = new ShakerParticle[particleCount];
        gridOccupied = new int[gridSize.x * gridSize.y * gridSize.z];
        for (int i = 0; i < particleCount; i++)
        {
            if (i >= gridSize.x * gridSize.y * gridSize.z) break;
            Vector3Int gridPos = Vector3Int.zero;
            gridPos.x = i % gridSize.x;
            gridPos.z = (i / gridSize.x) % gridSize.z;
            gridPos.y = gridSize.y - ((i / (gridSize.x * gridSize.z)) % gridSize.y) - 1;
            particles[i].gridPosition = gridPos;
            particles[i].innerPosition = new Vector3(
                gridPos.x,
                gridPos.y,
                gridPos.z
            );
            particles[i].velocity = Vector3.zero;
            gridOccupied[gridPos.x + gridPos.y * gridSize.x + gridPos.z * gridSize.x * gridSize.y] = 1;
        }
        particleBuffer = new ComputeBuffer(particleCount, sizeof(float) * 6 + sizeof(int) * 3);
        particleBuffer.SetData(particles);
        rotationBuffer = new ComputeBuffer(particleCount, sizeof(float) * 3);
        shakerShader.SetVector("gridSize", new Vector4(gridSize.x, gridSize.y, gridSize.z, 1));
        shakerShader.SetBuffer(0, particlesID, particleBuffer);
        shakerShader.SetBuffer(0, rotationsID, rotationBuffer);

        gridBuffer = new ComputeBuffer(gridSize.x * gridSize.y * gridSize.z, sizeof(int));
        gridBuffer.SetData(gridOccupied);
        shakerShader.SetBuffer(0, "gridOccupied", gridBuffer);

        Vector3Int[] directions = new Vector3Int[27]
        {
            new Vector3Int(-1, -1, -1), new Vector3Int(0, -1, -1), new Vector3Int(1, -1, -1),
            new Vector3Int(-1,  0, -1), new Vector3Int(0,  0, -1), new Vector3Int(1,  0, -1),
            new Vector3Int(-1,  1, -1), new Vector3Int(0,  1, -1), new Vector3Int(1,  1, -1),

            new Vector3Int(-1, -1,  0), new Vector3Int(0, -1,  0), new Vector3Int(1, -1,  0),
            new Vector3Int(-1,  0,  0), new Vector3Int(0,  0,  0), new Vector3Int(1,  0,  0),
            new Vector3Int(-1,  1,  0), new Vector3Int(0,  1,  0), new Vector3Int(1,  1,  0),

            new Vector3Int(-1, -1,  1), new Vector3Int(0, -1,  1), new Vector3Int(1, -1,  1),
            new Vector3Int(-1,  0,  1), new Vector3Int(0,  0,  1), new Vector3Int(1,  0,  1),
            new Vector3Int(-1,  1,  1), new Vector3Int(0,  1,  1), new Vector3Int(1,  1,  1),
        };
        directionBuffer = new ComputeBuffer(27, sizeof(int) * 3);
        directionBuffer.SetData(directions);
        shakerShader.SetBuffer(0, "twentySevenDirections", directionBuffer);
        shakerShader.SetTexture(0, "_NoiseTex", noiseTex);

        shakerShader.SetInt("isLoop", ShakerBuilder.Instance.isLoop ? 1 : 0);

        shakerMaterialSurface.SetTexture("_MainTex", mainTex);
        shakerMaterialSurface.SetTexture("_MaskTex", maskTex);
        shakerMaterialSurface.SetTexture("_NoiseTex", noiseTex);
        shakerMaterialSurface.SetVector("_Flipbook", flip);

        shakerMaterialSurface.SetBuffer(particlesID, particleBuffer);
        shakerMaterialSurface.SetBuffer(rotationsID, rotationBuffer);
        shakerMaterialSurface.SetVector("gridSize", new Vector4(gridSize.x, gridSize.y, gridSize.z, 1));
        shakerMaterialSurface.SetVector("worldRect", rect);

        shakerMaterialSurface.SetFloat(sizeID, showSize / (gridSize.x - 1f) * size);
        shakerMaterialSurface.SetFloat(showSizeID, showSize);

        switch (showMode)
        {
            case EShowMode.ShowByUV:
                shakerMaterialSurface.DisableKeyword("Use_Id");
                shakerMaterialSurface.DisableKeyword("Use_WorldPos");
                break;
            case EShowMode.ShowByWorldPos:
                shakerMaterialSurface.EnableKeyword("Use_WorldPos");
                shakerMaterialSurface.DisableKeyword("Use_Id");
                break;
            case EShowMode.ShowById:
                shakerMaterialSurface.EnableKeyword("Use_Id");
                shakerMaterialSurface.DisableKeyword("Use_WorldPos");
                break;
        }

        ApplyRotate();
    }

    void Update()
    {
        shakerShader.SetFloat(deltaTimeID, Time.deltaTime);
        shakerShader.SetFloat(totalTimeID, Time.time);
        gravity = CameraController.Instance.gravityDir * -9.81f * gravityScale * CameraController.Instance.globalGravityScale;
        shakerShader.SetVector(gravityID, new Vector4(gravity.x, gravity.y, gravity.z, 1));
        shakerShader.SetInt(forceRangeID, forceRange);
        shakerShader.SetFloat(forceStrengthID, forceStrength);
        shakerShader.SetFloat(rotateSpeedID, rotateSpeed);
        
        int threadGroups = Mathf.CeilToInt(particleCount / 64f);
        shakerShader.Dispatch(0, threadGroups, 1, 1);

        Graphics.DrawMeshInstancedProcedural(particleMesh, 0, shakerMaterialSurface, new Bounds(Vector3.zero, Vector3.one * 20f), particleCount);
    }

    public void SwitchRotate()
    {
        useRotate = !useRotate;
        ApplyRotate();
    }

    void ApplyRotate()
    {
        if (useRotate)
            shakerMaterialSurface.EnableKeyword("Use_Rotate");
        else
            shakerMaterialSurface.DisableKeyword("Use_Rotate");
    }

    public void SetLoop(bool loop)
    {
        shakerShader.SetInt("isLoop", loop ? 1 : 0);
    }

    void OnDestroy()
    {
        if (particleBuffer != null)
        {
            particleBuffer.Release();
        }
        if (gridBuffer != null)
        {
            gridBuffer.Release();
        }
        if (directionBuffer != null)
        {
            directionBuffer.Release();
        }
        if (rotationBuffer != null)
        {
            rotationBuffer.Release();
        }
    }
}

public class ShakerConfig
{
    public int particleCount = 1024;
    public Vector4 rectSize = new Vector4(-5.12f, -2.88f, 5.12f, 2.88f);
    public int forceRange = 10;
    public float forceStrength = 10.0f;
    public float particleSize = 1.0f;
    public bool useRotate = true;
    public float rotateSpeed = 1f;
    public int showMode = 0;
    public Sprite mainTex;
    public Sprite maskTex;
    public Vector4 flip = new Vector4(1, 1, 0, 0);
    public float gravityScale = 1.0f;
}