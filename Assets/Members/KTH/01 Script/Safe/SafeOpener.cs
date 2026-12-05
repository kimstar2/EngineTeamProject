using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.KJY.Scripts.Program.ApplicationSystem
{
    public class SafeOpener : AbstractOpener
    {
        [Header("Program")]
        [SerializeField] private ProgramInfoSO safeInfo;

        [Header("Safe Image")]
        [SerializeField] private SpriteRenderer safeRenderer;
        [SerializeField] private Sprite openedSprite;

        private IProgramManager _programManager;
        private SafeEntry _safeEntry;

        private void Awake()
        {
            _programManager = ServiceLocator.GetService<IProgramManager>();

            InitializeSafeEntry();
        }

        private void InitializeSafeEntry()
        {
            _safeEntry = ScriptableObject.CreateInstance<SafeEntry>();
            _safeEntry.Init(ProgramRenderOrder.FrontProgramTask);

            _safeEntry.OnPasswordSuccess += OpenSafe;
        }

        public override void OpenProgram()
        {
            CanOpen = false;

            if (safeInfo == null || _safeEntry == null || _programManager == null)
                return;

            _programManager.MakeChain(safeInfo, _safeEntry);
        }

        private void OpenSafe()
        {
            if (safeRenderer == null || openedSprite == null)
                return;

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
}
