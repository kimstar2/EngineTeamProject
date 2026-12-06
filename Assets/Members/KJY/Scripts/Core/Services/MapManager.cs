using System.Collections.Generic;
using Members.KJY.Scripts.Core.Saving;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using Members.JJW._01.Code;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.World;
using UnityEngine;

namespace Members.KJY.Scripts.Core.Services
{
    public class MapManager : MonoBehaviour , IMapManager
    {
        [SerializeField] private SoundClipSO backgroundMusic;
        [SerializeField] private SoundClipSO rainLoop;

        private readonly Dictionary<MapEntry, WorldMap> _mapDict = new();
        private const int RainChannel = 10;
        private int _visibleRainWindows;
        internal IReadOnlyDictionary<MapEntry, WorldMap> MapDict => _mapDict;
        public PlayerWindowBoundsJJW ActivePlayer { get; private set; }

        private int _nextMapIndex;
        private MapEntry _spawnMap;

        public WorldMap GetOrCreate(MapEntry entry)
        {
            if (_mapDict.TryGetValue(entry, out var world)) return world;
            var position = new Vector3(1000f + 100f * _nextMapIndex++, 1000f, 0f);
            world = Instantiate(entry.WorldMap, position, Quaternion.identity);
            _mapDict.Add(entry, world);
            if (!_spawnMap && world.GetComponentInChildren<PlayerWindowBoundsJJW>()) _spawnMap = entry;
            return world;
        }

        internal void Capture(GameSaveData data, SaveAssetCatalog assets)
        {
            data.maps.Clear();
            data.player = null;
            foreach (var pair in _mapDict)
            {
                var id = assets.Id(pair.Key);
                if (id == null) continue;
                var map = new SavedMap { entry = id };
                pair.Value.Capture(map, assets);
                data.maps.Add(map);
                if (ActivePlayer && ActivePlayer.transform.IsChildOf(pair.Value.transform))
                    data.player = new SavedPlayer { map = id, spawnMap = assets.Id(_spawnMap),
                        localCenter = pair.Value.transform.InverseTransformPoint(ActivePlayer.Center) };
            }
        }

        internal void Restore(GameSaveData data, SaveAssetCatalog assets)
        {
            var player = data.player;
            var source = assets.Find<MapEntry>(player?.spawnMap);
            var destination = assets.Find<MapEntry>(player?.map);
            if (source && destination)
            {
                var spawned = GetOrCreate(source).GetComponentInChildren<PlayerWindowBoundsJJW>();
                if (spawned)
                {
                    var parent = GetOrCreate(destination).transform;
                    spawned.transform.SetParent(parent, true);
                    spawned.Initialize(null);
                    spawned.PlaceAt(parent.TransformPoint(player.localCenter));
                    ActivePlayer = spawned;
                }
            }
            foreach (var map in data.maps)
                if (assets.Find<MapEntry>(map.entry) is MapEntry entry)
                    GetOrCreate(entry).Restore(map, assets);
        }

        public void SetPlayer(PlayerWindowBoundsJJW player)
        {
            ActivePlayer = player;
        }

        public void BeginMapMusic()
        {
            if (backgroundMusic != null)
                ServiceLocator.GetService<IAudioService>()?.TransitionBgm(backgroundMusic);
        }

        public void EndMapMusic()
        {
            ServiceLocator.GetService<IAudioService>()?.StopBgm();
        }

        public void SetRainWindowVisible(bool visible)
        {
            if (visible)
            {
                if (++_visibleRainWindows == 1 && rainLoop != null)
                    ServiceLocator.GetService<IAudioService>()?.PlaySfx(rainLoop, RainChannel);
            }
            else if (_visibleRainWindows > 0 && --_visibleRainWindows == 0)
            {
                ServiceLocator.GetService<IAudioService>()?.StopSfx(RainChannel);
            }
        }
    }
}
