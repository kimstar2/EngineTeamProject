using Members.KJY.Scripts.Login;
using Members.KJY.Scripts.MainTitle;
using Members.KJY.Scripts.Program.TaskBar;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class InvestigationPower : MonoBehaviour
{
    [SerializeField] private StartBar startMenu;
    [SerializeField] private Button power;
    [SerializeField] private LoginUI login;

    private Button firstChoice, secondChoice;
    private TMP_Text powerLabel;
    private bool confirmingTitle;

    private void Awake()
    {
        powerLabel = power.GetComponentInChildren<TMP_Text>();
        power.onClick.AddListener(ToggleChoices);
        startMenu.OnEnter.AddListener(EnablePower);
        startMenu.OnExit.AddListener(CloseMenu);
        power.interactable = startMenu.IsToggled;
    }

    private void EnablePower() => power.interactable = true;

    private void CloseMenu()
    {
        HideChoices();
        power.interactable = false;
    }

    private void ToggleChoices()
    {
        if (firstChoice != null && firstChoice.gameObject.activeSelf)
        {
            HideChoices();
            return;
        }

        if (firstChoice == null)
        {
            firstChoice = MakeChoice();
            secondChoice = MakeChoice();
            firstChoice.onClick.AddListener(OnFirstChoice);
            secondChoice.onClick.AddListener(OnSecondChoice);
        }
        ShowChoices(false);
    }

    private Button MakeChoice()
    {
        var choice = Instantiate(power, transform);
        choice.name = "Power option";
        choice.onClick = new Button.ButtonClickedEvent();
        return choice;
    }

    private void ShowChoices(bool confirm)
    {
        confirmingTitle = confirm;
        powerLabel.text = confirm ? "메인화면으로 돌아갈까요?" : "전원";
        firstChoice.gameObject.SetActive(true);
        secondChoice.gameObject.SetActive(true);
        firstChoice.GetComponentInChildren<TMP_Text>().text = confirm ? "메인화면으로 이동" : "로그아웃 (진행 유지)";
        secondChoice.GetComponentInChildren<TMP_Text>().text = confirm ? "취소" : "메인화면";
        if (confirm) secondChoice.Select();
    }

    private void OnFirstChoice()
    {
        if (confirmingTitle)
        {
            ReturnToTitle();
            return;
        }
        startMenu.WindowToggle();
        login.ShowForReentry();
    }

    private void OnSecondChoice()
    {
        ShowChoices(!confirmingTitle);
    }

    private void HideChoices()
    {
        confirmingTitle = false;
        powerLabel.text = "전원";
        if (firstChoice == null) return;
        firstChoice.gameObject.SetActive(false);
        secondChoice.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (!startMenu) return;
        startMenu.OnEnter.RemoveListener(EnablePower);
        startMenu.OnExit.RemoveListener(CloseMenu);
    }

    public static void ReturnToTitle()
    {
        Members.KJY.Scripts.Core.Saving.GameSaveSession.SaveBeforeLeaving();
        if (RenderManager.Inst) RenderManager.Inst.OnReturnToTitle();
        else SceneManager.LoadScene(RenderManager.TitleScene);
    }
}
