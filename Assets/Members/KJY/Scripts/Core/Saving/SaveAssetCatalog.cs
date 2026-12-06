using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
using _TevLib.SoundSystem.Runtime;
using Members.KJY.Scripts.Program.System;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message;
#endif

namespace Members.KJY.Scripts.Core.Saving
{
    [Serializable]
    public sealed class SaveAssetCatalog
    {
        [SerializeField] private string[] ids = Array.Empty<string>();
        [SerializeField] private Object[] assets = Array.Empty<Object>();
        private readonly Dictionary<string, Object> byId = new();
        private readonly Dictionary<Object, string> byAsset = new();

        public void Initialize()
        {
            byId.Clear();
            byAsset.Clear();
            for (int i = 0; i < assets.Length; i++)
            {
                if (!assets[i]) continue;
                byAsset.Add(assets[i], ids[i]);
                byId.Add(ids[i], assets[i]);
            }
        }

        public string Id(Object asset)
        {
            if (!asset) return null;
            if (byAsset.TryGetValue(asset, out var id)) return id;
#if UNITY_EDITOR
            if (AssetDatabase.IsMainAsset(asset) && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(asset, out id, out long _))
            {
                byAsset[asset] = id;
                return id;
            }
#endif
            return null;
        }

        public T Find<T>(string id) where T : Object
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (byId.TryGetValue(id, out var asset)) return asset as T;
#if UNITY_EDITOR
            var path = AssetDatabase.GUIDToAssetPath(id);
            if (!string.IsNullOrEmpty(path))
            {
                var found = AssetDatabase.LoadAssetAtPath<T>(path);
                if (found) byId[id] = found;
                return found;
            }
#endif
            return null;
        }

#if UNITY_EDITOR
        // Bake only definitions referenced by this scene, including dependencies of its map prefabs.
        // The player resolves GUIDs from these serialized references without AssetDatabase.
        public void Bake(string scenePath)
        {
            var keys = new List<string>();
            var values = new List<Object>();
            foreach (string path in AssetDatabase.GetDependencies(scenePath))
            {
                string ext = System.IO.Path.GetExtension(path);
                if (ext != ".asset" && ext != ".controller" && ext != ".overrideController") continue;
                var asset = AssetDatabase.LoadMainAssetAtPath(path);
                if (asset is not (ProgramEntry or ProgramInfoSO or MessageChangeEventSO or MessageListSO or RuntimeAnimatorController or SoundClipSO or SystemStateSO)) continue;
                keys.Add(AssetDatabase.AssetPathToGUID(path));
                values.Add(asset);
            }
            ids = keys.ToArray();
            assets = values.ToArray();
        }

#endif
    }
}
