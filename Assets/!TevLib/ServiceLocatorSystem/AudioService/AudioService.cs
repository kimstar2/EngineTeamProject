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
        private const float TransitionFloor = -40f;
            
        private Tween _sfxFadeTween, _bgmFadeTween;
        
        private Dictionary<int, SoundPlayer> _playerDict = new();

        private SoundPlayer _bgmPlayer;
        private SoundClipSO _currentBgm, _pendingBgm;
        private Sequence _bgmTransition;
        private float? _bgmFadeTarget;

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
            CancelBgmTransition();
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
            CancelBgmTransition();
            if (_currentBgm == bgmSound) return;
            ReplaceBgm(bgmSound);
        }

        private void ReplaceBgm(SoundClipSO bgmSound)
        {
            _bgmPlayer.ForceSoundStop();
            _bgmPlayer.PlaySound(bgmSound);
            _currentBgm = bgmSound;
        }

        public void TransitionBgm(SoundClipSO bgmSound)
        {
            if (bgmSound == null || bgmSound == _pendingBgm ||
                (_pendingBgm == null && bgmSound == _currentBgm)) return;

            if (_currentBgm == null || bgmFade == null ||
                !bgmFade.audioMixer.GetFloat(BgmFadeParam, out float currentDb))
            {
                PlayBgm(bgmSound);
                return;
            }

            _bgmFadeTarget ??= currentDb;
            _bgmFadeTween?.Kill();
            _bgmTransition?.Kill();
            _pendingBgm = null;
            AudioMixer mixer = bgmFade.audioMixer;
            Sequence transition = DOTween.Sequence().SetUpdate(true);
            _bgmTransition = transition;
            if (bgmSound != _currentBgm)
            {
                _pendingBgm = bgmSound;
                float quietDb = Mathf.Min(TransitionFloor, currentDb);
                transition.Append(Fade(mixer, BgmFadeParam, currentDb, quietDb, 0.35f));
                transition.AppendCallback(() =>
                {
                    ReplaceBgm(bgmSound);
                    _pendingBgm = null;
                });
                currentDb = quietDb;
            }

            transition.Append(Fade(mixer, BgmFadeParam, currentDb, _bgmFadeTarget.Value, 0.6f));
            transition.OnComplete(() => _bgmTransition = null);
        }

        private void CancelBgmTransition(bool restoreFade = true)
        {
            if (_bgmTransition == null) return;
            _bgmTransition.Kill();
            _bgmTransition = null;
            _pendingBgm = null;
            if (restoreFade)
                bgmFade.audioMixer.SetFloat(BgmFadeParam, _bgmFadeTarget.Value);
        }

        public void StopBgm()
        {
            CancelBgmTransition();
            _bgmPlayer.ForceSoundStop();
            _currentBgm = null;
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
                case AudioType.Bgm when bgmFade != null:
                    SoundClipSO pending = _pendingBgm;
                    CancelBgmTransition(restoreFade: false);
                    _bgmFadeTarget = db;
                    _bgmFadeTween?.Kill();
                    if (pending != null)
                    {
                        TransitionBgm(pending);
                        break;
                    }
                    if (bgmFade.audioMixer.GetFloat(BgmFadeParam, out float currentBgmDb))
                        _bgmFadeTween = Fade(bgmFade.audioMixer, BgmFadeParam, currentBgmDb, db, duration);
                    break;
            }
        }
    }
}
