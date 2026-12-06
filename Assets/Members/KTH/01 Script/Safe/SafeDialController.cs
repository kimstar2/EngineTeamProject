using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class SafeDialController : MonoBehaviour
{
    [Serializable]
    private class Dial
    {
        public TMP_Text numberText;
        public Button upButton;
        public Button downButton;
        [Range(0, 9)] public int value = 1;
    }

    [SerializeField] private Dial[] dials = new Dial[3];

    [Header("Password")]
    [SerializeField] private Button confirmButton;
    [SerializeField] private string correctCode = "930";

    [Header("Events")]
    [SerializeField] private UnityEvent onCorrect;
    [SerializeField] private UnityEvent onWrong;

    public event Action OnCorrect;
    private UnityEngine.Events.UnityAction[] _upActions;
    private UnityEngine.Events.UnityAction[] _downActions;
    private string _codeOverride;

    public void SetCodeOverride(string code) => _codeOverride = string.IsNullOrEmpty(code) ? null : code;

    private void Awake()
    {
        _upActions = new UnityEngine.Events.UnityAction[dials.Length];
        _downActions = new UnityEngine.Events.UnityAction[dials.Length];

        for (int i = 0; i < dials.Length; i++)
        {
            int index = i;

            _upActions[index] = () => ChangeValue(index, 1);
            _downActions[index] = () => ChangeValue(index, -1);

            dials[index].upButton.onClick.AddListener(_upActions[index]);
            dials[index].downButton.onClick.AddListener(_downActions[index]);

            UpdateDisplay(index);
        }

        confirmButton.onClick.AddListener(CheckPassword);
    }

    private void ChangeValue(int index, int amount)
    {
        Dial dial = dials[index];
        dial.value = (dial.value + amount + 10) % 10;
        UpdateDisplay(index);
    }

    private void UpdateDisplay(int index)
    {
        dials[index].numberText.text = dials[index].value.ToString();
    }

    internal int[] Capture() => Array.ConvertAll(dials, dial => dial.value);

    internal void Restore(int[] values)
    {
        if (values == null) return;
        for (int i = 0; i < Mathf.Min(values.Length, dials.Length); i++)
        {
            dials[i].value = Mathf.Clamp(values[i], 0, 9);
            UpdateDisplay(i);
        }
    }

    private void CheckPassword()
    {
        string currentCode = "";

        foreach (Dial dial in dials)
            currentCode += dial.value.ToString();

        if (currentCode == (_codeOverride ?? correctCode))
        {
            onCorrect?.Invoke();
            OnCorrect?.Invoke();
        }
        else
        {
            onWrong?.Invoke();
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < dials.Length; i++)
        {
            if (dials[i].upButton != null)
                dials[i].upButton.onClick.RemoveListener(_upActions[i]);

            if (dials[i].downButton != null)
                dials[i].downButton.onClick.RemoveListener(_downActions[i]);
        }

        if (confirmButton != null)
            confirmButton.onClick.RemoveListener(CheckPassword);
    }
}
