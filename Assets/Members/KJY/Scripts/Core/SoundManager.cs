using System.Collections.Generic;
using _TevLib.CoreLib;
using _TevLib.SoundSystem.Runtime;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Core
{
    public class SoundManager : MonoSingleton<SoundManager>
    {
        [Header("Master")]
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private AudioMixerGroup masterGroup;
        [SerializeField] private Slider masterSlider;
        [SerializeField] private string masterParam;
        
        [Header("BGM")]
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private AudioMixerGroup bgmGroup;
        [SerializeField] private Slider bgmSlider;
        [SerializeField] private string bgmParam;
        
        [Header("SFX")]
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private string sfxParam;

        private void Start()
        {
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
            
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
            
            bgmSlider.onValueChanged.AddListener(SetBgmVolume);
            
            float masterValue = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
            float sfxValue = PlayerPrefs.GetFloat("SfxVolume", 1.0f);
            float bgmValue = PlayerPrefs.GetFloat("BgmVolume", 1.0f);
    
            masterSlider.value = masterValue;
            sfxSlider.value = sfxValue;
            bgmSlider.value = bgmValue;
        }

        public void SetMasterVolume(float sliderValue)
        {
            // 슬라이더가 0일 때는 믹서의 최소 데시벨인 -80으로 고정 (음소거)
            if (sliderValue <= 0)
            {
                masterGroup.audioMixer.SetFloat(masterParam, -80f);
            }
            else
            {
                float volume = Mathf.Log10(sliderValue) * 20;
                masterGroup.audioMixer.SetFloat(masterParam, volume);
            }
            PlayerPrefs.SetFloat("MasterVolume", sliderValue);
        }
        
        public void SetSfxVolume(float sliderValue)
        {
            if (sliderValue <= 0)
            {
                sfxGroup.audioMixer.SetFloat(sfxParam, -80f);
            }
            else
            {
                float volume = Mathf.Log10(sliderValue) * 20;
                sfxGroup.audioMixer.SetFloat(sfxParam, volume);
            }
            PlayerPrefs.SetFloat("SfxVolume", sliderValue);
        }

        public void SetBgmVolume(float sliderValue)
        {
            if (sliderValue <= 0)
            {
                bgmGroup.audioMixer.SetFloat(bgmParam, -80f);
            }
            else
            {
                float volume = Mathf.Log10(sliderValue) * 20;
                bgmGroup.audioMixer.SetFloat(bgmParam, volume);
            }
            PlayerPrefs.SetFloat("BgmVolume", sliderValue);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            masterSlider.onValueChanged.RemoveListener(SetMasterVolume);
            
            sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
            
            bgmSlider.onValueChanged.RemoveListener(SetBgmVolume);
            
            PlayerPrefs.SetFloat("MASTER", masterSlider.value);
            PlayerPrefs.SetFloat("SFX", sfxSlider.value);
            PlayerPrefs.SetFloat("BGM", bgmSlider.value);
        }
    }
}