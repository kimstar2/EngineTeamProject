using DG.Tweening;
using Members.KJY.Scripts.Utils.Mono;
using NaughtyAttributes;
using UnityEngine;

namespace Members.KJY.Scripts.Utils.TweenUtils
{
    public abstract class TweenBase<T> : MonoBase<Transform>, ITweenable
    {
        [field:Header("Default Tween Setting")]
        [field:HorizontalLine(color: EColor.Gray)]
        [field:SerializeField] protected float Duration { get; private set; }
        [field:SerializeField] protected Ease Ease { get; private set; }

        [Header("ID Setting")]
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private bool usingID;

        [ShowIf("usingID")]
        [SerializeField] private Transform transformID;
        private int _id;

        public Tween CurrentTween { get; protected set; }

        public Transform TargetTransform => compo;
        public RectTransform Rect { get; protected set; }

        public override void MonoInit()
        {
            base.MonoInit();

            if (usingID && transformID) _id = transformID.GetHashCode();

            if (TargetTransform is RectTransform rect)
                Rect = rect;
        }

        public abstract void ExecuteTween();
        public abstract void ExecuteOther(T target);

        public void KillTween()
        {
            if (usingID && transformID)
                DOTween.Kill(_id);
            else
                CurrentTween?.Kill();

            CurrentTween = null;
        }

        protected void SetBase()
        {
            if (usingID && transformID) CurrentTween.SetId(_id);
            CurrentTween.SetEase(Ease);
        }

    }
}
