using UnityEngine;

namespace Members.KJY.Scripts.Program.Func
{
    public abstract class ProgramFunc : MonoBehaviour
    {
        [field: SerializeField, Tooltip("Optional content area for this entry's UV clues.")]
        public RectTransform UVLensTargetParent { get; private set; }

        public virtual bool CanClose => true;
        public virtual void Init() {}

        private void OnValidate()
        {
            gameObject.name = name;
        }

        [ContextMenu("Validate")]
        public void Validate() => OnValidate();
    }
}
