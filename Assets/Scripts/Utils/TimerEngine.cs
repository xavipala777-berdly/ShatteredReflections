using UnityEditor;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;


namespace SR_MXM
{
    internal static class TimerBootstrapper
    {
        private static PlayerLoopSystem timerSys;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        internal static void Initialize()
        {
            PlayerLoopSystem currentLoop = PlayerLoop.GetCurrentPlayerLoop();

            if (!InsertManager<Update>(ref currentLoop, 0))
            {
                Debug.LogWarning("AthTimers could not be initialized, the Update loop was not found.");
                return;
            }

            PlayerLoop.SetPlayerLoop(currentLoop);
            PlayerLoopUtils.PrintPlayerLoop(currentLoop);

#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

            static void OnPlayModeStateChanged(PlayModeStateChange state)
            {
                if (state == PlayModeStateChange.ExitingPlayMode)
                {
                    PlayerLoopSystem currentLoop = PlayerLoop.GetCurrentPlayerLoop();
                    RemoveManager<Update>(ref currentLoop);

                    TimerManager.ClearTimers();
                }
            }
#endif
        }

        static void RemoveManager<T>(ref PlayerLoopSystem sys)
        {
            PlayerLoopUtils.RemoveSystem<T>(ref sys, timerSys);
        }

        static bool InsertManager<T>(ref PlayerLoopSystem sys, int index)
        {
            timerSys = new PlayerLoopSystem
            {
                type = typeof(TimerManager),
                updateDelegate = TimerManager.UpdateTimers,
                subSystemList = null
            };

            return PlayerLoopUtils.InsertSystem<T>(ref sys, timerSys, index);
        }
    }
}
