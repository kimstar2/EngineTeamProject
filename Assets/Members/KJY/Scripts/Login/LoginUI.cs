using _TevLib.Extension.DoT;
using DG.Tweening;
using Members.KJY.Scripts.Utils.Mono;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Login
{
    public class LoginUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button loginButton;
        [SerializeField] private MonoTMP_UGUI loginTmp;

        [Header("Tween Setting")]
        [SerializeField] private float waitTime;
        [SerializeField] private float loginWaitTime;
        [SerializeField] private Ease fadeEase;
        [SerializeField] private float fadeDuration;
        [SerializeField] private float loginInterval = 0.1f;
            
        private Sequence _loginSeq;
        private bool _isLogin;
        
        public void OnLogin()
        {
            if (_isLogin) return;
            _isLogin = true;
            
            _loginSeq?.Kill();
            _loginSeq = DOTween.Sequence();
            
            loginButton.interactable = false;
            _loginSeq.AppendInterval(waitTime);
            _loginSeq.AppendCallback(() =>
            {
                loginButton.gameObject.SetActive(false);
                loginTmp.gameObject.SetActive(true);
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
            _loginSeq.AppendCallback(() => canvasGroup.blocksRaycasts = false);
        }
    }
}