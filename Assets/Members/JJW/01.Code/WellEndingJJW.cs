using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;

namespace Members.JJW._01.Code
{
    [RequireComponent(typeof(CanvasGroup), typeof(InvestigationPower), typeof(AudioSource))]
    public class WellEndingJJW : MonoBehaviour
    {
        private const string BgmFadeParameter = "FadeDB";

        [SerializeField] private CanvasGroup illustration;
        [SerializeField] private CanvasGroup caption;

        [SerializeField, Min(0.1f)] private float blackoutSeconds = 2f;
        [SerializeField, Min(0.1f)] private float imageFadeSeconds = 3f;
        [SerializeField, Min(0f)] private float imageHoldSeconds = 15f;
        [SerializeField, Min(0.1f)] private float titleFadeSeconds = 2f;
        [SerializeField, Min(0f)] private float titleHoldSeconds = 2f;

        private float _previousTimeScale;
        private EventSystem _eventSystem;
        private bool _previousNavigation;
        private AudioMixer _mixer;
        private float _previousBgmFade;

        private void Awake()
        {
            _previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            _eventSystem = EventSystem.current;
            if (_eventSystem != null)
            {
                _previousNavigation = _eventSystem.sendNavigationEvents;
                _eventSystem.SetSelectedGameObject(null);
                _eventSystem.sendNavigationEvents = false;
            }

            var screen = GetComponent<CanvasGroup>();
            screen.alpha = 0f;
            illustration.alpha = 0f;
            caption.alpha = 0f;

            var music = GetComponent<AudioSource>();
            float musicVolume = music.volume;
            music.volume = 0f;
            _mixer = music.outputAudioMixerGroup.audioMixer;
            _mixer.GetFloat(BgmFadeParameter, out _previousBgmFade);

            var ending = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
            ending.Append(screen.DOFade(1f, blackoutSeconds).SetEase(Ease.InOutSine));
            ending.Join(_mixer.DOSetFloat(BgmFadeParameter, -80f, blackoutSeconds));
            ending.AppendCallback(() =>
            {
                ServiceLocator.GetService<IAudioService>()?.StopBgm();
                _mixer.SetFloat(BgmFadeParameter, 0f);
                music.Play();
            });
            ending.Append(illustration.DOFade(1f, imageFadeSeconds).SetEase(Ease.InOutSine));
            ending.Join(music.DOFade(musicVolume, imageFadeSeconds).SetEase(Ease.InOutSine));
            ending.AppendInterval(imageHoldSeconds);
            ending.Append(illustration.DOFade(0f, titleFadeSeconds).SetEase(Ease.InOutSine));
            ending.Join(caption.DOFade(1f, titleFadeSeconds).SetEase(Ease.InOutSine));
            ending.AppendInterval(titleHoldSeconds);
            ending.Append(caption.DOFade(0f, titleFadeSeconds).SetEase(Ease.InOutSine));
            ending.Join(music.DOFade(0f, titleFadeSeconds).SetEase(Ease.InOutSine));
            ending.AppendCallback(music.Stop);
            ending.OnComplete(GetComponent<InvestigationPower>().ReturnToTitle);
        }

        private void OnDestroy()
        {
            if (_mixer != null) _mixer.SetFloat(BgmFadeParameter, _previousBgmFade);
            Time.timeScale = _previousTimeScale;
            if (_eventSystem != null) _eventSystem.sendNavigationEvents = _previousNavigation;
        }
    }
}
