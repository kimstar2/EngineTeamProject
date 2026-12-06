
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.ApplicationSystem;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(ApplicationOpener))]
public class SafeApplicationSetup : MonoBehaviour
{
    [Header("Safe")]
    [SerializeField] private ProgramInfoSO safeInfo;
    [SerializeField] private string dialCode;

    [Header("Safe Image")]
    [SerializeField] private SpriteRenderer safeRenderer;
    [SerializeField] private Sprite openedSprite;

    [Header("Event")] 
    [SerializeField] private UnityEvent onOpen;
    
    private ApplicationOpener _applicationOpener;
    private SafeEntry _safeEntry;
    internal SafeEntry Entry => _safeEntry;
    internal bool Opened { get; private set; }
    

    private void Awake()
    {
        _applicationOpener = GetComponent<ApplicationOpener>();

        _safeEntry = ScriptableObject.CreateInstance<SafeEntry>();
        _safeEntry.Init(ProgramRenderOrder.BackProgramTask, dialCode);
        if (Opened) _safeEntry.RestoreOpened();
        _safeEntry.OnPasswordSuccess += OpenSafe;

        _applicationOpener.Init(safeInfo, _safeEntry);
    }

    private void OpenSafe()
    {
        ApplyOpenedSprite();
        onOpen?.Invoke();
    }

    private void ApplyOpenedSprite()
    {
        Opened = true;
        if (safeRenderer != null && openedSprite != null) safeRenderer.sprite = openedSprite;
    }

    internal void RestoreOpened()
    {
        ApplyOpenedSprite();
        if (TryGetComponent(out BoxCollider2D trigger)) trigger.enabled = false;
        if (_safeEntry != null) _safeEntry.RestoreOpened();
    }

    private void OnDestroy()
    {
        if (_safeEntry == null)
            return;

        _safeEntry.OnPasswordSuccess -= OpenSafe;
        Destroy(_safeEntry);
    }
}
