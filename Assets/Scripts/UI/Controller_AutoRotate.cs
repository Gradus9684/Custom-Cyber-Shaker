using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class Controller_AutoRotate : MonoBehaviour
{
    public TMP_InputField input_time;
    bool showInputField = false;
    string lastValue = "0";
    public void ShowOrHideInputField()
    {
        showInputField = !showInputField;
        input_time.gameObject.SetActive(showInputField);
        if (showInputField) input_time.text = lastValue;
    }

    public void OnValueChanged()
    {
        string value = input_time.text;
        if (float.TryParse(value, out float time))
        {
            if (time <= 0) time = 0;
            else time = Mathf.Max(2, time);
            CameraController.Instance.autoRotateTime = time;
            input_time.text = time.ToString("F2");
            lastValue = value;
        }
        else
        {
            input_time.text = lastValue;
        }
    }
}
