using UnityEngine;

namespace Members.KJY.Scripts.Program.Func
{
    public abstract class ProgramFunc : MonoBehaviour
    {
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
