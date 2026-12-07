using UnityEngine;
using Castlebound.Gameplay.AI;

// Stateless composition only. Existing components retain all state, tuning and movement application.
public static class EnemyMovementDecision
{
    public static void Compute(
        EnemyController2D owner,
        EnemyLocomotion locomotion,
        EnemyEngagement engagement,
        EnemyNavigationChase navigationChase,
        EnemyApproachSpread approachSpread,
        EnemySurroundEligibility surroundEligibility,
        Vector2 pos,
        Transform steerTarget,
        Transform target,
        Transform barrier,
        Transform player,
        float surfaceDistance,
        float reseatBias,
        float speed,
        float orbitBase,
        float maxTangent,
        int outrunFrames,
        float epsilonDist,
        float gapCW,
        float gapCCW,
        Vector2 approachSeparation,
        Vector2 chaseSoftSeparation,
        bool hasApproachNeighbors,
        Vector2 approachSpreadBias,
        int surroundParticipantCount,
        float dt,
        out Vector2 radial,
        out Vector2 tangent,
        out bool bypassing,
        out Vector2 approachPoint)
    {
        locomotion.ComputeBaseMovement(
            pos,
            steerTarget,
            barrier,
            surfaceDistance,
            engagement.EngagementDistance,
            engagement.ReleaseMargin,
            reseatBias,
            speed,
            orbitBase,
            maxTangent,
            outrunFrames,
            epsilonDist,
            gapCW,
            gapCCW,
            out radial,
            out tangent);

        if (!CanUsePredictiveChase(owner, player, locomotion) &&
            locomotion.CurrentState == EnemyController2D.State.CHASE &&
            !locomotion.IsChaseRequested &&
            owner.CurrentTargetType == EnemyTargetType.Player &&
            approachSpread != null &&
            surroundEligibility != null &&
            surroundEligibility.IsEligibleFor(player))
        {
            Vector2 toPlayer = player != null ? (Vector2)player.position - pos : Vector2.zero;
            float distanceToPlayer = toPlayer.magnitude;
            Vector2 directionToPlayer = distanceToPlayer > 0f ? toPlayer / distanceToPlayer : Vector2.zero;
            approachSpread.Compute(
                radial,
                directionToPlayer,
                locomotion.HoldMovementPolicySource == null ? chaseSoftSeparation : approachSeparation,
                hasApproachNeighbors,
                approachSpreadBias,
                surfaceDistance,
                engagement.EngagementDistance,
                gapCW,
                gapCCW,
                surroundParticipantCount > 1,
                speed,
                out radial,
                out tangent,
                meleePlayerChase: locomotion.HoldMovementPolicySource == null);
        }

        if (locomotion.IsChaseRequested && steerTarget != null)
        {
            Vector2 toTarget = (Vector2)steerTarget.position - pos;
            radial = toTarget.sqrMagnitude > 0f ? toTarget.normalized * speed : Vector2.zero;
            tangent = Vector2.zero;
            locomotion.SetMovementState(EnemyController2D.State.CHASE);
        }

        locomotion.ApplyHoldMovementPolicy(
            pos,
            target,
            approachSeparation,
            hasApproachNeighbors,
            approachSpreadBias,
            speed,
            ref radial,
            ref tangent);

        bypassing = false;
        approachPoint = pos;
        if (navigationChase != null && navigationChase.Apply(speed, dt, ref radial, ref tangent))
        {
            // The adapter composes navigation and existing avoidance; combat state is already resolved above.
        }
        else if (CanUsePredictiveChase(owner, player, locomotion))
        {
            ApplyPredictiveChase(owner, player, locomotion, speed, ref radial, ref tangent);
        }
        else
        {
            locomotion.ResetPredictiveChase();
            bypassing = locomotion.TryApplyChaseApproachTarget(owner, player,
                surroundEligibility != null && surroundEligibility.IsEligibleFor(player),
                approachSpreadBias, surfaceDistance, engagement.EngagementDistance, speed, dt,
                ref radial, ref tangent, out approachPoint);
        }
    }

    public static bool CanUsePredictiveChase(
        EnemyController2D owner, Transform player, EnemyLocomotion locomotion)
    {
        return EnemyPredictiveChase.IsEligible(owner, player, locomotion);
    }

    public static void ApplyPredictiveChase(
        EnemyController2D owner, Transform player, EnemyLocomotion locomotion, float speed,
        ref Vector2 radial, ref Vector2 tangent)
    {
        // Recheck here, as the previous locomotion API did; do not reuse an earlier tick result.
        if (!CanUsePredictiveChase(owner, player, locomotion))
        {
            locomotion.ResetPredictiveChase();
            return;
        }
        locomotion.ResetChaseApproachTarget();
        radial = locomotion.ComputePredictiveChaseVelocity(owner, player, speed);
        tangent = Vector2.zero;
    }
}
