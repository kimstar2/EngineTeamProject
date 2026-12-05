    using _TevLib.ModuleSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using Members.KJY.Scripts.Utils;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Members.KJY.Scripts.Player
{
    public class PlayerSound : MonoModule
    {
        [SerializeField] private SoundClipSO[] mouseClickSound;
        [SerializeField] private SoundClipSO[] anyKeySound;
        [SerializeField] private SoundClipSO[] keySpaceBarSound;
        [SerializeField] private SoundClipSO[] keyBackSpaceSound;
        [SerializeField] private SoundClipSO[] keyEnterSound;
        
        private void PlayInputSound(SoundClipSO[] clips)
        {
            if (AudioListener.pause) return;
            ServiceLocator.GetService<IAudioService>()?.PlaySfx(clips.AllRandom());
        }

        public void MouseClick()
        {
            PlayInputSound(mouseClickSound);
        }

        public void AnyKey()
        {
            PlayInputSound(anyKeySound);
        }   
        public void KeySpaceBar()
        {
            PlayInputSound(keySpaceBarSound);
        }

        public void KeyBackSpaceBar()
        {
            PlayInputSound(keyBackSpaceSound);
        }

        public void KeyEnter()
        {
            PlayInputSound(keyEnterSound);
        }
    }
}
