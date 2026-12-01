using System.Collections;
using SNetwork;
using UnityEngine;

namespace GTFO.CrashTestDummies;

/// <summary>
/// The one shape every periodic routine of this mod has: wait an interval (never under a second), stop
/// once its level is over, skip the pass unless it's switched on and this client is the host, then run
/// the pass through <see cref="CoroutineSafety"/> so an exception costs that one pass, never the loop.
/// The ambient trickle, the cleanup sweep and the framerate valve supply only their pass.
/// </summary>
internal static class LevelLoop
{
    // A zero or negative interval would run the pass every frame.
    private const float MinIntervalSeconds = 1f;

    /// <param name="run">The <see cref="LevelRoutines.Run"/> this loop belongs to; it ends once that level is over.</param>
    /// <param name="label">Names the loop in the log when a pass throws.</param>
    /// <param name="intervalSeconds">Read before every wait, so a config change applies on the next pass.</param>
    /// <param name="enabled">Read after every wait; the pass is skipped while it's false.</param>
    /// <param name="pass">One pass; it may span frames (the ambient scatter does).</param>
    /// <param name="beforeWait">Runs before every wait (the framerate valve starts its measuring window there).</param>
    public static IEnumerator Run(
        int run, string label, Func<float> intervalSeconds, Func<bool> enabled, Func<IEnumerator> pass,
        Action? beforeWait = null)
    {
        while (true)
        {
            beforeWait?.Invoke();
            yield return new WaitForSeconds(Math.Max(MinIntervalSeconds, intervalSeconds()));

            if (!LevelRoutines.IsCurrent(run))
                yield break;

            if (!enabled() || !SNet.IsMaster)
                continue;

            yield return CoroutineSafety.Run(pass(), label);
        }
    }
}
