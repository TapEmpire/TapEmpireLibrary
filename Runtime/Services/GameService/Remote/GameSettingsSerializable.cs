using System;
using System.Collections.Generic;
using System.Linq;
using TapEmpire.Settings;

namespace TapEmpire.Services
{
    public class GameSettingsRemoteModel : IRemoteModel<GameSettings>
    {
        public int? AdsOnQuitFromLevel;
        public int? AdsOnRestartFromLevel;
        public WinFlow? WinFlow;
        public List<int> WinFlowExceptionLevels;

        public virtual void FromSettings(GameSettings settings)
        {
            AdsOnQuitFromLevel = settings.AdsOnQuitFromLevel;
            AdsOnRestartFromLevel = settings.AdsOnRestartFromLevel;
            WinFlow = settings.WinFlow;
            WinFlowExceptionLevels = settings.WinFlowExceptionLevels;
        }

        public virtual void ToSettings(GameSettings settings)
        {
            settings.AdsOnQuitFromLevel = AdsOnQuitFromLevel ?? settings.AdsOnQuitFromLevel;
            settings.AdsOnRestartFromLevel = AdsOnRestartFromLevel ?? settings.AdsOnRestartFromLevel;
            settings.WinFlow = WinFlow ?? settings.WinFlow;

            if (WinFlowExceptionLevels != null)
            {
                settings.WinFlowExceptionLevels = WinFlowExceptionLevels.ToList();
            }
        }
    }

    [Serializable]
    public class GameSettingsSerializable : RemoteSerializableBase<GameSettings, GameSettingsRemoteModel>
    {
        public override string TokenName => "GameSettings";
    }
}
