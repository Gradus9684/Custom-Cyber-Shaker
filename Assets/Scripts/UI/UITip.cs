using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UITip : MonoBehaviour
{
    public static UITip Instance;
    public TextMeshProUGUI tipText;

    RectTransform rectTransform;

    private void Awake()
    {
        Instance = this;
        rectTransform = transform.GetChild(0).GetComponent<RectTransform>();
        gameObject.SetActive(false);
    }

    public void ShowTip(string text, float duration = 2.0f)
    {
        tipText.text = text;
        gameObject.SetActive(true);
        SetPosition();
    }

    public void HideTip()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (gameObject.activeSelf)
        {
            SetPosition();
        }
    }

    private void SetPosition()
    {
        Vector3 targetPos = Input.mousePosition + new Vector3(2, 2, 0);
        if (targetPos.x + rectTransform.sizeDelta.x > Screen.width)
            targetPos.x = Screen.width - rectTransform.sizeDelta.x;
        if (targetPos.y + rectTransform.sizeDelta.y > Screen.height)
            targetPos.y = Screen.height - rectTransform.sizeDelta.y;
        rectTransform.position = targetPos;
    }
}
