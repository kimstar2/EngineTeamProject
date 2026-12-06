using System;
using System.Collections.Generic;
using System.Linq;
using _TevLib.CoreLib.EventSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.SoundSystem.Runtime;
using Members.KJY.Scripts.Utils;
using NaughtyAttributes;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    public class MessageRaiser : MonoBehaviour
    {
        [SerializeField] private EventChannelSO eventChannel;
        [SerializeField] private RuntimeAnimatorController ac;
        
        [SerializeField] MessageListSO[] defaultMessage;
        [SerializeField] MessageNode[] changeMessageArr;
        [SerializeField] private List<ProgramSystems> systems;
        [SerializeField] private Vector2 pos;
        [SerializeField] private VoiceClipListSO voiceClips;
        private MessageListSO[] _currentMessage;
        internal MessageChangeEventSO CurrentChange { get; private set; }
        private IMessageRaiser _messageRaiser;

        [Serializable]
        struct MessageNode
        {
            public bool useEvent;
            [AllowNesting]
            [ShowIf(nameof(useEvent))]
            public MessageChangeEventSO msgEvent;
            public MessageListSO[] messageList;

            public MessageListSO GetRandom()
            {
                return messageList.AllRandom();
            }
        }

        private void Awake()
        {
            _currentMessage ??= defaultMessage;
        }

        private void Start()
        {
            eventChannel.AddListener<OnMessageChanged>(HandleMessageChanged);
            _messageRaiser = ServiceLocator.GetService<IMessageRaiser>();
        }

        private void HandleMessageChanged(OnMessageChanged evt)
        {
            CheckEvent(evt.ChangedEvent);
        }

        public void CheckEvent(MessageChangeEventSO evt)
        {
            foreach (MessageNode node in changeMessageArr)
            {
                if (node.useEvent && evt == node.msgEvent)
                {
                    CurrentChange = evt;
                    _currentMessage = node.messageList;
                }
            }
        }

        private void OnDestroy()
        {
            eventChannel.RemoveListener<OnMessageChanged>(HandleMessageChanged);
        }

        public void Raise()
        {
            _messageRaiser.Raise(ac, _currentMessage.AllRandom(), pos, voiceClips.voiceClips, systems);
        }
    }
}