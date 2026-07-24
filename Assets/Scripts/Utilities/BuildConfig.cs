#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.IO;

/// <summary>
/// Build Configuration Wizard — configures and executes Android / iOS builds
/// for Google Play Store release via the Unity Editor menu.
///
/// Menu: JumpChain > Build > Android Release (.aab)
///       JumpChain > Build > Android APK (debug)
///       JumpChain > Build > iOS Release
///       JumpChain > Build > Configure Player Settings
/// </summary>
public static class BuildConfig
{
    // ──────────────────────────────────────────────
    //  App identity  ← Update before each release
    // ──────────────────────────────────────────────
    private const string BUNDLE_ID_ANDROID = "com.yourcompany.jumpchain";
    private const string BUNDLE_ID_IOS     = "com.yourcompany.jumpchain";
    private const string APP_VERSION       = "1.0.0";
    private const int    BUNDLE_VERSION    = 1;      // increment each Play Store upload

    // ──────────────────────────────────────────────
    //  Build output folders
    // ──────────────────────────────────────────────
    private const string BUILD_DIR        = "Builds";
    private const string ANDROID_AAB_DIR  = "Builds/Android/Release";
    private const string ANDROID_APK_DIR  = "Builds/Android/Debug";
    private const string IOS_DIR          = "Builds/iOS";

    // ──────────────────────────────────────────────
    //  Menu items
    // ──────────────────────────────────────────────
    [MenuItem("JumpChain/Build/Configure Player Settings")]
    public static void ConfigureAll()
    {
        ConfigureAndroid();
        ConfigureIOS();
        ConfigureCommon();
        Debug.Log("[Build] ✓ Player Settings configured for release.");
        EditorUtility.DisplayDialog("Build Config",
            "Player settings configured!\n\n" +
            "Android:\n  Bundle ID: " + BUNDLE_ID_ANDROID + "\n  Version: " + APP_VERSION + "\n  AAB + IL2CPP + ARM64\n\n" +
            "iOS:\n  Bundle ID: " + BUNDLE_ID_IOS + "\n  ARM64 only\n\n" +
            "Review keystore settings before building.",
            "OK");
    }

    [MenuItem("JumpChain/Build/Android Release (.aab)")]
    public static void BuildAndroidAAB()
    {
        ConfigureAndroid();
        ConfigureCommon();
        EnsureDirectory(ANDROID_AAB_DIR);

        string outputPath = Path.Combine(ANDROID_AAB_DIR, $"JumpChain_v{APP_VERSION}.aab");

        var options = new BuildPlayerOptions
        {
            scenes      = GetScenes(),
            locationPathName = outputPath,
            target      = BuildTarget.Android,
            options     = BuildOptions.None,
            subtarget   = (int)AndroidBuildType.Release
        };

        EditorUserBuildSettings.buildAppBundle      = true;  // .aab not .apk
        EditorUserBuildSettings.androidBuildSystem   = AndroidBuildSystem.Gradle;

        var report = BuildPipeline.BuildPlayer(options);
        LogBuildReport(report, outputPath);
    }

    [MenuItem("JumpChain/Build/Android APK (Debug)")]
    public static void BuildAndroidAPK()
    {
        ConfigureAndroid();
        EnsureDirectory(ANDROID_APK_DIR);

        string outputPath = Path.Combine(ANDROID_APK_DIR, $"JumpChain_debug_v{APP_VERSION}.apk");

        var options = new BuildPlayerOptions
        {
            scenes      = GetScenes(),
            locationPathName = outputPath,
            target      = BuildTarget.Android,
            options     = BuildOptions.Development | BuildOptions.AllowDebugging,
        };

        EditorUserBuildSettings.buildAppBundle = false;

        var report = BuildPipeline.BuildPlayer(options);
        LogBuildReport(report, outputPath);
    }

    [MenuItem("JumpChain/Build/iOS Release")]
    public static void BuildIOS()
    {
        ConfigureIOS();
        ConfigureCommon();
        EnsureDirectory(IOS_DIR);

        var options = new BuildPlayerOptions
        {
            scenes      = GetScenes(),
            locationPathName = IOS_DIR,
            target      = BuildTarget.iOS,
            options     = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        LogBuildReport(report, IOS_DIR);
    }

    // ──────────────────────────────────────────────
    //  Platform configuration
    // ──────────────────────────────────────────────
    private static void ConfigureCommon()
    {
        PlayerSettings.companyName   = "YourCompany";
        PlayerSettings.productName   = "Jump Chain";
        PlayerSettings.bundleVersion = APP_VERSION;

        // Splash
        PlayerSettings.SplashScreen.show           = true;
        PlayerSettings.SplashScreen.showUnityLogo  = false;

        // Quality
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetManagedStrippingLevel(
            BuildTargetGroup.Android, ManagedStrippingLevel.High);
        PlayerSettings.SetManagedStrippingLevel(
            BuildTargetGroup.iOS, ManagedStrippingLevel.High);

        // Graphics API — only GLES3 + Vulkan on Android (drop GLES2 for better perf)
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
            new[] { UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
                    UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });

        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.iOS, true);

