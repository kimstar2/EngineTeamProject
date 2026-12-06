using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Members.KJY.Scripts.Utils
{
    public class WaitSequencer : MonoBehaviour
    {
        [SerializeField] private WaitSequenceGroup[] group;
        private CancellationTokenSource _cts;

        internal static int RunningCount { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCount() => RunningCount = 0;

        private void OnDestroy() => KillTask();
        
        public void Play()
        {
            KillTask();
            _cts = new CancellationTokenSource();
            PlayAsync(_cts.Token).Forget();
        }
        
        private async UniTaskVoid PlayAsync(CancellationToken ct)
        {
            RunningCount++;
            try
            {
                foreach (WaitSequenceGroup wsg in group)
                {
                    if (wsg.time > 0)
                        await UniTask.Delay(TimeSpan.FromSeconds(wsg.time), cancellationToken: ct);
                    ct.ThrowIfCancellationRequested();
                    wsg.action?.Invoke();
                }
            }
            finally { RunningCount--; }
        }
        
        private void KillTask()
        {
            if (_cts == null) return;
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
    }
}
