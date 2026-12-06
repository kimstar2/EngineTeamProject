using _TevLib.ModuleSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using Members.KJY.Scripts.Utils;
using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Members.KJY.Scripts.Player
{
    public class PlayerController : ModuleOwner
    {
        [SerializeField] private PlayerInputSO playerInputData;
        [SerializeField] private UnityEvent onEsc;
        
        public PlayerSound PlayerSound { get; private set; }
        
        protected override void InitializeModules()
        {
            base.InitializeModules();
            PlayerSound = GetModule<PlayerSound>();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            bool on = false;
            if (keyboard.escapeKey.wasPressedThisFrame)
                onEsc?.Invoke();
            
            if (keyboard.backspaceKey.wasPressedThisFrame)
            {
                PlayerSound.KeyBackSpaceBar();
                on = true;
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                PlayerSound.KeySpaceBar();
                on = true;
            }

            if (keyboard.enterKey.wasPressedThisFrame)
            {
                PlayerSound.KeyEnter();
                on = true;
            }

            if (on)
                return;

            foreach (var key in keyboard.allKeys)
            {
                if (key.wasPressedThisFrame)
                    PlayerSound.AnyKey();
            }
        }

        private void OnEnable()
        {
            playerInputData.SetEnable();
            
            playerInputData.OnAttackKeyPressed += PlayerSound.MouseClick;
        }

        private void OnDisable()
        {
            playerInputData.OnAttackKeyPressed -= PlayerSound.MouseClick;
            
            playerInputData.SetDisable();
        }
    }
}
