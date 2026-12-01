using BepInEx.Configuration;
using System.Collections;
using Player;

namespace GTFO.CrashTestDummies;

/// <summary>
/// Every AmbientIntervalSeconds, scatters a random (AmbientCountMin-AmbientCountMax) number of more
/// dummies near the local player, skipping any spot currently inside a player's view cone, so they
/// never visibly pop in - they're just there next time you look.
/// </summary>
internal static class AmbientSpawner
{
    internal static ConfigEntry<bool> AmbientSpawnEnabled = null!;
    internal static ConfigEntry<float> AmbientIntervalSeconds = null!;
    internal static ConfigEntry<int> AmbientCountMin = null!;
    internal static ConfigEntry<int> AmbientCountMax = null!;
    internal static ConfigEntry<float> AmbientSkipFirstMeters = null!;
    internal static ConfigEntry<float> AmbientMaxDistanceMeters = null!;

    internal static void Bind(ConfigFile config)
    {
        AmbientSpawnEnabled = config.Bind(
            "Ambient", "AmbientSpawnEnabled", true,
            "Every AmbientIntervalSeconds, scatter a few more dummies near the local player, skipping any " +
            "spot currently in a player's view so they never visibly pop in.");
        AmbientIntervalSeconds = config.Bind(
            "Ambient", "AmbientIntervalSeconds", 60f,
            "How often, in seconds, to run the ambient scatter (at least 1).");
        AmbientCountMin = config.Bind(
            "Ambient", "AmbientCountMin", 50,
            "Minimum enemies to scatter each time the ambient scatter runs (inclusive).");
        AmbientCountMax = config.Bind(
            "Ambient", "AmbientCountMax", 100,
            "Maximum enemies to scatter each time the ambient scatter runs (inclusive). A random count " +
            "between AmbientCountMin and this is picked on every run.");
        AmbientSkipFirstMeters = config.Bind(
            "Ambient", "AmbientSkipFirstMeters", 10f,
            "No ambient dummy is placed closer than this to the local player.");
        AmbientMaxDistanceMeters = config.Bind(
            "Ambient", "AmbientMaxDistanceMeters", 100f,
            "No ambient dummy is placed farther than this from the local player.");
    }

    private static bool warnedInvertedRange;

    // G.CTD-T47: AmbientCountMin above AmbientCountMax (or a negative bound) is a config mistake, not a
    // request for a negative or inverted range: use the two values as the range's ends, never below 0,
    // and say so once.
    private static (int lo, int hi) CountRange(int min, int max)
    {
        if (min > max && !warnedInvertedRange)
        {
            warnedInvertedRange = true;
            Plugin.Logger.LogWarning(
                $"CrashTestDummies: AmbientCountMin ({min}) is above AmbientCountMax ({max}); using {max}-{min}.");
        }
        return (Math.Max(0, Math.Min(min, max)), Math.Max(0, Math.Max(min, max)));
    }

    /// <param name="run">The <see cref="LevelRoutines.Run"/> this loop belongs to; it ends once that level is over.</param>
    public static IEnumerator Routine(int run) => LevelLoop.Run(
        run, "ambient spawn",
        () => AmbientSpawner.AmbientIntervalSeconds.Value,
        () => AmbientSpawner.AmbientSpawnEnabled.Value,
        Pass);

    private static IEnumerator Pass()
    {
        if (!PlayerManager.TryGetLocalPlayerAgent(out var localAgent) || localAgent == null)
            yield break;

        var (lo, hi) = CountRange(AmbientSpawner.AmbientCountMin.Value, AmbientSpawner.AmbientCountMax.Value);
        var count = UnityEngine.Random.Range(lo, hi + 1);
        yield return EnemySpawner.SpawnAround(
            localAgent.transform.position,
            AmbientSpawner.AmbientSkipFirstMeters.Value,
            AmbientSpawner.AmbientMaxDistanceMeters.Value,
            EnemySpawner.MinSpacingMeters.Value,
            count);
    }
}
