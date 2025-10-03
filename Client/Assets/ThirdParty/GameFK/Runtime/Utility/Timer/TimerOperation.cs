
using System.Threading;

namespace MyUtility.Timer
{
    public class TimerOperation
    {
        public bool IsDone { get; private set; }

        public float Interval { get; private set; }

        public int Count { get; private set; }

        public bool IsPause { get; private set; }

        public CancellationTokenSource CancelSrc { get; private set; }

        public void Pause()
        {
            IsPause = true;
        }

        public void Stop()
        {
            CancelSrc?.Cancel();
        }
    }
}