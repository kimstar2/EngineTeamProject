using UnityEngine;
using UnityEngine.UI;

// All maskable graphics under this target keep their authored layout.
[AddComponentMenu("UI/UV Lens Target")]
public class UVLensTarget : RectMask2D
{
    private Canvas _rootCanvas;

    protected override void OnEnable()
    {
        base.OnEnable();
        CacheCanvas();
    }

    protected override void OnCanvasHierarchyChanged()
    {
        base.OnCanvasHierarchyChanged();
        CacheCanvas();
    }

    private void CacheCanvas()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        _rootCanvas = canvas != null ? canvas.rootCanvas : null;
    }

    public override void PerformClipping()
    {
        if (Application.IsPlaying(gameObject) && _rootCanvas != null)
        {
            Rect area = canvasRect;
            UVLens lens = UVLens.Active;
            Vector4 inset;
            if (lens != null && lens.TryGetBounds(_rootCanvas, rectTransform, out Rect light))
            {
                inset = new Vector4(
                    Mathf.Max(0f, light.xMin - area.xMin),
                    Mathf.Max(0f, light.yMin - area.yMin),
                    Mathf.Max(0f, area.xMax - light.xMax),
                    Mathf.Max(0f, area.yMax - light.yMax));
            }
            else
            {
                // An empty clip also hides newly enabled children before their first draw.
                inset = new Vector4(area.width + 1f, 0f, 0f, 0f);
            }

            if (padding != inset)
                padding = inset;
        }

        base.PerformClipping();
    }
}
