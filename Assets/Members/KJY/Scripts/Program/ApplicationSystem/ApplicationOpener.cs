using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.KJY.Scripts.Program.ApplicationSystem
{
    public class ApplicationOpener : AbstractOpener
    {
        [SerializeField] private ProgramInfoSO checkPassword;
        private ProgramInfoSO _programInfo;
        private ProgramEntry _programEntry;
        private IProgramManager _programManager;
        private FilePasswordEntry _passwordPrompt;
        
        public void Init(ProgramInfoSO infoData, ProgramEntry entry)
        {
            _programInfo = infoData;
            _programEntry = entry;
            
            _programManager = ServiceLocator.GetService<IProgramManager>();
        }
        
        internal ProgramEntry Entry => _programEntry;
        internal ProgramInfoSO Info => _programInfo;

        public override void OpenProgram()
        {
            CanOpen = false;

            if (_passwordPrompt != null)
            {
                _passwordPrompt.Enable();
                return;
            }

            if (_programEntry.IsLocked)
            {
                _passwordPrompt = ScriptableObject.CreateInstance<FilePasswordEntry>();
                _passwordPrompt.Init(_programEntry.Password, _programEntry.RenderOrder, this, _programEntry);
                _passwordPrompt.OnPasswordSuccess += OpenVerifiedProgram;
                _passwordPrompt.OnClose += ReleasePrompt;
                if (_programManager.MakeChain(checkPassword, _passwordPrompt) == null)
                    ReleasePrompt();
                return;
            }

            _programManager.MakeChain(_programInfo, _programEntry);
        }

        private void OpenVerifiedProgram()
        {
            _passwordPrompt.OnPasswordSuccess -= OpenVerifiedProgram;
            _programEntry.Unlock();
            if (_programManager.MakeChain(_programInfo, _programEntry) != null && _programEntry is FileEntry file)
                file.InFile?.Invoke();
        }

        private void ReleasePrompt()
        {
            _passwordPrompt.OnPasswordSuccess -= OpenVerifiedProgram;
            _passwordPrompt.OnClose -= ReleasePrompt;
            Destroy(_passwordPrompt);
            _passwordPrompt = null;
        }

        private void OnDestroy()
        {
            if (_passwordPrompt != null)
                _passwordPrompt.OnPasswordSuccess -= OpenVerifiedProgram;
        }
    }
}