        // Scripting Define Symbols — ensure release defines are set
        // (ADMOB, FIREBASE, PLAYGAMES must be added manually after SDK import)
    }

    private static void ConfigureAndroid()
    {
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android, BUNDLE_ID_ANDROID);

        PlayerSettings.Android.bundleVersionCode        = BUNDLE_VERSION;
        PlayerSettings.Android.targetSdkVersion         = AndroidSdkVersions.AndroidApiLevel34;
        PlayerSettings.Android.minSdkVersion            = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetArchitectures      =
            AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.scriptingBackend         = ScriptingImplementation.IL2CPP;

        // Enable ProGuard-style minify (R8) in release
        PlayerSettings.Android.minifyRelease            = true;
        PlayerSettings.Android.minifyDebug              = false;

        // Portrait only
        PlayerSettings.defaultInterfaceOrientation      = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait      = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;

        // Internet required for ads + GPGS
        PlayerSettings.Android.forceInternetPermission  = true;

        // Keystore — configure path/passwords in Edit > Project Settings > Player
        // PlayerSettings.Android.keystoreName = "...";
        // PlayerSettings.Android.keystorePass = "...";
    }

    private static void ConfigureIOS()
    {
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.iOS, BUNDLE_ID_IOS);

        PlayerSettings.iOS.buildNumber                  = BUNDLE_VERSION.ToString();
        PlayerSettings.iOS.targetDevice                 = iOSTargetDevice.iPhoneAndiPad;
        PlayerSettings.iOS.sdkVersion                   = iOSSdkVersion.DeviceSDK;
        PlayerSettings.iOS.requiresFullScreen            = true;
        PlayerSettings.iOS.statusBarStyle               = iOSStatusBarStyle.BlackTranslucent;

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS,
            ScriptingImplementation.IL2CPP);
        PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1); // ARM64 only

        PlayerSettings.defaultInterfaceOrientation     = UIOrientation.Portrait;
    }

    // ──────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────
    private static string[] GetScenes()
    {
        // Ordered scenes from Build Settings (or define manually)
        var scenes = new System.Collections.Generic.List<string>();
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled) scenes.Add(scene.path);
        }
        return scenes.ToArray();
    }

    private static void EnsureDirectory(string path)
    {
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
    }

    private static void LogBuildReport(BuildReport report, string outputPath)
    {
        if (report.summary.result == BuildResult.Succeeded)
        {
            double sizeMB = report.summary.totalSize / (1024.0 * 1024.0);
            Debug.Log($"[Build] ✓ SUCCESS → {outputPath}  ({sizeMB:F1} MB)  " +
                      $"Time: {report.summary.totalTime.TotalSeconds:F1}s");
            EditorUtility.DisplayDialog("Build Succeeded!",
                $"Output: {outputPath}\nSize: {sizeMB:F1} MB\nTime: {report.summary.totalTime.TotalSeconds:F1}s",
                "OK");
        }
        else
        {
            Debug.LogError($"[Build] ✗ FAILED: {report.summary.result}");
            foreach (var step in report.steps)
                foreach (var msg in step.messages)
                    if (msg.type == LogType.Error)
                        Debug.LogError($"  {step.name}: {msg.content}");
        }
    }
}

// ──────────────────────────────────────────────────────────────
//  Pre-build processor — runs before every build
// ──────────────────────────────────────────────────────────────
public class PreBuildProcessor : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        Debug.Log("[PreBuild] Running pre-build checks...");

        // Ensure test mode is disabled on ads config
        var adsCfg = UnityEditor.AssetDatabase.LoadAssetAtPath<AdsConfig>(
            "Assets/Resources/AdsConfig.asset");
        if (adsCfg != null && adsCfg.IsTestMode)
        {
            Debug.LogWarning("[PreBuild] ⚠ AdsConfig.IsTestMode is TRUE — " +
                             "remember to set to FALSE before Play Store upload.");
        }

        // Check Firebase config exists
        bool hasGoogleServices =
            File.Exists("Assets/google-services.json") ||
            File.Exists("Assets/GoogleService-Info.plist");

        if (!hasGoogleServices)
            Debug.LogWarning("[PreBuild] ⚠ google-services.json / GoogleService-Info.plist not found. " +
                             "Firebase will not work without it.");

        Debug.Log("[PreBuild] ✓ Pre-build checks complete.");
    }
}
#endif
