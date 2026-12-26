using UnityEngine;

// Keep the illustrated guide inside the canvas safe area, including short WebGL embeds.
[RequireComponent(typeof(RectTransform))]
public class GuideLayout : MonoBehaviour
{
    void OnEnable() => Fit();
    void OnRectTransformDimensionsChange() => Fit();

    void Fit()
    {
        var rect = (RectTransform)transform;
        if (!(rect.parent is RectTransform area) || rect.rect.width <= 0 || rect.rect.height <= 0) return;
        float scale = Mathf.Min(area.rect.width / rect.rect.width, area.rect.height / rect.rect.height);
        rect.localScale = Vector3.one * scale;
    }
}
