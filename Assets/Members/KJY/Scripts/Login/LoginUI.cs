using _TevLib.Extension.DoT;
using DG.Tweening;
using Members.KJY.Scripts.Utils.Mono;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Login
{
    public class LoginUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button loginButton;
        [SerializeField] private MonoTMP_UGUI loginTmp;
        [SerializeField] private CanvasGroup desktop;
        [SerializeField] private GraphicRaycaster foreground;

        [Header("Tween Setting")]
        [SerializeField] private float waitTime;
        [SerializeField] private float loginWaitTime;
        [SerializeField] private Ease fadeEase;
        [SerializeField] private float fadeDuration;
        [SerializeField] private float loginInterval = 0.1f;
            
        private Sequence _loginSeq;
        private bool _isLogin;
        private Tween _showTween;
        private bool _locked;
        private float _previousTimeScale;
        private bool _previousAudioPause;

        public void ShowForReentry()
        {
            if (_locked) return;
            _previousTimeScale = Time.timeScale;
            _previousAudioPause = AudioListener.pause;
            _locked = true;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            desktop.interactable = desktop.blocksRaycasts = false;
            foreground.enabled = false;
            EventSystem.current.SetSelectedGameObject(null);

            gameObject.SetActive(true);
            _isLogin = false;
            loginTmp.gameObject.SetActive(false);
            loginButton.gameObject.SetActive(true);
            loginButton.interactable = true;
            canvasGroup.interactable = canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 0f;
            _showTween = canvasGroup.DOFade(1f, fadeDuration).SetEase(fadeEase).SetUpdate(true);
            loginButton.Select();
        }
        
        public void OnLogin()
        {
            if (_isLogin) return;
            _isLogin = true;
            
            _loginSeq?.Kill();
            _showTween?.Complete();
            _loginSeq = DOTween.Sequence().SetUpdate(true);
            
            loginButton.interactable = false;
            _loginSeq.AppendInterval(waitTime);
            _loginSeq.AppendCallback(() =>
            {
                loginButton.gameObject.SetActive(false);
                loginTmp.gameObject.SetActive(true);
                loginTmp.SetText("로그인 중.");
            });

            for (int i = 0; i < 3; i++)
            {
                _loginSeq.AppendInterval(loginInterval); 
                _loginSeq.AppendCallback(() => loginTmp.SetText("로그인 중."));
                _loginSeq.AppendInterval(loginInterval); 
                _loginSeq.AppendCallback(() => loginTmp.SetText("로그인 중.."));
                _loginSeq.AppendInterval(loginInterval); 
                _loginSeq.AppendCallback(() => loginTmp.SetText("로그인 중..."));
            }
            
            _loginSeq.AppendInterval(loginWaitTime);
                _loginSeq.AppendCallback(() => loginTmp.SetText("환영합니다."));
            _loginSeq.AppendInterval(loginWaitTime);
            _loginSeq.Append(canvasGroup.DOFade(0, fadeDuration).SetEase(fadeEase));
            _loginSeq.AppendCallback(() =>
            {
                canvasGroup.interactable = canvasGroup.blocksRaycasts = false;
                UnlockDesktop();
                gameObject.SetActive(false);
            });
        }

        private void UnlockDesktop()
        {
            if (!_locked) return;
            _locked = false;
            Time.timeScale = _previousTimeScale;
            AudioListener.pause = _previousAudioPause;
            if (desktop) desktop.interactable = desktop.blocksRaycasts = true;
            if (foreground) foreground.enabled = true;
        }

        private void OnDestroy()
        {
            _showTween?.Kill();
            _loginSeq?.Kill();
            UnlockDesktop();
        }
    }
}
