#if UNITY_EDITOR
using System;

[Serializable]
public sealed class SplashScreenModuleConfig
{
    public bool restoreAfterBuild = true;
    public bool showUnityLogo = true;
}
#endif
