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
        [SerializeField] private WellNotePickupJJW notePickup;

        private RainViewportJJW _rain;
        private int _connections;
        private int _stage;
        private bool _started;
        internal int Stage => _stage;
        internal bool Filling => _started && _stage < waterStages.Length;

        internal void RestoreStage(int stage, bool filling)
        {
            _stage = Mathf.Clamp(stage, 0, waterStages.Length);
            if (_stage > 0) well.sprite = waterStages[_stage - 1];
            if (notePickup != null) notePickup.SetWaterFull(_stage == waterStages.Length);
            if (filling && !_started && _stage < waterStages.Length)
            {
                _started = true;
                StartCoroutine(FillWell());
            }
        }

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

                if (!_started && _stage < waterStages.Length)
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
            int first = _stage;
            for (int i = first; i < waterStages.Length; i++)
            {
                while (Time.timeAsDouble - start < i - first + 1)
                    yield return null;

                well.sprite = waterStages[i];
                _stage = i + 1;
            }
            if (notePickup != null) notePickup.SetWaterFull(true);
            StopRainIfFinished();
            Members.KJY.Scripts.Core.Saving.GameSaveSession.RequestPuzzleSave();
        }

        private void StopRainIfFinished()
        {
            if (_connections > 0 || _stage < waterStages.Length || _rain == null) return;
            Destroy(_rain.gameObject);
            _rain = null;
        }
    }
}
