using Members.KJY.Scripts.Core.Saving;
using Members.KJY.Scripts.MainTitle;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class InvestigationPower : MonoBehaviour
{
    public void ReturnToTitle()
    {
        GameSaveSession.SaveBeforeLeaving();
        if (RenderManager.Inst) RenderManager.Inst.OnReturnToTitle();
        else SceneManager.LoadScene(RenderManager.TitleScene);
    }
}
