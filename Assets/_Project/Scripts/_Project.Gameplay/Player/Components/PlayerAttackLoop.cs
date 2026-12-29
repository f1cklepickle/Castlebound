using Castlebound.Gameplay.Combat;
using UnityEngine;

public class PlayerAttackLoop : MonoBehaviour
{
    // Attack 01 has six equal exposures. Only the fifth can deal damage.
    private static readonly AttackPhaseProfile Attack01 = new AttackPhaseProfile(4f, 1f, 1f);

    private readonly AttackClock attackClock = new AttackClock();
    private int completedSwingCount;
    private int startedSwingCount;

    public bool IsSwingActive => attackClock.IsRunning;
    public bool IsHitWindowOpen => attackClock.Phase == AttackClockPhase.Active;
    public int CompletedSwingCount => completedSwingCount;
    public int StartedSwingCount => startedSwingCount;
    public float CurrentAttackRate => attackClock.CurrentSwing.AttackRate;
    public float CurrentWindupDuration => attackClock.CurrentSwing.WindupDuration;
    public float CurrentActiveDuration => attackClock.CurrentSwing.ActiveDuration;
    public float CurrentRecoveryDuration => attackClock.CurrentSwing.RecoveryDuration;
    public float CurrentSwingDuration => attackClock.CurrentSwing.Duration;
    public float MinSwingDuration => 1f / AttackRatePolicy.MaximumAttackRate;
    public float NormalizedSwingProgress => attackClock.NormalizedProgress;

    public void Tick(float deltaTime, float effectiveAttackRate, bool isHeld)
    {
        if (!attackClock.IsRunning && isHeld)
            StartSwing(effectiveAttackRate);

        float remainingDelta = NormalizeDelta(deltaTime);
        while (remainingDelta > 0f && attackClock.IsRunning)
        {
            AttackClockStep step = attackClock.Advance(remainingDelta);

            if (!step.SwingCompleted)
                break;

            completedSwingCount++;
            remainingDelta = step.UnusedDeltaTime;
            if (!isHeld)
                break;

            StartSwing(effectiveAttackRate);
        }
    }

    public void ResetLoopState()
    {
        attackClock.Cancel();
        completedSwingCount = 0;
        startedSwingCount = 0;
    }

    private void StartSwing(float effectiveAttackRate)
    {
        attackClock.Start(effectiveAttackRate, Attack01);
        startedSwingCount++;
    }

    private static float NormalizeDelta(float deltaTime)
    {
        if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime <= 0f)
            return 0f;
        return deltaTime;
    }
}
