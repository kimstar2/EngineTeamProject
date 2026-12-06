using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace Members.KJY.Scripts.Core.Saving.Editor
{
    public sealed class GameSaveFileTests
    {
        [Serializable] private sealed class Quest { public string title; public int step; }
        private string directory, path;

        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "AdventureOS-save-" + Guid.NewGuid().ToString("N"));
            path = Path.Combine(directory, "game-save.json");
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [Test]
        public void FreshReaderRestoresDesktopPlayerAndIndependentFeature()
        {
            var data = new GameSaveData { version = GameSaveFile.Version, tutorialCompleted = true,
                player = new SavedPlayer { map = "room-2", localCenter = new Vector2(4.25f, -3) } };
            data.windows.Add(new SavedWindow { entry = "note", position = new Vector2(40, 70),
                size = new Vector2(350, 240), minimized = true, noteText = "수리 쪽지" });
            data.additions.Add(new FolderAddition { folder = "bag", item = "lens" });
            data.WriteSection("quests", new Quest { title = "안경", step = 2 });
            new GameSaveFile(path).Write(data);

            Assert.That(new GameSaveFile(path).TryLoad(out var loaded), Is.True);
            Assert.That(loaded.windows[0].minimized, Is.True);
            Assert.That(loaded.windows[0].size, Is.EqualTo(data.windows[0].size));
            Assert.That(loaded.windows[0].position, Is.EqualTo(data.windows[0].position));
            Assert.That(loaded.windows[0].noteText, Is.EqualTo("수리 쪽지"));
            Assert.That(loaded.player.localCenter, Is.EqualTo(data.player.localCenter));
            Assert.That(loaded.additions[0].item, Is.EqualTo("lens"));
            Assert.That(loaded.ReadSection<Quest>("quests").title, Is.EqualTo("안경"));
            Assert.That(loaded.ReadSection<Quest>("new-feature"), Is.Null);
        }

        [Test]
        public void CorruptMainRecoversBackupAndKeepsItDuringRepair()
        {
            var file = new GameSaveFile(path);
            var data = new GameSaveData { version = GameSaveFile.Version };
            file.Write(data);
            data.tutorialCompleted = true;
            file.Write(data);
            string backup = File.ReadAllText(path + ".bak");
            File.WriteAllText(path, "{ broken");
            var reader = new GameSaveFile(path);
            Assert.That(reader.TryLoad(out var recovered), Is.True);
            Assert.That(recovered.tutorialCompleted, Is.False);
            reader.Write(recovered);
            Assert.That(File.ReadAllText(path + ".bak"), Is.EqualTo(backup));
            Assert.That(new GameSaveFile(path).TryLoad(out _), Is.True);
        }

        [Test]
        public void IncompleteDocumentFallsBackToPreviousSave()
        {
            var file = new GameSaveFile(path);
            file.Write(new GameSaveData { version = GameSaveFile.Version });
            File.Copy(path, path + ".bak");
            File.WriteAllText(path, "{\"version\":1}");
            var reader = new GameSaveFile(path);
            Assert.That(reader.TryLoad(out var recovered), Is.True);
            reader.Write(recovered);
            Assert.That(File.ReadAllText(path), Does.Contain("AdventureOS"));
        }

        [Test]
        public void ResetRemovesMainAndBackupAndAllowsFreshSave()
        {
            var file = new GameSaveFile(path);
            var data = new GameSaveData { version = GameSaveFile.Version };
            file.Write(data);
            data.tutorialCompleted = true;
            file.Write(data);
            Assert.That(File.Exists(path + ".bak"), Is.True);

            file.Delete();
            Assert.That(File.Exists(path), Is.False);
            Assert.That(new GameSaveFile(path).TryLoad(out _), Is.False);
            file.Write(data);
            Assert.That(new GameSaveFile(path).TryLoad(out var loaded), Is.True);
            Assert.That(loaded.tutorialCompleted, Is.True);
        }

        [Test]
        public void FutureVersionIsNotDowngradedToOlderBackup()
        {
            var file = new GameSaveFile(path);
            file.Write(new GameSaveData { version = GameSaveFile.Version });
            File.Copy(path, path + ".bak");
            File.WriteAllText(path, "{\"version\":999}");
            Assert.That(file.TryLoad(out _), Is.False);
            Assert.That(File.ReadAllText(path), Does.Contain("999"));
        }
    }
}
