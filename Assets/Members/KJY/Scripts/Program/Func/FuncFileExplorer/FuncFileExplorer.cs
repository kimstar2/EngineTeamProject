using System.Collections.Generic;
using System;
using System.Globalization;
using System.Linq;
using _TevLib.CoreLib.EventSystem;
using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Entry;
using NaughtyAttributes;
using UnityEngine;
using Members.KJY.Scripts.Core.Saving;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Application = Members.KJY.Scripts.Program.ApplicationSystem.Application;

namespace Members.KJY.Scripts.Program.Func.FuncFileExplorer
{
    public class FuncFileExplorer : ProgramFunc, IWindowSaveFeature
    {
        [field: SerializeField] public FileEntry FileData { get; private set; }
        [SerializeField] private FileCell fileCellPrefab;
        [SerializeField] private Application applicationPrefab;
        [SerializeField] private FileGroup fileGroup;
        
        [Header("Tool Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private Button hiddenButton;
        [SerializeField] private Button viewButton;
        [SerializeField] private RectTransform viewMenu;
        [SerializeField] private Button sortByNameButton;
        [SerializeField] private Button sortByTypeButton;
        [SerializeField] private GameObject hiddenCheckmark;

        [Header("Property Setting")] 
        [HorizontalLine(color: EColor.Gray)] 
        [SerializeField] private EventChannelSO eventChannel;
        [SerializeField] private Button propertyButton;

        private readonly List<FileEntry> _path = new();
        private readonly Dictionary<AbstractOpener, ProgramEntry> _entries = new();
        private readonly List<AbstractOpener> _hiddenCells = new();
        private IApplicationManager _appManager;
        private AbstractOpener _selected;
        private bool _showHidden;
        private bool _hiddenCellsCreated;
        private enum SortOrder { Original, Name, Type }
        private SortOrder _sortOrder;
        private bool _sortPending;
        private static readonly StringComparer NameComparer =
            StringComparer.Create(CultureInfo.GetCultureInfo("ko-KR"), true);
        private FileEntry CurrentFolder => _path.Count == 0 ? null : _path[^1];

        public void SetFileData(FileEntry fileData) => FileData = fileData;

        public override void Init()
        {
            _appManager = ServiceLocator.GetService<IApplicationManager>();
            FileEntryState.Current.Changed += HandleEntryChange;
            viewButton.onClick.AddListener(ToggleMenu);
            sortByNameButton.onClick.AddListener(() => SetSortOrder(SortOrder.Name));
            sortByTypeButton.onClick.AddListener(() => SetSortOrder(SortOrder.Type));
            hiddenButton.onClick.AddListener(ToggleHidden);
            HandleInFile(FileData);
        }

        public void HandleClickProperty()
        {
            if (_selected == null) return;
            if (!_entries.TryGetValue(_selected, out ProgramEntry entryData)) return;

            eventChannel.Raise(entryData is FileEntry folder
                ? new OnSelectedFileProperty(entryData, FileEntryState.Current.GetAllEntries(folder).ToArray(), _path)
                : new OnSelectedFileProperty(entryData, _path));
        }


        private void OnEnable()
        {
            fileGroup.PathBar.OnRemake += Remake;
            if (CurrentFolder != null) ShowFolder(onlyMissing: true);
        }

        private void OnDisable()
        {
            fileGroup.PathBar.OnRemake -= Remake;
            viewMenu.gameObject.SetActive(false);
        }

        private void HandleInFile(FileEntry folder)
        {
            ClearSelectionAndBindings();
            _path.Add(folder);
            fileGroup.MakeNew(folder.ProgramName);
            ShowFolder();
        }

        internal AbstractOpener OpenerFor(ProgramEntry entry) => _entries.FirstOrDefault(pair => pair.Value == entry).Key;

        public void CaptureWindow(SavedWindow window, SaveAssetCatalog assets) =>
            window.folderPath = _path.Select(folder => assets.Id(folder)).ToList();

        public void RestoreWindow(SavedWindow window, SaveAssetCatalog assets)
        {
            var path = window.folderPath;
            if (path == null) return;
            for (int i = 1; i < path.Count; i++)
            {
                var child = assets.Find<FileEntry>(path[i]);
                if (!child || child.IsLocked || !FileEntryState.Current.GetAllEntries(CurrentFolder).Contains(child)) break;
                HandleInFile(child);
            }
        }

        private void Remake(int depth)
        {
            ClearSelectionAndBindings();
            _path.RemoveRange(depth, _path.Count - depth);
            fileGroup.ClearCurrent();
            ShowFolder();
        }

        private void ShowFolder(bool onlyMissing = false)
        {
            foreach (var entry in FileEntryState.Current.GetEntries(CurrentFolder))
                if (entry != null && !CurrentFolder.HideProgramEntryList.Contains(entry) &&
                    (!onlyMissing || !_entries.ContainsValue(entry)))
                    AddCell(entry);

            ApplyHiddenVisibility();
        }

        public void MakeApp(ProgramEntry programData)
        {
            eventChannel.Raise(new OnFileEntryChange(CurrentFolder, FileEntryAction.AddEntry, programData));
        }

        private void HandleEntryChange(OnFileEntryChange change)
        {
            if (isActiveAndEnabled && change.Action == FileEntryAction.AddEntry &&
                change.Target == CurrentFolder && !_entries.ContainsValue(change.Item))
                AddCell(change.Item);
        }

        private AbstractOpener AddCell(ProgramEntry entry, bool allowAwakeOpen = true)
        {
            AbstractOpener opener;
            if (entry is FileEntry folder)
            {
                FileCell file = Instantiate(fileCellPrefab, fileGroup.transform);
                file.Init(folder);
                fileGroup.AddCell(file);
                file.Opener.OnInFile += HandleInFile;
                opener = file.Opener;
            }
            else
            {
                if (entry == null || !_appManager.ProgramDict.TryGetValue(entry.BaseProgram, out var info)) return null;
                Application app = Instantiate(applicationPrefab, fileGroup.transform);
                app.Init(info, entry, allowAwakeOpen);
                fileGroup.AddCell(app);
                opener = app.Opener;
            }

            _entries.Add(opener, entry);
            _sortPending = _sortOrder != SortOrder.Original;
            opener.OnClicked += Select;
            return opener;
        }

        private void Select(AbstractOpener opener)
        {
            if (_selected != null && _selected != opener)
                _selected.ExitClick();
            _selected = opener;
        }

        private string DisplayName(ProgramEntry entry)
        {
            if (entry is FileEntry) return entry.ProgramName;
            return _appManager.ProgramDict.TryGetValue(entry.BaseProgram, out var info)
                ? entry.GetProgramName(info) : entry.ProgramName;
        }

        private void SetSortOrder(SortOrder order)
        {
            _sortOrder = order;
            _sortPending = true;
            viewMenu.gameObject.SetActive(false);
        }

        private void SortCells()
        {
            var ordered = _sortOrder == SortOrder.Type
                ? _entries.OrderBy(cell => cell.Value is FileEntry ? ProgramType.File : cell.Value.BaseProgram)
                    .ThenBy(cell => DisplayName(cell.Value), NameComparer)
                : _entries.OrderBy(cell => DisplayName(cell.Value), NameComparer);

            int index = 0;
            foreach (var cell in ordered)
                cell.Key.Owner.transform.SetSiblingIndex(index++);
            _sortPending = false;
        }

        private void ToggleMenu()
        {
            viewMenu.gameObject.SetActive(!viewMenu.gameObject.activeSelf);
            if (viewMenu.gameObject.activeSelf) PositionMenu();
        }

        private void PositionMenu()
        {
            var trigger = (RectTransform)viewButton.transform;
            var parent = (RectTransform)viewMenu.parent;
            Vector3 corner = trigger.TransformPoint(trigger.rect.xMin, trigger.rect.yMin, 0f);
            Vector3 position = parent.InverseTransformPoint(corner);
            float rightLimit = Mathf.Max(parent.rect.xMin, parent.rect.xMax - viewMenu.rect.width);
            position.x = Mathf.Clamp(position.x, parent.rect.xMin, rightLimit);
            viewMenu.localPosition = position;
        }

        private void LateUpdate()
        {
            if (_sortPending) SortCells();
            if (!viewMenu.gameObject.activeSelf) return;
            PositionMenu();
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                viewMenu.gameObject.SetActive(false);
                return;
            }

            var pointer = Pointer.current;
            if (!pointer.press.wasPressedThisFrame) return;
            Canvas canvas = viewButton.targetGraphic.canvas.rootCanvas;
            Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            Vector2 point = pointer.position.ReadValue();
            if (!RectTransformUtility.RectangleContainsScreenPoint(viewMenu, point, camera)
                && !RectTransformUtility.RectangleContainsScreenPoint((RectTransform)viewButton.transform, point, camera))
                viewMenu.gameObject.SetActive(false);
        }

        private void ToggleHidden()
        {
            _showHidden = !_showHidden;
            viewMenu.gameObject.SetActive(false);
            ApplyHiddenVisibility();
        }

        private void ApplyHiddenVisibility()
        {
            if (_showHidden && !_hiddenCellsCreated)
            {
                foreach (var entry in CurrentFolder.HideProgramEntryList.Distinct())
                {
                    var opener = AddCell(entry, allowAwakeOpen: false);
                    if (opener == null) continue;
                    opener.Owner.GetModule<EntryIconView>().SetHidden(true);
                    _hiddenCells.Add(opener);
                }
                _hiddenCellsCreated = true;
            }

            if (!_showHidden && _selected != null && _hiddenCells.Contains(_selected))
            {
                _selected.ExitClick();
                _selected = null;
            }
            foreach (var opener in _hiddenCells)
                opener.Owner.gameObject.SetActive(_showHidden);
            hiddenCheckmark.SetActive(_showHidden);
        }

        private void ClearSelectionAndBindings()
        {
            foreach (var opener in _entries.Keys)
            {
                opener.OnClicked -= Select;
                if (opener is FileOpener file) file.OnInFile -= HandleInFile;
            }
            _entries.Clear();
            _hiddenCells.Clear();
            _hiddenCellsCreated = false;
            _selected = null;
        }

        private void OnDestroy()
        {
            FileEntryState.Current.Changed -= HandleEntryChange;
            sortByNameButton.onClick.RemoveAllListeners();
            sortByTypeButton.onClick.RemoveAllListeners();  
            ClearSelectionAndBindings();
        }
    }
}
