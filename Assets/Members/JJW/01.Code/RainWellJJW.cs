using System.Collections;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.World;
using UnityEngine;

namespace Members.JJW._01.Code
{
    public class RainWellJJW : MonoBehaviour
    {
        [SerializeField] private MapEntry rainMap;
        [SerializeField] private SpriteRenderer well;
        [SerializeField] private Sprite[] waterStages;

        private RainViewportJJW _rain;
        private int _connections;
        private int _stage;
        private bool _started;

        internal void SetRainConnection(MapEntry other, bool connected)
        {
            if (other != rainMap) return;

            if (connected)
            {
                _connections++;
                if (_rain == null)
                {
                    var source = rainMap.WorldMap.MapCamera.GetComponentInChildren<RainViewportJJW>();
                    _rain = Instantiate(source, GetComponent<WorldMap>().MapCamera.transform, false);
                    var main = _rain.GetComponent<ParticleSystem>().main;
                    main.prewarm = false;
                }

                if (!_started)
                {
                    _started = true;
                    StartCoroutine(FillWell());
                }
            }
            else
            {
                _connections--;
                StopRainIfFinished();
            }
        }

        private IEnumerator FillWell()
        {
            double start = Time.timeAsDouble;
            for (int i = 0; i < waterStages.Length; i++)
            {
                while (Time.timeAsDouble - start < i + 1)
                    yield return null;

                well.sprite = waterStages[i];
                _stage = i + 1;
            }
            StopRainIfFinished();
        }

        private void StopRainIfFinished()
        {
            if (_connections > 0 || _stage < waterStages.Length || _rain == null) return;
            Destroy(_rain.gameObject);
            _rain = null;
        }
    }
}
