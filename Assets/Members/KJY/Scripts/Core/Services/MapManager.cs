using System.Collections.Generic;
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
        public IReadOnlyDictionary<MapEntry, WorldMap> MapDict => _mapDict;
        public PlayerWindowBoundsJJW ActivePlayer { get; private set; }

        public bool TryGet(MapEntry mapEntry, out WorldMap worldMap)
        {
            return MapDict.TryGetValue(mapEntry, out worldMap);
        }

        public void Add(MapEntry mapEntry, WorldMap worldMap)
        {
            _mapDict.Add(mapEntry,worldMap);
        }

        public void Remove(MapEntry mapEntry)
        {
            _mapDict.Remove(mapEntry);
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
