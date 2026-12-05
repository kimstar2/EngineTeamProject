using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class UVLens : MonoBehaviour
{
    public static UVLens Active { get; private set; }

    private readonly Vector3[] _corners = new Vector3[4];
    private RectTransform _rect;
    private Canvas _rootCanvas;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetActive() => Active = null;

    private void OnEnable()
    {
        _rect = (RectTransform)transform;
        OnCanvasHierarchyChanged();
        Active = this;
    }

    private void OnCanvasHierarchyChanged()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        _rootCanvas = canvas != null ? canvas.rootCanvas : null;
    }

    private void OnDisable()
    {
        if (Active == this)
            Active = null;
    }

    // RectMask2D measures clipping and padding in root-canvas coordinates.
    public bool TryGetBounds(Canvas targetCanvas, RectTransform targetPlane, out Rect bounds)
    {
        bounds = default;
        if (_rootCanvas == null || _rootCanvas.targetDisplay != targetCanvas.targetDisplay)
            return false;

        Camera lensCamera = GetCamera(_rootCanvas);
        Camera targetCamera = GetCamera(targetCanvas);
        bool projectToTarget = _rootCanvas != targetCanvas || (lensCamera != null && !lensCamera.orthographic);
        Vector2 min = Vector2.positiveInfinity;
        Vector2 max = Vector2.negativeInfinity;
        _rect.GetWorldCorners(_corners);

        foreach (Vector3 corner in _corners)
        {
            Vector3 world = corner;
            if (projectToTarget)
            {
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(lensCamera, corner);
                if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(targetPlane, screen, targetCamera, out world))
                    return false;
            }

            Vector2 point = targetCanvas.transform.InverseTransformPoint(world);
            min = Vector2.Min(min, point);
            max = Vector2.Max(max, point);
        }

        bounds = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        return bounds.width > 0f && bounds.height > 0f;
    }

    private static Camera GetCamera(Canvas canvas) =>
        canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
}
