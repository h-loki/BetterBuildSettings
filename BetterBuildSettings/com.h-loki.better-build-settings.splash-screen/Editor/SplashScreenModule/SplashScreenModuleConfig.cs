#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[Serializable]
public sealed class SplashScreenModuleConfig
{
    public bool restoreAfterBuild = true;

    public bool showUnityLogo = true;

    [ListDrawerSettings(HideAddButton = true, HideRemoveButton = true)]
    public List<SplashScreenLogoToggle> logos = new();
}

[Serializable]
public sealed class SplashScreenLogoToggle
{
    [ReadOnly]
    public string assetGuid;

    [ReadOnly]
    public string assetPath;

    [ReadOnly]
    public int occurrence;

    public bool enabled = true;
}
#endif
