using _TevLib.ModuleSystem;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace Members.KJY.Scripts.Utils
{
    public class ToggleButton : ModuleOwner
    {
        [field:Header("Event Setting")]
        [field:HorizontalLine(color:EColor.Gray)]
        [field:SerializeField] public UnityEvent OnEnter {get; private set;}
        [field:SerializeField] public UnityEvent OnExit {get; private set;}
        public bool IsToggled {get; private set;}

        public void WindowToggle()
        {
            IsToggled = !IsToggled;

            if (IsToggled)
                OnEnter?.Invoke();
            else
                OnExit?.Invoke();
        }

        public void SetToggled(bool isToggled)
        {
            IsToggled = isToggled;
        }
    }
}