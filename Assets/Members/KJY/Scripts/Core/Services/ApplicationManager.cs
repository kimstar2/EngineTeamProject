using System.Collections.Generic;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.ApplicationSystem;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func.FuncFileExplorer;
using NaughtyAttributes;
using UnityEngine;
using Application = Members.KJY.Scripts.Program.ApplicationSystem.Application;

namespace Members.KJY.Scripts.Core.Services
{
    public class ApplicationManager : MonoBehaviour , IApplicationManager
    {
        [Header("Application Setting")]
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private Transform parentTransform;
        [SerializeField] private Application applicationPrefab; // TODO : 풀링
        [SerializeField] private List<ProgramEntry> defaultEntryList = new List<ProgramEntry>();
        [SerializeField] private ProgramListSO applicationList;
        private readonly List<AbstractOpener> _applicationList  = new();
        private AbstractOpener _currentApplication;

        private readonly Dictionary<ProgramType, ProgramInfoSO> _programDict = new();
        public IReadOnlyDictionary<ProgramType, ProgramInfoSO> ProgramDict => _programDict;
        
        [Header("File Setting")]
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private ProgramInfoSO fileInfoBase;
        [SerializeField] private FuncFileExplorer fileExplorerBase;

        [Header("Test Setting")]
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private bool onTestMode;
        [ShowIf(nameof(onTestMode))]
        [SerializeField] private List<ProgramEntry> testEntryList = new List<ProgramEntry>();
        
        private void OnDestroy()
        {
            foreach (AbstractOpener app in _applicationList)
                app.OnClicked -= HandleClick;
        }

        public void Init()
        {
            foreach (var info in applicationList.ProgramList)
                _programDict.Add(info.programType,info.program);
        }

        public void MakeDefaults()
        {
            MakeEntries(defaultEntryList);
            if (UnityEngine.Application.isEditor && onTestMode)
                MakeEntries(testEntryList);
        }

        private void MakeEntries(List<ProgramEntry> entries)
        {
            foreach (var entry in entries)
            {
                if (!_programDict.TryGetValue(entry.BaseProgram, out var info)) continue;
                if (entry.BaseProgram == ProgramType.File)
                    MakeFile((FileEntry)entry);
                else
                    Make(info, entry);
            }
        }

        public void Make(ProgramInfoSO info , ProgramEntry entry)
        {
            Application application = Instantiate(applicationPrefab, parentTransform);
            application.name = entry.name;
            application.Init(info, entry);
            application.Opener.OnClicked += HandleClick;
            _applicationList.Add(application.Opener);
        }
        
        internal ApplicationOpener OpenerFor(ProgramEntry entry)
        {
            foreach (var app in _applicationList)
                if (app is ApplicationOpener opener && opener.Entry == entry) return opener;
            return null;
        }

        private readonly HashSet<FileEntry> _desktopFolders = new();
        internal IEnumerable<FileEntry> DesktopFolders => _desktopFolders;

        public void MakeFile(FileEntry fileEntry)
        {
            if (!_desktopFolders.Add(fileEntry)) return;
            Make(CreateFolderProgram(fileEntry), fileEntry);
        }

        internal ProgramInfoSO CreateFolderProgram(FileEntry fileEntry)
        {
            FuncFileExplorer explorer = Instantiate(fileExplorerBase,transform);
            explorer.SetFileData(fileEntry);

            ProgramInfoSO realInfo = fileInfoBase.Copy();
            realInfo.SetName(fileEntry.ProgramName);
            realInfo.AddFunc(explorer);
                
            return realInfo;
        }
        
        #region Handle
        
        private void HandleClick(AbstractOpener obj)
        {
            if (obj == _currentApplication) return;
            if (_currentApplication != null)
                _currentApplication.ExitClick();
            _currentApplication = obj;
        }

        #endregion

        #region Helper

        public void UnClick()
        {
            _currentApplication?.ExitClick();
            _currentApplication = null;
        }
        
        #endregion
    }
}
