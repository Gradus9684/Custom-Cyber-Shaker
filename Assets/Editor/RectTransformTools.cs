using UnityEngine;
using UnityEditor;

public class RectTransformTools
{
    [MenuItem("Tools/UI/Anchors To Corners %&a")] // Ctrl+Alt+A
    static void AnchorsToCorners()
    {
        foreach (GameObject obj in Selection.gameObjects)
        {
            RectTransform t = obj.GetComponent<RectTransform>();
            if (t == null || t.parent == null) continue;

            RectTransform pt = t.parent as RectTransform;

            Vector2 newMin = new Vector2(
                t.anchorMin.x + t.offsetMin.x / pt.rect.width,
                t.anchorMin.y + t.offsetMin.y / pt.rect.height);

            Vector2 newMax = new Vector2(
                t.anchorMax.x + t.offsetMax.x / pt.rect.width,
                t.anchorMax.y + t.offsetMax.y / pt.rect.height);

            t.anchorMin = newMin;
            t.anchorMax = newMax;
            t.offsetMin = t.offsetMax = Vector2.zero;
        }
    }
}
