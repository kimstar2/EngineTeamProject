using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func.FuncFileExplorer;
using Members.KJY.Scripts.Program.System;
using NaughtyAttributes;
using UnityEngine;

namespace Members.KJY.Scripts.Program.ApplicationSystem
{
    public class ApplicationOwner : MonoBehaviour
    {
        [SerializeField] private bool isFile;
        [HideIf("isFile")]
        [SerializeField] private ProgramInfoSO programInfo;
        [HideIf("isFile")]
        [SerializeField] private ProgramEntry programEntry;
        [ShowIf("isFile")]
        [SerializeField] private FileEntry fileEntry;
        private IApplicationManager _appManager;

        private void Start()
        { 
            _appManager = ServiceLocator.GetService<IApplicationManager>();
        }

        public void Make()
        {
            if (isFile)
                _appManager.MakeFile(fileEntry);
            else
                _appManager.Make(programInfo,programEntry);
        }
    }
}