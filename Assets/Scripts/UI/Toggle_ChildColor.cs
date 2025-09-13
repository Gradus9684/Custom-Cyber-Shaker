using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UI{
public class Toggle_ChildColor : Toggle
{
    List<Graphic> graphics;
    protected override void Awake()
    {
        base.Awake();
        graphics = new List<Graphic>(GetComponentsInChildren<Graphic>());
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);
        Color targetColor = Color.white;
        switch (state)
        {
            case SelectionState.Normal:
                targetColor = colors.normalColor;
                break;
            case SelectionState.Highlighted:
                targetColor = colors.highlightedColor;
                break;
            case SelectionState.Pressed:
                targetColor = colors.pressedColor;
                break;
            case SelectionState.Selected:
                targetColor = colors.selectedColor;
                break;
            case SelectionState.Disabled:
                targetColor = colors.disabledColor;
                break;
        }
        foreach (var g in graphics)
        {
            g.CrossFadeColor(targetColor, colors.fadeDuration, true, true);
        }
    }
}}