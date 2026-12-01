using System;
using UnityEngine;

namespace TapEmpire.Services
{
    public static class AndroidFirebaseCrashlytics
    {
        public static void RecordException(Exception exception)
        {
#if UNITY_EDITOR
            Debug.Log($"Crashlytics non-fatal: {exception.Message}");
#elif UNITY_ANDROID
            try
            {
                using var crashlyticsClass = new AndroidJavaClass("com.google.firebase.crashlytics.FirebaseCrashlytics");
                using var crashlytics = crashlyticsClass.CallStatic<AndroidJavaObject>("getInstance");
                using var throwable = new AndroidJavaObject("java.lang.Exception", exception.ToString());
                crashlytics.Call("recordException", throwable);
            }
            catch (Exception jniException)
            {
                Debug.LogException(jniException);
            }
#endif
        }
    }
}
