using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class WindowFunctions : MonoBehaviour
{
    public Toggle toggle_everything;
    public Toggle toggle_editor;
    public Toggle toggle_camera;
    public Toggle toggle_through;
    public Toggle toggle_transparent;

    public CanvasGroup downGroup;
    public CanvasGroup leftGroup;
    public CanvasGroup[] rightGroups;
    public CanvasGroup midGroup;
    public Transform midParent;

    Controller_Rotate controller_rotate;

    int state = 0;

    private void Start()
    {
        controller_rotate = FindObjectOfType<Controller_Rotate>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (toggle_everything.isOn && toggle_everything.interactable) toggle_everything.isOn = false;
            else if (toggle_through.interactable) toggle_through.isOn = false;
        }
    }

    public int GetState()
    {
        int temp = 0;
        if (toggle_editor.isOn) temp |= 1;
        if (toggle_camera.isOn) temp |= 2;
        if (toggle_through.isOn) temp |= 4;
        if (toggle_transparent.isOn) temp |= 8;
        return temp;
    }

    public void OnToggleEverything(bool value)
    {
        if (value)
        {
            state = GetState();
            toggle_editor.isOn = true;
            toggle_camera.isOn = true;
            toggle_through.isOn = true;
            toggle_transparent.isOn = true;
        }
        else
        {
            toggle_editor.isOn = (state & 1) != 0;
            toggle_camera.isOn = (state & 2) != 0;
            toggle_through.isOn = (state & 4) != 0;
            toggle_transparent.isOn = (state & 8) != 0;
        }
    }

    public void HideEditor(bool hide)
    {
        toggle_editor.interactable = false;
        toggle_everything.interactable = false;
        foreach (var g in rightGroups)
        {
            g.gameObject.SetActive(true);
            g.DOKill();
            g.DOFade(hide ? 0 : 1, 1f).SetEase(Ease.OutExpo);
            g.transform.DOLocalMoveX(hide ? g.transform.localPosition.x + 300 : g.transform.localPosition.x - 300, 1f).SetEase(Ease.OutExpo).OnComplete(() =>
            {
                g.gameObject.SetActive(!hide);
            });
        }
        leftGroup.gameObject.SetActive(true);
        leftGroup.DOKill();
        leftGroup.DOFade(hide ? 0 : 1, 1f).SetEase(Ease.OutExpo);
        leftGroup.transform.DOLocalMoveX(hide ? leftGroup.transform.localPosition.x - 60 : leftGroup.transform.localPosition.x + 60, 1f).SetEase(Ease.OutExpo).OnComplete(() =>
        {
            leftGroup.gameObject.SetActive(!hide);
            toggle_editor.interactable = true;
            CameraController.Instance.editorActive = !hide;
            toggle_everything.interactable = true;
        });
        midParent.DOKill();
        midParent.DOLocalMoveX(hide ? 0 : -170, 1f).SetEase(Ease.OutExpo);
        CameraController.Instance.editorActive = false;
        CameraController.Instance.MoveX(!hide);
    }

    public void HideCamera(bool hide)
    {
        toggle_camera.interactable = false;
        toggle_everything.interactable = false;
        midGroup.gameObject.SetActive(true);
        midGroup.DOKill();
        midGroup.DOFade(hide ? 0 : 1, 1f).SetEase(Ease.OutExpo);
        midGroup.transform.localScale = hide ? new Vector3(1, 1, 1) : new Vector3(1.5f, 1.5f, 1);
        midGroup.transform.DOScale(hide ? new Vector3(1.5f, 1.5f, 1) : new Vector3(1, 1, 1), 1f).SetEase(Ease.OutExpo).OnComplete(() =>
        {
            midGroup.gameObject.SetActive(!hide);
            toggle_camera.interactable = true;
            toggle_everything.interactable = true;
        });
    }

    public void HideDownPanel(bool hide)
    {
        toggle_through.interactable = false;
        toggle_everything.interactable = false;
        downGroup.DOKill();
        downGroup.DOFade(hide ? 0 : 1, 1f).SetEase(Ease.OutExpo);
        downGroup.transform.DOLocalMoveY(hide ? downGroup.transform.localPosition.y - 100 : downGroup.transform.localPosition.y + 100, 1f).SetEase(Ease.OutExpo).OnComplete(() =>
        {
            toggle_through.interactable = true;
            toggle_everything.interactable = true;
        });
        if (hide) WindowController.Instance.EnableMouseThrough();
        else WindowController.Instance.DisableMouseThrough();

        CameraController.Instance.showModeEnabled = hide;
        controller_rotate.Reset();
    }

    public void SetTransparent(bool transparent)
    {
        if (transparent) WindowController.Instance.LaunchTransparent();
        else WindowController.Instance.RestoreWindow();
    }
}
