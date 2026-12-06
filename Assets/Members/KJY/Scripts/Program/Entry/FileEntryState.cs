using System;
using Members.KJY.Scripts.Core.Saving;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Entry
{
    public sealed class FileEntryState
    {
        public static FileEntryState Current { get; private set; } = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void StartSession() => Current = new FileEntryState();

        private readonly HashSet<ProgramEntry> _unlocked = new();
        private readonly Dictionary<FileEntry, List<ProgramEntry>> _contents = new();

        public event Action<OnFileEntryChange> Changed;

        public bool IsLocked(ProgramEntry entry) => entry.InitiallyLocked && !_unlocked.Contains(entry);

        public IReadOnlyList<ProgramEntry> GetEntries(FileEntry folder) =>
            _contents.TryGetValue(folder, out var entries) ? entries : folder.ProgramList;

        public IEnumerable<ProgramEntry> GetAllEntries(FileEntry folder) =>
            GetEntries(folder).Concat(folder.HideProgramEntryList).Where(entry => entry != null).Distinct();

        internal void Apply(OnFileEntryChange change)
        {
            if (change.Target == null) return;

            switch (change.Action)
            {
                case FileEntryAction.Unlock:
                    if (!change.Target.InitiallyLocked || !_unlocked.Add(change.Target)) return;
                    change.Target.NotifyUnlocked();
                    break;
                case FileEntryAction.AddEntry:
                    if (change.Target is not FileEntry folder || change.Item == null) return;
                    if (GetAllEntries(folder).Contains(change.Item)) return;
                    if (change.Item is FileEntry child && ContainsFolder(child, folder, new HashSet<FileEntry>())) return;
                    _contents[folder] = new List<ProgramEntry>(GetEntries(folder)) { change.Item };
                    break;
                default:
                    return;
            }
            Changed?.Invoke(change);
        }

        public void Capture(GameSaveData data, SaveAssetCatalog assets)
        {
            data.unlocked.Clear();
            foreach (var entry in _unlocked)
                if (assets.Id(entry) is string id) data.unlocked.Add(id);

            data.additions.Clear();
            foreach (var pair in _contents)
            {
                string folder = assets.Id(pair.Key);
                if (folder == null) continue;
                foreach (var entry in pair.Value)
                    if (!pair.Key.ProgramList.Contains(entry) && assets.Id(entry) is string item)
                        data.additions.Add(new FolderAddition { folder = folder, item = item });
            }
        }

        public void Restore(GameSaveData data, SaveAssetCatalog assets)
        {
            foreach (string id in data.unlocked)
                if (assets.Find<ProgramEntry>(id) is ProgramEntry entry) _unlocked.Add(entry);
            foreach (var addition in data.additions)
            {
                var folder = assets.Find<FileEntry>(addition.folder);
                var item = assets.Find<ProgramEntry>(addition.item);
                if (folder && item) Apply(new OnFileEntryChange(folder, FileEntryAction.AddEntry, item));
            }
        }

        private bool ContainsFolder(FileEntry root, FileEntry target, HashSet<FileEntry> visited)
        {
            if (root == target) return true;
            if (!visited.Add(root)) return false;
            return GetAllEntries(root).OfType<FileEntry>().Any(child => ContainsFolder(child, target, visited));
        }
    }
}
