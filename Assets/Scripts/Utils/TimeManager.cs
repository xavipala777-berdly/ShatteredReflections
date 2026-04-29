using System.Collections.Generic;
using UnityEngine;

namespace SR_MXM
{
    public static class TimerManager
    {
        private static readonly List<Timer> timers = new();

        public static void RegisterTimer(Timer athTimer) => timers.Add(athTimer);
        public static void UnregisterTimer(Timer athTimer) => timers.Remove(athTimer);

        public static void UpdateTimers()
        {
            foreach (Timer timer in new List<Timer>(timers)) //needs a new because of modify the list
            {
                timer.Tick(1000);
            }
        }

        public static void ClearTimers() => timers.Clear();
    }
}
