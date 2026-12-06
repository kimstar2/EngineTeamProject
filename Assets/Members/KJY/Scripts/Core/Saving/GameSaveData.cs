using System;
using System.Collections.Generic;
using UnityEngine;

namespace Members.KJY.Scripts.Core.Saving
{
    [Serializable]
    public abstract class SaveSections
    {
        [SerializeField] private List<Section> sections = new();

        [Serializable] private class Section { public string key, json; }

        public void WriteSection<T>(string key, T value) where T : class
        {
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException(nameof(key));
            sections ??= new List<Section>();
            var section = sections.Find(s => s.key == key);
            if (section == null) sections.Add(section = new Section { key = key });
            section.json = JsonUtility.ToJson(value);
        }

        public T ReadSection<T>(string key) where T : class
        {
            var section = sections?.Find(s => s.key == key);
            return section == null ? null : JsonUtility.FromJson<T>(section.json);
        }

    }

    [Serializable]
    public sealed class GameSaveData : SaveSections
    {
        public string format;
        public int version;
        public bool tutorialCompleted;
        public List<string> unlocked = new();
        public List<FolderAddition> additions = new();
        public List<string> desktopFolders = new();
        public List<SavedWindow> windows = new();
        public SavedPlayer player;
        public List<SavedMap> maps = new();

        // A missing core collection means an incomplete document. New optional fields use defaults.
        internal bool IsComplete => format == GameSaveFile.Format && windows != null && unlocked != null &&
            additions != null && maps != null && !windows.Exists(w => w == null ||
                (w.kind == WindowKind.Dialogue && (w.dialogue == null || string.IsNullOrEmpty(w.dialogue.list)))) &&
            !additions.Exists(a => a == null || string.IsNullOrEmpty(a.folder) || string.IsNullOrEmpty(a.item)) &&
            !maps.Exists(m => m == null || string.IsNullOrEmpty(m.entry));
    }

    public interface IGameSaveFeature
    {
        void Capture(GameSaveData save);
        void Restore(GameSaveData save);
    }

    public interface IWindowSaveFeature
    {
        void CaptureWindow(SavedWindow window, SaveAssetCatalog assets);
        void RestoreWindow(SavedWindow window, SaveAssetCatalog assets);
    }

    [Serializable]
    public sealed class FolderAddition { public string folder, item; }

    [Serializable]
    public sealed class SavedWindow : SaveSections
    {
        public string entry, info;
        public WindowKind kind;
        public DialogueSave dialogue;
        public string context, target;
        public Program.Entry.ProgramRenderOrder layer;
        public int ownerWindow;
        public bool adventureStarted;
        public int[] dialValues;
        public Vector2 position, size, desktopSize;
        public bool minimized, focused, clonedInfo;
        public int order;
        public List<SavedRoadLink> links = new();
        public Vector2 mapAnchor, mapOffset;
        public List<string> folderPath;
        public string noteText;
        public int noteFont;
    }

    public enum WindowKind { Application, Dialogue, Password, Safe, Error, Properties }

    [Serializable]
    public sealed class DialogueSave
    {
        public string list, animator;
        public string[] voices;
        public List<SavedSystem> systems = new();
        public int line;
        public bool presented, advanceReady, player;
    }

    [Serializable]
    public sealed class SavedSystem
    {
        public string definition;
        public Program.ProgramState state;
        public bool hideButton;
    }

    [Serializable]
    public sealed class SavedRoadLink
    {
        public int road, other, otherRoad;
        public Vector2Int direction;
    }

    [Serializable]
    public sealed class SavedPlayer
    {
        public string spawnMap, map;
        public Vector2 localCenter;
    }

    [Serializable]
    public sealed class SavedMap
    {
        public string entry;
        public int waterStage;
        public bool wellFilling;
        public List<SavedMapObject> objects = new();
    }

    [Serializable]
    public sealed class SavedMapObject
    {
        public string id, dialogue;
        public bool active, triggerEnabled, consumed, safeOpened;
    }
}
