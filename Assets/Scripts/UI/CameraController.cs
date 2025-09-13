using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance;
    private void Awake()
    {
        Instance = this;
    }

    Canvas canvas;
    [HideInInspector] public Camera cam;
    Transform baseTransform;

    [HideInInspector] public Vector3 gravityDir = new Vector3(0, -1, 0);
    [HideInInspector] public float globalGravityScale = 1.0f;
    [HideInInspector] public bool showModeEnabled = false;
    [HideInInspector] public float autoRotateTime = 0;
    float autoRotateTimer = 0;


    [HideInInspector] public bool editorActive = true;
    // Start is called before the first frame update
    void Start()
    {
        canvas = FindObjectOfType<Canvas>();
        cam = Camera.main;
        baseTransform = transform.parent;
        MoveX(true);
    }

    void Update()
    {
        gravityDir = baseTransform.up;
        if (editorActive) cam.transform.localPosition = new Vector3(GetTargetX(), 0, 0);
        else if (showModeEnabled && autoRotateTime > 0)
        {
            autoRotateTimer += Time.deltaTime;
            if (autoRotateTimer >= autoRotateTime)
            {
                autoRotateTimer = 0;
                float targetAngle = baseTransform.localEulerAngles.z + 180;
                SetRotation(targetAngle, true);
            }
        }
    }

    public void SetRotation(float angle, bool useAnim = false)
    {
        baseTransform.DOKill();
        if (!useAnim)
        {
            baseTransform.localRotation = Quaternion.Euler(0, 0, angle);
            return;
        }
        baseTransform.DOLocalRotate(new Vector3(0, 0, angle), 1f).SetEase(Ease.OutExpo);
    }

    public void MoveX(bool uiActive)
    {
        float targetX = uiActive ? GetTargetX() : 0;
        Vector3 targetPos = new Vector3(targetX, 0, 0);
        cam.transform.DOKill();
        cam.transform.DOLocalMove(targetPos, 1f).SetEase(Ease.OutExpo);
    }

    float GetTargetX()
    {
        float screenX = (60 * canvas.scaleFactor + (Screen.width - 400 * canvas.scaleFactor)) / 2f;
        float screenDelta = Screen.width / 2f - screenX;
        float worldDelta = screenDelta * (cam.orthographicSize * 2f) / Screen.height;
        return worldDelta;
    }
}
