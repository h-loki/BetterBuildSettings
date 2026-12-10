#if UNITY_EDITOR
using BetterBuildSettings.Core;
using UnityEditor;

[InitializeOnLoad]
internal static class SplashScreenModuleRegistration
{
    static SplashScreenModuleRegistration() =>
        BuildModuleRegistry.Register<SplashScreenModule>();
}
#endif
