using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;

namespace Members.KJY.Scripts.Program.Entry
{
    public enum ProgramRenderOrder
    {
        BackProgramTask,
        FrontProgramTask
    }
    public abstract class ProgramEntry : ScriptableObject
    {
        [field: SerializeField] public ProgramType BaseProgram { get; protected set; }
        [field: SerializeField] public string ProgramName { get; protected set; }
        [field: SerializeField] public bool ExcludeFromSave { get; private set; }
        [field: SerializeField] public bool AwakeOpen { get; protected set; }
        [field: SerializeField, FormerlySerializedAs("<IsLocked>k__BackingField")]
        internal bool InitiallyLocked { get; private set; }
        public bool IsLocked => FileEntryState.Current.IsLocked(this);
        [field: SerializeField, ShowIf(nameof(InitiallyLocked))] public string Password { get; protected set; }

        [field: SerializeField] public bool UseMyPos { get; private set; }
        [field: ShowIf("UseMyPos")]
        [field: SerializeField] public Vector2 SpawnPos { get; private set; }

        [field: SerializeField] public ProgramRenderOrder RenderOrder { get; protected set; } = ProgramRenderOrder.BackProgramTask;

        [SerializeField] private bool overrideSize;
        [ShowIf(nameof(overrideSize)), SerializeField] private Vector2 startSize = new(400f, 300f);
        [ShowIf(nameof(overrideSize)), SerializeField] private Vector2 minSize = new(400f, 300f);
        [ShowIf(nameof(overrideSize)), SerializeField] private Vector2 maxSize = new(800f, 500f);

        [field:SerializeField] public bool IsSystemOverride { get; protected set; }
        [ShowIf(nameof(IsSystemOverride)), SerializeField] protected List<ProgramSystems> programSystems = new();

        [SerializeField] protected bool overrideInstanceLimit;
        [ShowIf(nameof(overrideInstanceLimit)), SerializeField] protected bool onlyOneProgram;

        [field: SerializeField] public bool UseProgramEvent { get; protected set; }
        [field:ShowIf(nameof(UseProgramEvent))]
        [field:SerializeField] public ProgramEventSO[] Event { get; protected set; }
        
        [field:Header("Data Setting")]
        [field:HorizontalLine(color:EColor.Gray)]
        [field:SerializeField] public string MakeDate {get; private set;}
        [field:SerializeField] public int FileSize {get; private set;}
        [field:SerializeField] public SizeType SizeType {get; private set;}
        
        [field:Header("Outer  Setting")]
        [field:HorizontalLine(color:EColor.Gray)]
        [field:SerializeField] public List<UVLensTarget> UVLensTargets { get; protected set; } = new();

        public bool CheckPassword(string input) => Password == input;
        public event Action Unlocked;

        public void Unlock() => FileEntryState.Current.Apply(new OnFileEntryChange(this, FileEntryAction.Unlock));

        internal void NotifyUnlocked() => Unlocked?.Invoke();

        public string GetProgramName(ProgramInfoSO info) => string.IsNullOrEmpty(ProgramName) ? info.ProgramName : ProgramName;

        public Vector2 GetStartSize(ProgramInfoSO info) => overrideSize ? startSize : info.StartSize;
        public Vector2 GetMinSize(ProgramInfoSO info) => overrideSize ? minSize : info.MinSize;
        public Vector2 GetMaxSize(ProgramInfoSO info) => overrideSize ? maxSize : info.MaxSize;
        public List<ProgramSystems> GetSystems(ProgramInfoSO info) => IsSystemOverride ? programSystems : info.ProgramSystems;
        public bool IsSystemButtonVisible(ProgramInfoSO info, ProgramState state) =>
            GetSystems(info).Exists(system => system.ProgramState == state && !system.HideButton);

        public Object GetInstanceLimitKey(ProgramInfoSO info)
        {
            if (overrideInstanceLimit)
                return onlyOneProgram ? this : null;

            return info.OnlyOneProgram ? info : null;
        }

        public void SetSpawnPos(Vector2 position)
        {
            UseMyPos = true;
            SpawnPos = position;
        }
    }

    public enum SizeType
    {
        Kb,Mb,Gb
    }
}
