using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using BepInEx.Configuration;
using HarmonyLib;
using Photon.Realtime;

namespace FusionPhotonRedirect;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    public static ConfigEntry<string> ConfigFusionAppId;
    public static ConfigEntry<string> ConfigQuantumAppId;
    public static ConfigEntry<string> ConfigRealtimeAppId;
    public static ConfigEntry<string> ConfigVoiceAppId;
    public static ConfigEntry<string> ConfigChatAppId;
    public static ConfigEntry<bool> ConfigDisableAuth;
    
    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
        
        ConfigFusionAppId = Config.Bind(
            "Photon Settings",
            "FusionAppId",
            (string)null,
            "Your custom Photon Fusion App ID."
        );
        
        ConfigQuantumAppId = Config.Bind(
            "Photon Settings",
            "QuantumAppId",
            (string)null,
            "Your custom Photon Quantum App ID."
        );
        
        ConfigRealtimeAppId = Config.Bind(
            "Photon Settings",
            "RealtimeAppId",
            (string)null,
            "Your custom Photon Realtime App ID."
        );

        ConfigVoiceAppId = Config.Bind(
            "Photon Settings",
            "VoiceAppId",
            (string)null,
            "Your custom Photon Voice App ID."
        );
        
        ConfigChatAppId = Config.Bind(
            "Photon Settings",
            "ChatAppId",
            (string)null,
            "Your custom Photon Chat App ID."
        );

        ConfigDisableAuth = Config.Bind(
            "Photon Settings",
            "DisableAuth",
            true,
            "Disables Authentication for Photon servers."
        );
    }
}

[HarmonyPatch]
internal static class PhotonPatches
{
    [HarmonyPatch(typeof(Fusion.NetworkRunner), nameof(Fusion.NetworkRunner.StartGame))]
    [HarmonyPrefix]
    public static void ModifyNetworkArgs(object args)
    {
        if (args == null) return;

        var settingsField = AccessTools.Field(args.GetType(), "CustomPhotonAppSettings");
        var appSettings = settingsField?.GetValue(args);

        if (appSettings != null)
        {
            var type = appSettings.GetType();
            if (!string.IsNullOrEmpty(Plugin.ConfigFusionAppId.Value))
                AccessTools.Field(type, "AppIdFusion")?.SetValue(appSettings, Plugin.ConfigFusionAppId.Value);
            if (!string.IsNullOrEmpty(Plugin.ConfigQuantumAppId.Value))
                AccessTools.Field(type, "AppIdQuantum")?.SetValue(appSettings, Plugin.ConfigQuantumAppId.Value);
            if (!string.IsNullOrEmpty(Plugin.ConfigRealtimeAppId.Value))
                AccessTools.Field(type, "AppIdRealtime")?.SetValue(appSettings, Plugin.ConfigFusionAppId.Value);
            if (!string.IsNullOrEmpty(Plugin.ConfigVoiceAppId.Value))
                AccessTools.Field(type, "AppIdVoice")?.SetValue(appSettings, Plugin.ConfigVoiceAppId.Value);
            if (!string.IsNullOrEmpty(Plugin.ConfigChatAppId.Value))
                AccessTools.Field(type, "AppIdChat")?.SetValue(appSettings, Plugin.ConfigChatAppId.Value);
        }
        
        var authField = AccessTools.Field(args.GetType(), "AuthValues");
        var authValues = authField?.GetValue(args);

        if (authValues is AuthenticationValues auth && Plugin.ConfigDisableAuth.Value)
        {
            auth.AuthType = CustomAuthenticationType.None;
        }
    }
}