#if UNITY_EDITOR
using System;
using BetterBuildSettings.Core;
using Newtonsoft.Json.Linq;
using Sirenix.OdinInspector;
using UnityEditor;

[Serializable]
public sealed class SplashScreenModule : IBuildModule
{
    public string Id => "splash-screen";
    public string DisplayName => "Splash Screen";

    [ShowInInspector]
    [HideLabel]
    [HideReferenceObjectPicker]
    private SplashScreenModuleConfig _config = new();

    private bool _originalShowUnityLogo;
    private bool _hasSnapshot;

    public JObject CreateDefaultPayload()
    {
        var config = new SplashScreenModuleConfig
        {
            restoreAfterBuild = true,
            showUnityLogo = PlayerSettings.SplashScreen.showUnityLogo
        };

        return JObject.FromObject(config);
    }

    public void Deserialize(JObject payload)
    {
        _config = payload.ToObject<SplashScreenModuleConfig>() ?? new SplashScreenModuleConfig();
    }

    public JObject Serialize() => JObject.FromObject(_config);

    public void Apply(BuildContext context)
    {
        _originalShowUnityLogo = PlayerSettings.SplashScreen.showUnityLogo;
        _hasSnapshot = true;
        PlayerSettings.SplashScreen.showUnityLogo = _config.showUnityLogo;
    }

    public void Restore(BuildContext context)
    {
        if (!_config.restoreAfterBuild || !_hasSnapshot)
            return;

        PlayerSettings.SplashScreen.showUnityLogo = _originalShowUnityLogo;
        _hasSnapshot = false;
    }
}
#endif
