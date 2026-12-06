using TMPro;
using UnityEngine;

namespace Members.KJY.Scripts.MainTitle
{
    public class TitleConfirmationDialog : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] private CanvasGroup menu;
        private bool _startNewGame;

        public void Open(bool startNewGame)
        {
            if (gameObject.activeSelf) return;
            if (!menu && transform.parent) transform.parent.TryGetComponent(out menu);
            if (!message)
            {
                foreach (Transform child in transform)
                    if (child.TryGetComponent(out message)) break;
            }
            if (!menu || !message)
            {
                Debug.LogError("확인창의 안내 문구와 타이틀 메뉴 CanvasGroup 연결을 확인해 주세요.", this);
                return;
            }

            _startNewGame = startNewGame;
            message.text = startNewGame
                ? "기존 저장 데이터가 남아 있습니다.\n그래도 새로 시작하시겠습니까?"
                : "정말 게임을\n나가시겠습니까?";
            menu.interactable = false;
            gameObject.SetActive(true);
        }

        public void Confirm()
        {
            if (_startNewGame) RenderManager.Inst.OnStartGame();
            else RenderManager.Inst.OnQuitGame();
        }

        public void Cancel()
        {
            gameObject.SetActive(false);
            menu.interactable = true;
        }
    }
}
