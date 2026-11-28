using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using _TevLib.HashDataSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Febucci.UI;
using Members.KJY.Scripts.Player;
using Members.KJY.Scripts.Program.System;
using Members.KJY.Scripts.Utils;
using Members.KJY.Scripts.Utils.Mono;
using NaughtyAttributes;
using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Program.Func.FuncAdventureOS.Message
{
    public class FuncMessage : ProgramFunc
    {
        [SerializeField] private Animator charAnim;
        [SerializeField] private GameObject profileContainer;
        [SerializeField] private MonoTMP_UGUI characterName;
        [SerializeField] private TypewriterByCharacter messageTmp;
        
        [Header("ReSize Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private Vector2 minSize;
        [SerializeField] private float minYSize = 70f;
        [SerializeField] private Ease reSizeEase;
        [SerializeField] private float reSizeDur;
        
        [Header("Sound Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private float minSoundGap;
        
        private ProgramController _pc;
        private MessageEntry _entry;
        private Vector2 _baseSize;
        private ProgramSystemBase _closeToken;
        private bool _moveNext;
        
        private RectTransform _parentRect;
        private Tween _textTween;
        private TextAnimator_TMP _textAnimTMP; 
        private TMP_Text _tmpText;
        private IAudioService _audioService;
        
        private SoundClipSO[] _soundClips;
        private float _lastSoundTime;

        public override void Init()
        {
            base.Init();
            _textAnimTMP = (TextAnimator_TMP)messageTmp.TextAnimator;
            _parentRect = _pc.ProgramRect.Rect.parent as RectTransform;
            _tmpText = _textAnimTMP.TMProComponent;
            
            messageTmp.onCharacterVisible.AddListener(CharVisible);
            messageTmp.onTextShowed.AddListener(HandleTextShowed);
            
            _audioService = ServiceLocator.GetService<IAudioService>();
            profileContainer.SetActive(false);
            if (_entry.Message.Length > 0)
                _pc.SetLastSize(Vector2.Max(_pc.LastSize, Vector2.Max(minSize, GetBaseSize(_entry.Message[0]))));
            MessageAsync(_entry).Forget();
        }

        private void HandleTextShowed()
        {
            ResizeToVisibleText(_tmpText.textInfo.characterCount);
        }

        private void CharVisible(char _ = ' ')
        {
            if (_soundClips is { Length: > 0 } && Time.time > _lastSoundTime + minSoundGap)
            {
                _lastSoundTime = Time.time;
                _audioService.PlaySfx(_soundClips.AllRandom());
            }
            
            ResizeToVisibleText(_textAnimTMP.latestCharacterShown.index + 1);
        }

        private Vector2 GetBaseSize(MessageGroup msg)
        {
            float profileWidth = profileContainer.GetComponent<LayoutElement>().preferredWidth;
            if (msg.UseCharacter)
                return minSize + Vector2.up * characterName.TMP.GetPreferredValues(msg.Name ?? string.Empty, profileWidth, Mathf.Infinity).y;

            float spacing = profileContainer.transform.parent.GetComponent<HorizontalLayoutGroup>().spacing;
            return minSize - Vector2.right * (profileWidth + spacing);
        }

        private void ResizeToVisibleText(int count)
        {
            var info = _tmpText.textInfo;
            count = Mathf.Min(count, info.characterCount);
            if (count <= 0) return;

            Vector2 size = GetVisibleTextSize(info, count);
            Vector2 target = new(Mathf.Max(minSize.x, _baseSize.x + size.x), Mathf.Max(_baseSize.y, minYSize + size.y));
            _textTween?.Kill();
            _textTween = DOTween.To(() => _pc.ProgramRect.Rect.sizeDelta,
                x => _pc.ProgramRect.Rect.sizeDelta = x,
                target, reSizeDur).SetEase(reSizeEase)
                .OnUpdate(() => UIUtils.AdjustmentUI(_parentRect, _pc.ProgramRect.Rect));
        }

        private static Vector2 GetVisibleTextSize(TMP_TextInfo info, int count)
        {
            var last = info.characterInfo[count - 1];
            float width = 0f;
            for (int i = 0; i <= last.lineNumber; i++)
            {
                var line = info.lineInfo[i];
                float end = i == last.lineNumber ? last.xAdvance : line.maxAdvance;
                width = Mathf.Max(width, end - info.characterInfo[line.firstCharacterIndex].origin);
            }
            float height = info.lineInfo[0].ascender - info.lineInfo[last.lineNumber].descender;
            return new Vector2(width, height);
        }

        private void OnDestroy()
        {
            messageTmp.onCharacterVisible.RemoveListener(CharVisible);
            messageTmp.onTextShowed.RemoveListener(HandleTextShowed);
            _textTween?.Kill();
        }

        public void SetData(MessageEntry entry, ProgramController pc, ProgramSystemBase closeToken)
        {
            _pc = pc;
            _entry = entry;
            _closeToken = closeToken;
            
            charAnim.runtimeAnimatorController = entry.AnimCon;
            _soundClips = entry.SoundClips;
        }

        private async UniTask MessageAsync(MessageEntry msgEntry)
        {
            // ProgramManager starts the opening tween after initializing the message.
            await UniTask.NextFrame(cancellationToken: destroyCancellationToken);
            var opening = _pc.ProgramTween;
            if (opening.IsActive())
                await UniTask.WaitUntil(() => !opening.IsActive() || opening.IsComplete(), cancellationToken: destroyCancellationToken);
            if (_pc.IsClosing) return;
            foreach (MessageGroup msg in msgEntry.Message)
            {
                _moveNext = false;
                _textTween?.Kill();
                _baseSize = GetBaseSize(msg);
                _pc.ProgramRect.Rect.sizeDelta = Vector2.Max(_pc.ProgramRect.Rect.sizeDelta, new Vector2(minSize.x, _baseSize.y));
                profileContainer.SetActive(msg.UseCharacter);
                if (msg.UseCharacter)
                {
                    characterName.SetText(msg.Name);
                    if (msg.AnimHash != null && msg.AnimHash.HashValue != AnimHashSO.NullHash)
                        charAnim.Play(msg.AnimHash.HashValue);
                }
                
                LayoutRebuilder.ForceRebuildLayoutImmediate(_pc.ProgramRect.Rect);
                messageTmp.ShowText("* " + msg.Message);

                if (msg.UseEvent && msgEntry.EventDict.TryGetValue(msg.Event, out List<Action<ProgramController>> actions))
                    foreach (Action<ProgramController> ac in actions)
                        ac.Invoke(_pc); 
                
                if (msg.UseAdvanceEvent)
                {
                    await UniTask.WaitUntil(() => msg.AdvanceEvent.CanMoveNext, cancellationToken: destroyCancellationToken);
                    msg.AdvanceEvent.Reset();
                }
                else
                    await UniTask.WaitUntil(() => _moveNext, cancellationToken: destroyCancellationToken);

                if (msg.UseEndEvent && msgEntry.EventDict.TryGetValue(msg.EndEvent, out List<Action<ProgramController>> endActions))
                    foreach (Action<ProgramController> ac in endActions)
                        ac.Invoke(_pc);
                
                messageTmp.TextAnimator.SetText(string.Empty);
            }
            _textTween?.Kill();
            _closeToken?.ExecuteSystem();
        }

        public void MoveNext()
        {
            if (messageTmp.isShowingText)
            {
                messageTmp.SkipTypewriter();
                return;
            }

            _moveNext = true;
        }
    }
}
