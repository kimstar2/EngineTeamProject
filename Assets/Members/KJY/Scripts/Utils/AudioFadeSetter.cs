using System;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using UnityEngine;
using AudioType = _TevLib.SoundSystem.Runtime.AudioType;

namespace Members.KJY.Scripts.Utils
{
    public class AudioFadeSetter : MonoBehaviour
    {
        [SerializeField] private float decibel;
        [SerializeField] private float duration;
        [SerializeField] private AudioType audioType;
        public void Set()
        {
            Set(decibel);
        }
        
        public void Set(float db)
        {
            ServiceLocator.GetService<IAudioService>().SetFadeDecibel(audioType, db, duration);
        }
    }
}
