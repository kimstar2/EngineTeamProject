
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
    

    private void Awake()
    {
        _applicationOpener = GetComponent<ApplicationOpener>();

        _safeEntry = ScriptableObject.CreateInstance<SafeEntry>();
        _safeEntry.Init(ProgramRenderOrder.BackProgramTask, dialCode);
        _safeEntry.OnPasswordSuccess += OpenSafe;

        _applicationOpener.Init(safeInfo, _safeEntry);
    }

    private void OpenSafe()
    {
        if (safeRenderer != null && openedSprite != null)
            safeRenderer.sprite = openedSprite;
        onOpen?.Invoke();
    }

    private void OnDestroy()
    {
        if (_safeEntry == null)
            return;

        _safeEntry.OnPasswordSuccess -= OpenSafe;
        Destroy(_safeEntry);
    }
}
