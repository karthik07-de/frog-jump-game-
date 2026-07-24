using UnityEngine;

/// <summary>
/// Cross-platform vibration wrapper.
/// On iOS uses Handheld.Vibrate; on Android sends native short/long pulses.
/// </summary>
public static class VibrationManager
{
    public static void VibrateTap()
    {
        if (PlayerProgressManager.Instance != null &&
            !PlayerProgressManager.Instance.VibrationEnabled) return;

#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidVibrate(50);   // 50ms short tap
#elif UNITY_IOS && !UNITY_EDITOR
        Handheld.Vibrate();
#endif
    }

    public static void VibrateStrong()
    {
        if (PlayerProgressManager.Instance != null &&
            !PlayerProgressManager.Instance.VibrationEnabled) return;

#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidVibrate(200);
#elif UNITY_IOS && !UNITY_EDITOR
        Handheld.Vibrate();
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private static void AndroidVibrate(long milliseconds)
    {
        using var vibrator = new AndroidJavaObject(
            "android.os.Vibrator",
            new AndroidJavaClass("com.unity3d.player.UnityPlayer")
                .GetStatic<AndroidJavaObject>("currentActivity")
                .Call<AndroidJavaObject>("getSystemService", "vibrator"));

        vibrator.Call("vibrate", milliseconds);
    }
#endif
}
