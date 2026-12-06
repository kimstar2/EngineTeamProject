using System.Collections.Generic;
using _TevLib.ModuleSystem;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func;
using UnityEngine;

namespace Members.KJY.Scripts.Program.ApplicationSystem
{
    public class Application : ModuleOwner
    {
        public ProgramInfoSO ProgramInfo {get; private set;}
        
        public ApplicationDataBinder DataBinder {get; private set;}
        public ApplicationOpener Opener {get; private set;}
        
        protected override void InitializeModules()
        {
            base.InitializeModules();
            DataBinder = GetModule<ApplicationDataBinder>();
            Opener = GetModule<ApplicationOpener>();
        }

        public void Init(ProgramInfoSO info, ProgramEntry entry)
            => Init(info, entry, true);

        public void Init(ProgramInfoSO info, ProgramEntry entry, bool allowAwakeOpen)
        {
            ProgramInfo = info.Copy();

            DataBinder.Init(ProgramInfo, entry);
            GetModule<EntryIconView>().Bind(entry);
            Opener.Init(ProgramInfo,entry);
            
            if (allowAwakeOpen && entry.AwakeOpen && !Core.Saving.GameSaveSession.RestoringWindows)
                Opener.OpenProgram();
        }

        public void SetFunc(List<ProgramFunc> funcList)
        {
            ProgramInfo.FuncPrefabs.Clear();
            foreach (ProgramFunc func in funcList)
                ProgramInfo.AddFunc(func);
        }
    }
}
