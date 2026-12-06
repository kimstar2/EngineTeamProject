using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;

namespace Members.KJY.Scripts.Core.Saving.Editor
{
    public sealed class SaveCatalogBuildProcessor : IProcessSceneWithReport
    {
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (report == null) return;
            foreach (var root in scene.GetRootGameObjects())
                foreach (var bootstrap in root.GetComponentsInChildren<GameBootstrap>(true))
                    bootstrap.BakeSaveAssets();
        }
    }
}
