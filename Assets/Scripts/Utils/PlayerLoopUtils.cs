using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.LowLevel;

namespace SR_MXM
{
    public static class PlayerLoopUtils
    {
        public static void PrintPlayerLoop(PlayerLoopSystem loop)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Unity Loop:");

            foreach (PlayerLoopSystem loopSystem in loop.subSystemList)
            {
                PrintSubsystem(loopSystem, sb, 0);
            }

            Debug.Log(sb.ToString());
        }

        static void PrintSubsystem(PlayerLoopSystem sys, StringBuilder sb, int level)
        {
            sb.Append(' ', level * 2).AppendLine(sys.type.ToString());

            if (sys.subSystemList == null || sys.subSystemList.Length == 0) return;

            foreach (PlayerLoopSystem loopSystem in sys.subSystemList)
            {
                PrintSubsystem(loopSystem, sb, level + 1);
            }
        }

        public static bool InsertSystem<T>(ref PlayerLoopSystem sys, in PlayerLoopSystem sysToInsert, int index)
        {
            if (sys.type != typeof(T)) return HandleSubSysLoop<T>(ref sys, sysToInsert, index);

            var playerLoopSysList = new List<PlayerLoopSystem>();
            if (sys.subSystemList != null) playerLoopSysList.AddRange(sys.subSystemList);

            playerLoopSysList.Insert(index, sysToInsert);
            sys.subSystemList = playerLoopSysList.ToArray();

            return true;
        }

        private static bool HandleSubSysLoop<T>(ref PlayerLoopSystem sys, in PlayerLoopSystem sysToInsert, int index)
        {
            if (sys.subSystemList == null) return false;

            for (int i = 0; i < sys.subSystemList.Length; i++)
            {
                if (!InsertSystem<T>(ref sys.subSystemList[i], sysToInsert, index)) continue;

                return true;
            }

            return false;
        }

        public static void RemoveSystem<T>(ref PlayerLoopSystem sys, in PlayerLoopSystem sysToRemove)
        {
            if (sys.subSystemList == null) return;

            var playerLoopSysList = new List<PlayerLoopSystem>(sys.subSystemList);
            for (int i = 0; i < playerLoopSysList.Count; i++)
            {
                if (playerLoopSysList[i].type == sysToRemove.type && playerLoopSysList[i].updateDelegate == sysToRemove.updateDelegate) //Could be same type but different delegate
                {
                    playerLoopSysList.RemoveAt(i);
                    sys.subSystemList = playerLoopSysList.ToArray();
                }
            }

            HandleSubSysLoopForRemoval<T>(ref sys, sysToRemove);
        }

        private static void HandleSubSysLoopForRemoval<T>(ref PlayerLoopSystem sys, in PlayerLoopSystem sysToRemove)
        {
            if (sys.subSystemList == null) return;

            for (int i = 0; i < sys.subSystemList.Length; i++)
            {
                RemoveSystem<T>(ref sys.subSystemList[i], sysToRemove);
            }
        }
    }
}
