using DG.Tweening;
using Members.KJY.Scripts.Utils.TweenUtils;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Members.KJY.Scripts.MainTitle
{
    public class StartGame : MonoBehaviour
    {
        public void OnStartGame()
        {
            RenderManager.Inst.OnStartGame();
        }
    }
}
