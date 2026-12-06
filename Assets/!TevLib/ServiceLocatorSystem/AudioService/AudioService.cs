using System.Collections.Generic;
using _TevLib.SoundSystem;
using _TevLib.SoundSystem.Runtime;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using AudioType = _TevLib.SoundSystem.Runtime.AudioType;

namespace _TevLib.ServiceLocatorSystem.AudioService
{
    public class AudioService : MonoBehaviour , IAudioService
    {
        [SerializeField] private AudioMixerGroup sfxFade, bgmFade;
        [SerializeField] private SoundPlayer soundPlayerPrefab;

        
        private const string BgmFadeParam = "FadeDB";
        private const string SfxFadeParam = "FadeSfxDB";
            
        private Tween _sfxFadeTween, _bgmFadeTween;
        
        private Dictionary<int, SoundPlayer> _playerDict = new();

        private SoundPlayer _bgmPlayer;

        private void Awake()
        {
            ServiceLocator.RegisterService<IAudioService>(this);
            _bgmPlayer = Instantiate(soundPlayerPrefab, transform);
        }

        private void Start()
        {
            _bgmPlayer.name = "BgmPlayer";
        }

        private void OnDestroy()
        {
            _bgmFadeTween?.Kill();
            _sfxFadeTween?.Kill();
            
            ServiceLocator.RegisterService<IAudioService>(new NullAudioService());
        }

        public void PlaySfx(SoundClipSO clipData, int channel = 0)
        {
            SoundPlayer sfxPlayer = Instantiate(soundPlayerPrefab, transform);
            sfxPlayer.PlaySound(clipData);

            sfxPlayer.OnSoundFinished += HandleSoundFinish;

            if (channel > 0)
            {
                StopSfx(channel);
                _playerDict[channel] = sfxPlayer;
            }
        }

        private void SetDisableSoundPlayer(SoundPlayer player)
            => Destroy(player.gameObject);

        private void HandleSoundFinish(SoundPlayer player)
        {
            player.OnSoundFinished -= HandleSoundFinish;
            SetDisableSoundPlayer(player);
        }

        public void StopSfx(int channel = 0)
        {
            if (_playerDict.Remove(channel, out SoundPlayer player) && player != null)
                player.ForceSoundStop();
        }

        public void PlayBgm(SoundClipSO bgmSound)
        {
            _bgmPlayer.ForceSoundStop();
            _bgmPlayer.PlaySound(bgmSound);
        }

        public void StopBgm()
        {
            _bgmPlayer.ForceSoundStop();
        }

        private static Tween Fade(AudioMixer mixer, string parameter, float start, float end, float duration)
            => DOTween.To(() => start, db =>
            {
                start = db;
                mixer.SetFloat(parameter, db);
            }, end, duration).SetUpdate(true);

        public void SetFadeDecibel(AudioType type, float db, float duration)
        {
            switch (type)
            {
                case AudioType.Sfx when sfxFade != null:
                    _sfxFadeTween?.Kill();
                    if (sfxFade.audioMixer.GetFloat(SfxFadeParam, out float currentSfxDb))
                        _sfxFadeTween = Fade(sfxFade.audioMixer, SfxFadeParam, currentSfxDb, db, duration);
                    break;
                case AudioType.Bgm:
                    _bgmFadeTween?.Kill();
                    bgmFade.audioMixer.GetFloat(BgmFadeParam, out float currentBgmDb);
                    _bgmFadeTween = DOTween.To(() => currentBgmDb, value =>
                    {
                        currentBgmDb = value;
                        bgmFade.audioMixer.SetFloat(BgmFadeParam, value);
                    }, db, duration);
                    break;
            }
        }
    }
}
