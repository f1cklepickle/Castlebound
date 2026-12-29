using UnityEngine;

namespace Castlebound.Gameplay.AI
{
    [RequireComponent(typeof(EnemyController2D))]
    public class EnemyRegionState : MonoBehaviour
    {
        public bool EnemyInside => enemyInside;
        public bool PlayerInside => playerInside;

        bool enemyInside;
        bool playerInside;
        EnemyController2D controller;
        CastleRegionTracker region;
        static bool missingRegionWarningLogged;

        void OnEnable()
        {
            CastleRegionTracker.InstanceChanged += BindRegion;
            BindCurrentRegion();
        }

        void BindCurrentRegion()
        {
            controller = GetComponent<EnemyController2D>();
            var current = CastleRegionTracker.Instance;
            if (current == null && !missingRegionWarningLogged)
            {
                Debug.LogWarning("[EnemyRegionState] CastleRegionTracker.Instance is missing; treating enemy/player as outside.", this);
                missingRegionWarningLogged = true;
            }
            BindRegion(current);
        }

        void OnDisable()
        {
            CastleRegionTracker.InstanceChanged -= BindRegion;
            UnbindRegion();
        }

        void BindRegion(CastleRegionTracker tracker)
        {
            UnbindRegion();
            region = tracker;
            if (region != null)
            {
                region.OnEnemyEntered += HandleEnemyEntered;
                region.OnEnemyExited += HandleEnemyExited;
                region.OnPlayerEntered += HandlePlayerEntered;
                region.OnPlayerExited += HandlePlayerExited;
            }

            UpdateMembership(region != null && region.EnemyInside(controller),
                region != null && region.PlayerInside);
        }

        void UnbindRegion()
        {
            if (region != null)
            {
                region.OnEnemyEntered -= HandleEnemyEntered;
                region.OnEnemyExited -= HandleEnemyExited;
                region.OnPlayerEntered -= HandlePlayerEntered;
                region.OnPlayerExited -= HandlePlayerExited;
            }
            region = null;
        }

        void UpdateMembership(bool inside, bool playerIsInside)
        {
            if (enemyInside == inside && playerInside == playerIsInside)
                return;

            enemyInside = inside;
            playerInside = playerIsInside;
            controller.RequestTargetRefresh();
        }

        void HandleEnemyEntered(EnemyController2D enemy)
        {
            if (enemy == controller)
                UpdateMembership(true, playerInside);
        }

        void HandleEnemyExited(EnemyController2D enemy)
        {
            if (enemy == controller)
                UpdateMembership(false, playerInside);
        }

        void HandlePlayerEntered() => UpdateMembership(enemyInside, true);
        void HandlePlayerExited() => UpdateMembership(enemyInside, false);

#if UNITY_EDITOR
        public static void Debug_ResetMissingRegionWarning()
        {
            missingRegionWarningLogged = false;
        }

        public void Debug_EnsureBound() => BindCurrentRegion();
#endif
    }
}
