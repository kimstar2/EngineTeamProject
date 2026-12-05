using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Members.KJY.Scripts.Program.TaskBar
{
    public sealed class TaskbarClock : MonoBehaviour
    {
        [SerializeField] private TMP_Text clock;
        private DateTime _displayedMinute;
        private float _nextCheck;

        private void OnEnable() => Refresh();
        private void OnApplicationFocus(bool focused)
        {
            if (focused) Refresh();
        }

        private void Update()
        {
            if (Time.unscaledTime >= _nextCheck) Refresh();
        }

        private void Refresh()
        {
            _nextCheck = Time.unscaledTime + 0.5f;
            var now = DateTime.Now;
            var minute = now.Date.AddHours(now.Hour).AddMinutes(now.Minute);
            if (minute == _displayedMinute) return;
            _displayedMinute = minute;
            clock.text = now.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        }
    }
}
