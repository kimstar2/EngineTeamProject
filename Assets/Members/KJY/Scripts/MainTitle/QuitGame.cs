using UnityEngine;

namespace Members.KJY.Scripts.MainTitle
{
    public class QuitGame : MonoBehaviour
    {
        public void OnQuitGame()
        {
            RenderManager.Inst.OnQuitGame();
        }

        public void No()
        {
            gameObject.SetActive(false);
        }
    }
}