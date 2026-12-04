using System.Collections.Generic;
using UnityEngine;

namespace TapEmpire.Settings
{
    public enum WinFlow
    {
        Next,
        Menu,
    }

    [CreateAssetMenu(menuName = "TapEmpire/Settings/GameSettings", fileName = "GameSettings")]
    public class GameSettings : ScriptableObject
    {
        public bool AutoRestartLevel;

        [Header("Ads")]
        public int AdsOnQuitFromLevel = -1;
        public int AdsOnRestartFromLevel = 0;

        [Header("Win flow")]
        public WinFlow WinFlow = WinFlow.Next;
        public List<int> WinFlowExceptionLevels = new();
    }
}
