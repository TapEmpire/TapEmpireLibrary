using System;
using System.Collections.Generic;
using TapEmpire.Services;

namespace TapEmpire.Services
{
    [Serializable]
    public class AdsSettingsSerializable : RemoteSerializableBase<AdsSettings, AdsSettingsSerializable.AdsRemoteModel>
    {
        public override string TokenName => "AdsSettings";

        public class AdsRemoteModel : IRemoteModel<AdsSettings>
        {
            public bool? EnableMetica;
            public bool? EnableMeticaBanners;
            public bool? EnableBanner;
            public bool? EnableMrec;
            public bool? EnableAdSessionGuard;
            public int? FromLevel;
            public int? BannerFromLevel;
            public int? RewardedFromLevel;
            public List<TimerData> TimerData;
            public bool? ResetTimerAfterRewarded;

            public void FromSettings(AdsSettings settings)
            {
                EnableMetica = settings.EnableMetica;
                EnableMeticaBanners = settings.EnableMeticaBanners;
                EnableBanner = settings.EnableBanner;
                EnableMrec = settings.EnableMrec;
                EnableAdSessionGuard = settings.EnableAdSessionGuard;
                FromLevel = settings.FromLevel;
                BannerFromLevel = settings.BannerFromLevel;
                RewardedFromLevel = settings.RewardedFromLevel;
                TimerData = settings.TimerData;
                ResetTimerAfterRewarded = settings.ResetTimerAfterRewarded;
            }

            public void ToSettings(AdsSettings settings)
            {
                settings.EnableMetica = EnableMetica ?? settings.EnableMetica;
                settings.EnableMeticaBanners = EnableMeticaBanners ?? settings.EnableMeticaBanners;
                settings.EnableBanner = EnableBanner ?? settings.EnableBanner;
                settings.EnableMrec = EnableMrec ?? settings.EnableMrec;
                settings.EnableAdSessionGuard = EnableAdSessionGuard ?? settings.EnableAdSessionGuard;
                settings.FromLevel = FromLevel ?? settings.FromLevel;
                settings.BannerFromLevel = BannerFromLevel ?? settings.BannerFromLevel;
                settings.RewardedFromLevel = RewardedFromLevel ?? settings.RewardedFromLevel;
                if (TimerData != null)
                {
                    settings.TimerData.Clear();
                    settings.TimerData.AddRange(TimerData);
                }

                settings.ResetTimerAfterRewarded = ResetTimerAfterRewarded ?? settings.ResetTimerAfterRewarded;
            }
        }
    }
}
