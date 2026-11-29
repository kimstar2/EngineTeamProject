using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using _TevLib.CoreLib.EventSystem;
using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Caster;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func.FuncFileExplorer;
using Members.KJY.Scripts.Program.System;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Inventory
{
    public class InventoryFile : FileExplorerCaster
    {
        [SerializeField] private EventChannelSO eventChannel;
        [SerializeField] private ProgramInfoSO fileBase;
        [SerializeField] private FileEntry fileEntry;
        [SerializeField] private FuncFileExplorer fileExplorerBase;
        public ProgramController MyProgram { get; private set; }
        private IProgramManager _programManager;
        private FileEntry _instantiateEntry;
        private readonly Dictionary<ProgramController,FuncFileExplorer> _openedExplorer = new();

        private void Start()
        {
            _programManager = ServiceLocator.GetService<IProgramManager>();
            _instantiateEntry = Instantiate(fileEntry);
            
            eventChannel.AddListener<OnAddItem>(HandlerAddItem);
        }

        private void OnDestroy()
        {
            eventChannel.RemoveListener<OnAddItem>(HandlerAddItem);
        }

        private void HandlerAddItem(OnAddItem e) => Add(e.AddEntry);

        public void Make()
        {
            FuncFileExplorer explorer = Instantiate(fileExplorerBase);
            explorer.SetFileData(_instantiateEntry);
            ProgramInfoSO realInfo = Instantiate(fileBase);
            realInfo.SetName(fileEntry.ProgramName);
            realInfo.AddFunc(explorer);
            MyProgram = _programManager.MakeChain(realInfo, _instantiateEntry);
            Destroy(explorer.gameObject);

            if (MyProgram.ProgramReadonlyDict.TryGetValue(ProgramState.Closed, out var d))
            {
                d.OnExecute += HandleCloseProgram;
                Cast(MyProgram);
                _openedExplorer.Add(MyProgram,FileExplorer);
            }
            
        }

        private void HandleCloseProgram(ProgramSystemBase close)
        {
            close.OnExecute -= HandleCloseProgram;
            _openedExplorer.Remove(close.ProgramCon);
            // ex.Remove();
        }

        public void Add(ProgramEntry entry)
        {
            _instantiateEntry.ProgramList.Add(entry);

            if (MyProgram == null || MyProgram.IsClosing ||
                MyProgram.SystemStateMachine.CurrentProgramState == ProgramState.Closed) return;

            foreach (FuncFileExplorer f in _openedExplorer.Values)
            {
                f.MakeApp(entry);
            }
        }
    }
}