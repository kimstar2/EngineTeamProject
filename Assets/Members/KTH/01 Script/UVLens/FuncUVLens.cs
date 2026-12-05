using UnityEngine;

namespace Members.KJY.Scripts.Program.Func
{
    public class FuncUVLens : ProgramFunc
    {
        [SerializeField] private UVLens lensPrefab;

        private ProgramController _controller;
        private UVLens _lens;

        public void SetController(ProgramController controller) => _controller = controller;

        public override void Init()
        {
            _lens = Instantiate(lensPrefab, transform, false);
        }

        private void LateUpdate()
        {
            bool visible = !_controller.IsClosing &&
                           _controller.SystemStateMachine.CurrentProgramState != ProgramState.Minimized;
            if (_lens.gameObject.activeSelf != visible)
                _lens.gameObject.SetActive(visible);
        }
    }
}
