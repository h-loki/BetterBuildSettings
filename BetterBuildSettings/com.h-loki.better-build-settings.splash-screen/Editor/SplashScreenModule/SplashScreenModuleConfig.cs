#if UNITY_EDITOR
using System;
using System.Collections.Generic;

[Serializable]
public sealed class SplashScreenModuleConfig
{
    public bool restoreAfterBuild = true;
    public bool showUnityLogo = true;
    public List<bool> logos = new();
}
#endif
