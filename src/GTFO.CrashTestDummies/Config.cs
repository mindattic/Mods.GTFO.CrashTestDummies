using BepInEx.Configuration;

namespace GTFO.CrashTestDummies;

internal static class Settings
{
    /// <summary>
    /// Binds the master switch, the cfg's first entry ("0. Mod" sorts ahead of every other section),
    /// so the mod can be turned off from its .cfg where a mod manager profile doesn't list it. Bound
    /// before anything else; when it's off the plugin loads nothing.
    /// </summary>
    public static bool BindMasterSwitch(ConfigFile config)
    {
        var enabled = config.Bind(
            "0. Mod", "Enabled", true,
            "Turn the whole mod on or off. When false, the mod loads nothing: no patches, no hotkeys, no dummies.");

        // v3 had a [General] Enabled that only stopped spawning; it's replaced by this one. A saved
        // false carries over, then the old key leaves the file. (Binding it picks up the saved value;
        // with none in the file it's the default true and changes nothing.)
        var legacy = new ConfigDefinition("General", "Enabled");
        if (!config.Bind(legacy, true).Value)
            enabled.Value = false;
        config.Remove(legacy);
        config.Save();

        return enabled.Value;
    }

}
