    using System;
using System.Collections.Generic;
using System.Linq;
using _TevLib.ModuleSystem;
using DG.Tweening;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func;
using Members.KJY.Scripts.Program.System;
using Members.KJY.Scripts.Program.TaskBar;
using Members.KJY.Scripts.Utils.Mono;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
namespace Members.KJY.Scripts.Program
{
    [Serializable]
    public struct ProgramSystems
    {
        [field:SerializeField] public ProgramState ProgramState { get; private set; }
        [field:SerializeField] public SystemStateSO System { get; private set; }
        [field:SerializeField] public bool HideButton { get; private set; }

        internal ProgramSystems(ProgramState state, SystemStateSO system, bool hidden)
        {
            ProgramState = state;
            System = system;
            HideButton = hidden;
        }
    }
    public class ProgramController : ModuleOwner
    {
        [field: Header("System Setting")] 
        [field: HorizontalLine(color: EColor.Gray)]
        [field: SerializeField] public CanvasGroup CanvasGroup { get; private set; }
        [field: SerializeField] public SystemStateMachine SystemStateMachine { get; private set; } = new();
        [field:SerializeField] public Transform ProgramParent { get; private set; }
        [field:SerializeField] public Transform FuncParent { get; private set; }
        [field:SerializeField] public MonoRect ProgramRect { get; private set; }
        [field:SerializeField] public MonoRect BottomBar { get; private set; }
        
        [field:Header("Event Setting")]
        [field:HorizontalLine(color:EColor.Gray)]
        [field:SerializeField] public UnityEvent OnEnter { get; private set; }
        [field:SerializeField] public UnityEvent OnExit { get; private set; }

        public IReadOnlyDictionary<ProgramState, ProgramSystemBase> ProgramReadonlyDict => _programDict;
        private readonly Dictionary<ProgramState, ProgramSystemBase> _programDict = new();
        
        public IReadOnlyList<ProgramFunc> FuncList => _funcList;
        private readonly List<ProgramFunc> _funcList =  new();
        
        private IProgramInit[] _programInits;

        public ProgramDragger ProgramDragger { get; private set; }
        public ProgramControllerBarDataBinder ProgramControllerBarDataBinder { get; private set; }
        public ProgramDataBinder ProgramDataBinder { get; private set; }
        public ProgramEntry MyEntry { get; private set; }
        public IProgramBar ProgramBar { get; private set; }
        public Sequence ProgramTween { get; set; }
        public bool IsStateChanging => ProgramTween.IsActive();
        public bool IsClosing {get; private set;}
        public bool CanClose => _funcList.TrueForAll(func => func.CanClose);

        public Vector2 LastPosition {get; private set;}
        public Vector2 LastSize { get; private set; }
        

        protected override void InitializeModules()
        {
            base.InitializeModules();
            SystemStateMachine = new();
            
            ProgramDragger = GetModule<ProgramDragger>();
            ProgramControllerBarDataBinder = GetModule<ProgramControllerBarDataBinder>();
            ProgramDataBinder = GetModule<ProgramDataBinder>();
            _programInits = GetComponentsInChildren<IProgramInit>();
        }

        private void OnEnable()
        {
            ProgramDragger.OnBeginDragging += HandleBeginDragging;
        }

        private void OnDisable()
        {
            ProgramDragger.OnBeginDragging -= HandleBeginDragging;
        }

        public void Init(MonoRect parentRect,ProgramInfoSO programInfo,ProgramBar programBar, ProgramEntry entry)
        {
            SetLastSize(entry.GetStartSize(programInfo));
            ProgramData programData = new ProgramData(parentRect,ProgramRect, gameObject, programInfo, entry);
            
            foreach (ProgramSystems system in entry.GetSystems(programInfo))
            {
                ProgramSystemBase programSystemBase = Instantiate(system.System.Program, ProgramParent);
                programSystemBase.Initialize(this, programData);
                SystemStateMachine.AddState(system.ProgramState, programSystemBase);
                _programDict.Add(system.ProgramState,programSystemBase); 
                
            }
            foreach (ProgramFunc func in programInfo.FuncPrefabs)
                MakeFunc(func,entry,programInfo);
            CreateUVLensTargets(entry);
            ProgramControllerBarDataBinder.SetData(programInfo,entry);
            ProgramDataBinder.SetData(programInfo);
            
            IsClosing = false;
            
            ProgramBar = programBar;
            MyEntry = entry;

            SystemStateMachine.Init(programData, this);
            
            foreach (IProgramInit programInit in _programInits) 
                programInit.ProgramInit(programData);
        }

        #region Handle
        private void HandleBeginDragging()
            => ChangeState(SystemInvoker.ProgramController,ProgramState.Enabled);

        #endregion
        
        #region Helper
        
        public void ChangeState(SystemInvoker invoker, ProgramState state) => SystemStateMachine.ChangeState(invoker, state);
        public void OpenWithoutAnimation()
        {
            ProgramTween?.Kill();
            ProgramRect.SetSizeDelta(LastSize);
            ProgramRect.SetAnchoredPos(LastPosition);
            CanvasGroup.alpha = 1f;
            ProgramParent.SetAsLastSibling();
            ProgramBar.OnEnter?.Invoke();
            OnEnter?.Invoke();
        }

        public void SetLastPosition(Vector2 position) => LastPosition = position;
        public void SetLastSize(Vector2 size) => LastSize = size;
        public void OnClosing() => IsClosing = true;
        
        public void MakeFunc(ProgramFunc func, ProgramEntry entry,ProgramInfoSO info)
        {
            ProgramFunc f = Instantiate(func, FuncParent); // TODO : 풀링
            ProgramCaster.CastAndSetData(f, entry, this);
            f.Init();
            _funcList.Add(f);
        }

        private void CreateUVLensTargets(ProgramEntry entry)
        {
            if (entry.UVLensTargets == null || entry.UVLensTargets.Count == 0) return;

            ProgramFunc host = _funcList.Find(func => func.UVLensTargetParent != null);
            Transform parent = host != null ? host.UVLensTargetParent : FuncParent;
            foreach (UVLensTarget target in entry.UVLensTargets)
            {
                if (target != null)
                    Instantiate(target, parent, false);
            }
        }
        
        #endregion
    }
}
