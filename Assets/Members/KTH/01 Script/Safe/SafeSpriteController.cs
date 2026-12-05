using UnityEngine;

public class SafeSpriteController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer safeRenderer;
    [SerializeField] private Sprite openedSprite;

    private bool _isOpened;

    public void OpenSafe()
    {
        if (_isOpened) return;

        safeRenderer.sprite = openedSprite;
        _isOpened = true;
    }
}
