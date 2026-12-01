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
    // The measuring window: it starts before each wait (the interval is floored at a second by LevelLoop,
    // so it never measures a single frame's noisy rate) and ends when the pass runs.
    private static int _frameAtStart;
    private static float _timeAtStart;

    /// <param name="run">The <see cref="LevelRoutines.Run"/> this loop belongs to; it ends once that level is over.</param>
    public static IEnumerator Routine(int run) => LevelLoop.Run(
        run, "performance guard",
        () => Settings.PerformanceCheckIntervalSeconds.Value,
        () => Settings.PerformanceGuardEnabled.Value,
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
        if (averageFps >= Settings.MinAcceptableFPS.Value)
            yield break;

        var removed = EnemyCleanup.DespawnHiddenEnemies(Settings.PerformanceDespawnBatchSize.Value);
        if (removed > 0)
            Plugin.Logger.LogInfo(
                $"CrashTestDummies: framerate dipped to {averageFps:F0} (below {Settings.MinAcceptableFPS.Value:F0}) - " +
                $"recycled {removed} unseen dummies ({EnemyCleanup.AliveCount} left alive).");
    }
}
