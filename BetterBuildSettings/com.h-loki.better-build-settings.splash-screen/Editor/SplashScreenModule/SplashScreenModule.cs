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

    public JObject Serialize() =>
        JObject.FromObject(_config);

    public void Apply(BuildContext context)
    {
        _originalLogos = CloneLogos(PlayerSettings.SplashScreen.logos);
        _originalShowUnityLogo = PlayerSettings.SplashScreen.showUnityLogo;
        _hasSnapshot = true;

        var currentLogos = PlayerSettings.SplashScreen.logos ?? Array.Empty<PlayerSettings.SplashScreenLogo>();
        var configuredKeys = new HashSet<string>(StringComparer.Ordinal);
        var currentCustomKeys = new HashSet<string>(StringComparer.Ordinal);
        var enabledByKey = new Dictionary<string, bool>(StringComparer.Ordinal);
        var occurrenceByPath = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var toggle in _config.logos)
        {
            if (toggle == null)
                continue;

            var key = CreateKey(toggle.assetGuid, toggle.occurrence);
            if (!configuredKeys.Add(key))
                throw new InvalidOperationException(
                    "Splash Screen config contains duplicate logo entries: " + key
                );

            enabledByKey[key] = toggle.enabled;
        }

        var filteredLogos = new List<PlayerSettings.SplashScreenLogo>(currentLogos.Length);

        foreach (var logo in currentLogos)
        {
            if (logo.logo == null)
            {
                filteredLogos.Add(logo);
                continue;
            }

            if (logo.logo == PlayerSettings.SplashScreenLogo.unityLogo)
            {
                if (_config.showUnityLogo)
                    filteredLogos.Add(logo);

                continue;
            }

            var assetPath = AssetDatabase.GetAssetPath(logo.logo);
            if (string.IsNullOrWhiteSpace(assetPath))
                throw new InvalidOperationException(
                    "Splash Screen contains a logo without an asset path."
                );

            var assetGuid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrWhiteSpace(assetGuid))
                throw new InvalidOperationException(
                    "Splash Screen logo asset has no GUID: " + assetPath
                );

            occurrenceByPath.TryGetValue(assetPath, out var occurrence);
            occurrenceByPath[assetPath] = occurrence + 1;

            var key = CreateKey(assetGuid, occurrence);
            currentCustomKeys.Add(key);

            if (!enabledByKey.TryGetValue(key, out var enabled))
                throw new InvalidOperationException(
                    "Splash Screen config is missing logo: " + assetPath
                );

            if (enabled)
                filteredLogos.Add(logo);
        }

        var missingCurrentLogos = configuredKeys
            .Where(x => !currentCustomKeys.Contains(x))
            .ToArray();

        if (missingCurrentLogos.Length > 0)
        {
            throw new InvalidOperationException(
                "Splash Screen config contains missing logos: " +
                string.Join(", ", missingCurrentLogos)
            );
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
        var result = new List<SplashScreenLogoToggle>();
        var occurrenceByPath = new Dictionary<string, int>(StringComparer.Ordinal);
        var logos = PlayerSettings.SplashScreen.logos ?? Array.Empty<PlayerSettings.SplashScreenLogo>();

        foreach (var logo in logos)
        {
            if (logo.logo == null || logo.logo == PlayerSettings.SplashScreenLogo.unityLogo)
                continue;

            var assetPath = AssetDatabase.GetAssetPath(logo.logo);
            if (string.IsNullOrWhiteSpace(assetPath))
                continue;

            var assetGuid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrWhiteSpace(assetGuid))
                continue;

            occurrenceByPath.TryGetValue(assetPath, out var occurrence);
            occurrenceByPath[assetPath] = occurrence + 1;

            result.Add(new SplashScreenLogoToggle
            {
                assetGuid = assetGuid,
                assetPath = assetPath,
                occurrence = occurrence,
                enabled = true
            });
        }

        return result;
    }

    private static string CreateKey(string assetGuid, int occurrence) =>
        assetGuid + "#" + occurrence;

    private static PlayerSettings.SplashScreenLogo[] CloneLogos(
        PlayerSettings.SplashScreenLogo[] logos)
    {
        return logos == null
            ? Array.Empty<PlayerSettings.SplashScreenLogo>()
            : logos.ToArray();
    }
}
#endif
