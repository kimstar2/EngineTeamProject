using Cysharp.Threading.Tasks;
using DG.Tweening;
using Members.KJY.Scripts.Core.Saving;
using Members.KJY.Scripts.Utils.TweenUtils;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Members.KJY.Scripts.MainTitle
{
    public class RenderManager : MonoBehaviour
    {
        public const string TitleScene = "GameMainScene";
        [SerializeField] private Camera fadeCamera;
        [SerializeField] private RawImage fadeImage;
        
        [Scene]
        [SerializeField] private int gameScene;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TweenMotion tweenMotion;
        private Sequence _fadeSeq;
        private RenderTexture _fadeTexture;
        private bool _returning;

        public static RenderManager Inst;
        internal bool IsCoveringDesktop => _fadeTexture != null;
        
        private void Awake()
        {
            if (Inst == null)
                Inst = this;
            else if (Inst != this)
                Destroy(gameObject);
        }
        
        public void OnStartGame() => EnterGame(false);
        public void OnContinueGame() => EnterGame(true);

        private void EnterGame(bool resume)
        {
            if (_returning || _fadeTexture != null) return;

            if (resume && !GameSaveSession.SelectContinue()) return;
            if (!resume) GameSaveSession.SelectNew();
            ApplyTexture();
            canvasGroup.blocksRaycasts = true;
            
            _fadeSeq?.Kill();
            _fadeSeq = DOTween.Sequence();
            
            _fadeSeq.AppendInterval(0.5f);
            _fadeSeq.Append(canvasGroup.DOFade(1f, tweenMotion.duration).SetEase(tweenMotion.ease).OnComplete(() => SceneLoaded().Forget()));
        }

        private void ApplyTexture()
        {
            _fadeTexture = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            fadeCamera.targetTexture = _fadeTexture;
            fadeImage.texture = _fadeTexture;
            fadeCamera.enabled = true;
        }

        public void InGameScene()
        {
            _fadeSeq?.Kill();
            _fadeSeq = DOTween.Sequence();
            
            _fadeSeq.AppendInterval(0.5f);
            _fadeSeq.Append(canvasGroup.DOFade(0f, tweenMotion.duration).SetEase(tweenMotion.ease).OnComplete(HandleInGameSceneComplete));
        }

        private void HandleInGameSceneComplete()
        {
            canvasGroup.blocksRaycasts = false;
            ReleaseFadeTexture();
            fadeImage.color = Color.white;
            _returning = false;
        }

        public void OnReturnToTitle()
        {
            if (_returning) return;
            _returning = true;
            _fadeSeq?.Kill();
            ReleaseFadeTexture();
            fadeImage.color = Color.black;
            canvasGroup.blocksRaycasts = true;
            _fadeSeq = DOTween.Sequence().SetUpdate(true);
            _fadeSeq.Append(canvasGroup.DOFade(1f, tweenMotion.duration).SetEase(tweenMotion.ease));
            _fadeSeq.OnComplete(() => LoadTitle().Forget());
        }

        private async UniTask LoadTitle()
        {
            await SceneManager.LoadSceneAsync(TitleScene);
            Time.timeScale = 1f;
            InGameScene();
        }

        private void ReleaseFadeTexture()
        {
            if (_fadeTexture == null) return;

            fadeCamera.enabled = false;
            fadeCamera.targetTexture = null;
            fadeImage.texture = null;
            RenderTexture.ReleaseTemporary(_fadeTexture);
            _fadeTexture = null;
        }

        private void OnDestroy()
        {
            _fadeSeq?.Kill();
            ReleaseFadeTexture();
            if (Inst == this) Inst = null;
        }

        public async UniTask SceneLoaded()
        {
            await SceneManager.LoadSceneAsync(gameScene);
            InGameScene();
        }

        public void OnQuitGame()
        {
            if (_returning || _fadeTexture != null) return;
            canvasGroup.blocksRaycasts = true;
            ApplyTexture();
            _fadeSeq = DOTween.Sequence();
            _fadeSeq.AppendInterval(0.5f);
            _fadeSeq.Append(canvasGroup.DOFade(1f, tweenMotion.duration).SetEase(tweenMotion.ease).OnComplete(Application.Quit));
        }
    }
}
