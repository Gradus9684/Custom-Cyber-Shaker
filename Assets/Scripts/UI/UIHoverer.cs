using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIHoverer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	public string hoverText;
	public void OnPointerEnter(PointerEventData eventData)
	{
		UITip.Instance.ShowTip(hoverText);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		UITip.Instance.HideTip();
	}
}