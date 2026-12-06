using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Members.KJY.Scripts.Core.Saving
{
    public sealed class GameSaveFile
    {
        internal const string Format = "AdventureOS";
        public const int Version = 1;
        public static string DefaultPath => Path.Combine(Application.persistentDataPath, "game-save.json");
        private readonly string path;
        private string previousJson;
        private bool usingBackup;

        internal bool Exists => File.Exists(path) || File.Exists(path + ".bak");

        public GameSaveFile(string path) => this.path = path;

#if UNITY_EDITOR
        public void Delete()
        {
            if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
            if (File.Exists(path)) File.Delete(path);
            previousJson = null;
            usingBackup = false;
        }
#endif

        public bool TryLoad(out GameSaveData data)
        {
            data = null;
            foreach (var candidate in new[] { path, path + ".bak" })
            {
                if (!File.Exists(candidate)) continue;
                try
                {
                    string json = File.ReadAllText(candidate);
                    var loaded = JsonUtility.FromJson<GameSaveData>(json);
                    if (loaded != null && loaded.version > Version)
                    {
                        Debug.LogWarning("더 새 버전의 게임에서 만든 저장 파일입니다.");
                        return false;
                    }
                    if (loaded == null || loaded.version != Version || !loaded.IsComplete)
                        throw new InvalidDataException("저장 데이터가 불완전합니다.");
                    data = loaded;
                    usingBackup = candidate != path;
                    previousJson = usingBackup ? null : JsonUtility.ToJson(data, true);
                    return true;
                }
                catch (Exception e) when (e is IOException || e is InvalidDataException || e is UnauthorizedAccessException || e is ArgumentException)
                {
                    Debug.LogWarning($"저장 파일을 읽을 수 없습니다. {candidate}\n{e.Message}");
                }
            }
            return false;
        }

        public void Write(GameSaveData data)
        {
            data.format = Format;
            string json = JsonUtility.ToJson(data, true);
            if (json == previousJson && File.Exists(path)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(json);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
                if (File.Exists(path))
                    File.Replace(temp, path, usingBackup ? null : path + ".bak");
                else
                    File.Move(temp, path);
                previousJson = json;
                usingBackup = false;
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }
    }
}
