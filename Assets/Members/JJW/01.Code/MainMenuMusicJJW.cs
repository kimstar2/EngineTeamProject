using System.Collections;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using Members.KJY.Scripts.MainTitle;
using UnityEngine;
using UnityEngine.SceneManagement;
using AudioType = _TevLib.SoundSystem.Runtime.AudioType;

namespace Members.JJW._01.Code
{
    public class MainMenuMusicJJW : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            StartForScene(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => StartForScene(scene);

        private static void StartForScene(Scene scene)
        {
            if (scene.name != RenderManager.TitleScene) return;

            if (ServiceLocator.GetService<IAudioService>() is AudioService audio &&
                !audio.TryGetComponent<MainMenuMusicJJW>(out _))
                audio.gameObject.AddComponent<MainMenuMusicJJW>();
        }

        private IEnumerator Start()
        {
            var audio = GetComponent<AudioService>();
            var music = Resources.Load<SoundClipSO>("MainMenuMusicJJW");
            audio.PlayBgm(music);
            audio.SetFadeDecibel(AudioType.Bgm, 0f, 0.8f);

            yield return new WaitUntil(() => RenderManager.Inst && RenderManager.Inst.IsCoveringDesktop);
            audio.SetFadeDecibel(AudioType.Bgm, -80f, 1f);
        }
    }
}
