using UnityEngine;
using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Zocat
{
    public class LoopTimer
    {
        private float interval;
        private Action cycleStartAction;
        private Action cycleEndAction;
        private bool living = true;
        private bool playable;
        private CancellationTokenSource cts = new();

        public LoopTimer(float _interval, Action _cycleEndAction, Action _cycleStartAction = null, bool _playable = true)
        {
            interval = _interval;
            cycleStartAction = _cycleStartAction;
            cycleEndAction = _cycleEndAction;
            playable = _playable;
            LoopTimerManager.Instance.Add(this);
            LoopAsync(cts.Token).Forget();
        }

        private async UniTaskVoid LoopAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    while (!playable && !token.IsCancellationRequested)
                    {
                        await UniTask.Yield(PlayerLoopTiming.Update, token);
                    }

                    cycleStartAction?.Invoke();
                    await UniTask.Delay(TimeSpan.FromSeconds(interval), cancellationToken: token);
                    cycleEndAction?.Invoke();
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Loop iptal edildi.");
            }
        }

        public void SetPlayable(bool _playable)
        {
            playable = _playable;
        }

        public void SetInterval(float _interval)
        {
            interval = _interval;
        }

        public void Kill() => cts.Cancel();
    }
}