using BepInEx.Configuration;
using System.Collections;
using UnityEngine;

namespace GTFO.CrashTestDummies;

/// <summary>
/// Self-management safety valve: every PerformanceCheckIntervalSeconds, measures the host's average
/// framerate since the last check and, if it's below MinAcceptableFPS, recycles a batch of currently
/// out-of-sight dummies (see <see cref="EnemyCleanup.DespawnHiddenEnemies"/>) to claw back performance.
/// This is on top of (not instead of) the age-gated cleanup sweep, so the mod can never become the
/// reason the game chugs regardless of what the population cap or cleanup interval are set to.
/// </summary>
internal static class PerformanceGuard
{
    internal static ConfigEntry<bool> PerformanceGuardEnabled = null!;
    internal static ConfigEntry<float> MinAcceptableFPS = null!;
    internal static ConfigEntry<float> PerformanceCheckIntervalSeconds = null!;
    internal static ConfigEntry<int> PerformanceDespawnBatchSize = null!;

    internal static void Bind(ConfigFile config)
    {
        PerformanceGuardEnabled = config.Bind(
            "Performance", "PerformanceGuardEnabled", true,
            "Self-management safety valve: if the host's framerate drops below MinAcceptableFPS, " +
            "immediately recycle some currently out-of-sight dummies (regardless of age) to claw back " +
            "performance, so the mod never becomes the reason the game chugs. Never touches a dummy a " +
            "player might be looking at.");
        MinAcceptableFPS = config.Bind(
            "Performance", "MinAcceptableFPS", 45f,
            "If the host's average framerate over a PerformanceCheckIntervalSeconds window falls below " +
            "this, the performance guard kicks in and starts despawning unseen dummies.");
        PerformanceCheckIntervalSeconds = config.Bind(
            "Performance", "PerformanceCheckIntervalSeconds", 5f,
            "How often, in seconds, to measure the average framerate and react if it's too low (at least 1).");
        PerformanceDespawnBatchSize = config.Bind(
            "Performance", "PerformanceDespawnBatchSize", 25,
            "How many unseen dummies to recycle, oldest first, each time the framerate is measured below " +
            "MinAcceptableFPS. Repeats every check interval until the framerate recovers or there are no " +
            "more unseen dummies left to remove.");
    }

    // The measuring window: it starts before each wait (the interval is floored at a second by LevelLoop,
    // so it never measures a single frame's noisy rate) and ends when the pass runs.
    private static int _frameAtStart;
    private static float _timeAtStart;

    /// <param name="run">The <see cref="LevelRoutines.Run"/> this loop belongs to; it ends once that level is over.</param>
    public static IEnumerator Routine(int run) => LevelLoop.Run(
        run, "performance guard",
        () => PerformanceGuard.PerformanceCheckIntervalSeconds.Value,
        () => PerformanceGuard.PerformanceGuardEnabled.Value,
        Pass,
        beforeWait: () =>
        {
            _frameAtStart = Time.frameCount;
            _timeAtStart = Time.unscaledTime;
        });

    private static IEnumerator Pass()
    {
        var elapsed = Time.unscaledTime - _timeAtStart;
        if (elapsed <= 0f)
            yield break;

        var averageFps = (Time.frameCount - _frameAtStart) / elapsed;
        if (averageFps >= PerformanceGuard.MinAcceptableFPS.Value)
            yield break;

        var removed = EnemyCleanup.DespawnHiddenEnemies(PerformanceGuard.PerformanceDespawnBatchSize.Value);
        if (removed > 0)
            Plugin.Logger.LogInfo(
                $"CrashTestDummies: framerate dipped to {averageFps:F0} (below {PerformanceGuard.MinAcceptableFPS.Value:F0}) - " +
                $"recycled {removed} unseen dummies ({EnemyCleanup.AliveCount} left alive).");
    }
}
