using System;
using UnityEngine;

namespace TapEmpire.Services
{
    public static class AndroidFirebaseAnalytics
    {
        public static void LogEvent(string name)
        {
#if UNITY_EDITOR
            Debug.Log($"Firebase event: {name}");
#elif UNITY_ANDROID
            try
            {
                using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var context = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                using var analyticsClass = new AndroidJavaClass("com.google.firebase.analytics.FirebaseAnalytics");
                using var analytics = analyticsClass.CallStatic<AndroidJavaObject>("getInstance", context);
                using var parameters = new AndroidJavaObject("android.os.Bundle");
                analytics.Call("logEvent", name, parameters);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
#endif
        }
    }
}
