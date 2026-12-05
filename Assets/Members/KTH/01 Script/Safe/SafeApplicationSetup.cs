
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.ApplicationSystem;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

[RequireComponent(typeof(ApplicationOpener))]
public class SafeApplicationSetup : MonoBehaviour
{
    [Header("Safe")]
    [SerializeField] private ProgramInfoSO safeInfo;

    [Header("Safe Image")]
    [SerializeField] private SpriteRenderer safeRenderer;
    [SerializeField] private Sprite openedSprite;

    private ApplicationOpener _applicationOpener;
    private SafeEntry _safeEntry;

    private void Awake()
    {
        _applicationOpener = GetComponent<ApplicationOpener>();

        _safeEntry = ScriptableObject.CreateInstance<SafeEntry>();
        _safeEntry.Init(ProgramRenderOrder.FrontProgramTask);
        _safeEntry.OnPasswordSuccess += OpenSafe;

        _applicationOpener.Init(safeInfo, _safeEntry);
    }

    private void OpenSafe()
    {
        if (safeRenderer != null && openedSprite != null)
            safeRenderer.sprite = openedSprite;
    }

    private void OnDestroy()
    {
        if (_safeEntry == null)
            return;

        _safeEntry.OnPasswordSuccess -= OpenSafe;
        Destroy(_safeEntry);
    }
}
