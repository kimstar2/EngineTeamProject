using Members.KJY.Scripts.Core.Saving;
using UnityEngine;
using UnityEngine.UI;

namespace Members.KJY.Scripts.MainTitle
{
    public class StartGame : MonoBehaviour
    {
        [SerializeField] private Button continueButton;
        [SerializeField] private TitleConfirmationDialog confirmation;

        private void OnEnable()
        {
            if (!continueButton) return;
            RefreshContinue();
            continueButton.onClick.AddListener(OnContinue);
        }

        private void OnDisable()
        {
            if (continueButton) continueButton.onClick.RemoveListener(OnContinue);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (focused && isActiveAndEnabled && continueButton) RefreshContinue();
        }

        private void RefreshContinue() =>
            continueButton.interactable = new GameSaveFile(GameSaveFile.DefaultPath).TryLoad(out _);

        public void OnStartGame()
        {
            if (!new GameSaveFile(GameSaveFile.DefaultPath).Exists)
            {
                RenderManager.Inst.OnStartGame();
                return;
            }

            if (!confirmation && transform.parent)
                confirmation = transform.parent.GetComponentInChildren<TitleConfirmationDialog>(true);

            if (confirmation)
                confirmation.Open(true);
            else
                Debug.LogError("타이틀 메뉴에서 새 게임 확인창을 찾을 수 없습니다.", this);
        }

        private void OnContinue() => RenderManager.Inst.OnContinueGame();
    }
}
