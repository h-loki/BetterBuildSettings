#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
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

    private PlayerSettings.SplashScreenLogo[] _originalLogos;
    private bool _originalShowUnityLogo;
    private bool _hasSnapshot;

    public JObject CreateDefaultPayload()
    {
        var config = new SplashScreenModuleConfig
        {
            restoreAfterBuild = true,
            showUnityLogo = PlayerSettings.SplashScreen.showUnityLogo,
            logos = GetCurrentLogoToggles()
        };

        return JObject.FromObject(config);
    }

    public void Deserialize(JObject payload)
    {
        _config = payload.ToObject<SplashScreenModuleConfig>() ?? new SplashScreenModuleConfig();
        _config.logos ??= new List<SplashScreenLogoToggle>();
    }

    public JObject Serialize() => JObject.FromObject(_config);

    public void Apply(BuildContext context)
    {
        _originalLogos = CloneLogos(PlayerSettings.SplashScreen.logos);
        _originalShowUnityLogo = PlayerSettings.SplashScreen.showUnityLogo;
        _hasSnapshot = true;

        var currentLogos = PlayerSettings.SplashScreen.logos ?? Array.Empty<PlayerSettings.SplashScreenLogo>();
        if (_config.logos.Count != currentLogos.Length)
        {
            throw new InvalidOperationException(
                "Splash Screen config does not match the current logo list. Recreate or update the profile."
            );
        }

        var togglesByIndex = new Dictionary<int, SplashScreenLogoToggle>();
        foreach (var toggle in _config.logos)
        {
            if (toggle == null || togglesByIndex.ContainsKey(toggle.index))
                throw new InvalidOperationException("Splash Screen config contains duplicate or empty logo entries.");

            if (toggle.index < 0 || toggle.index >= currentLogos.Length)
                throw new InvalidOperationException("Splash Screen config contains an invalid logo index: " + toggle.index);

            togglesByIndex.Add(toggle.index, toggle);
        }

        var filteredLogos = new List<PlayerSettings.SplashScreenLogo>(currentLogos.Length);
        for (var index = 0; index < currentLogos.Length; index++)
        {
            if (currentLogos[index].logo == null || togglesByIndex[index].enabled)
                filteredLogos.Add(currentLogos[index]);
        }

        PlayerSettings.SplashScreen.logos = filteredLogos.ToArray();
        PlayerSettings.SplashScreen.showUnityLogo = _config.showUnityLogo;
    }

    public void Restore(BuildContext context)
    {
        if (!_config.restoreAfterBuild || !_hasSnapshot)
            return;

        PlayerSettings.SplashScreen.logos = CloneLogos(_originalLogos);
        PlayerSettings.SplashScreen.showUnityLogo = _originalShowUnityLogo;
        _originalLogos = null;
        _hasSnapshot = false;
    }

    private static List<SplashScreenLogoToggle> GetCurrentLogoToggles()
    {
        var logos = PlayerSettings.SplashScreen.logos ?? Array.Empty<PlayerSettings.SplashScreenLogo>();
        return Enumerable.Range(0, logos.Length)
            .Select(index => new SplashScreenLogoToggle { index = index, enabled = true })
            .ToList();
    }

    private static PlayerSettings.SplashScreenLogo[] CloneLogos(PlayerSettings.SplashScreenLogo[] logos) =>
        logos == null ? Array.Empty<PlayerSettings.SplashScreenLogo>() : logos.ToArray();
}
#endif
