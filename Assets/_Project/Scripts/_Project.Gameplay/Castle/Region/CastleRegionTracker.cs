using System;
using System.Collections.Generic;
using UnityEngine;

namespace Castlebound.Gameplay.AI
{
    /// <summary>
    /// Tracks actors overlapping the castle floor trigger.
    /// </summary>
    public class CastleRegionTracker : MonoBehaviour
    {
        public static CastleRegionTracker Instance { get; private set; }
        public static event Action<CastleRegionTracker> InstanceChanged;

        public event Action OnPlayerEntered;
        public event Action OnPlayerExited;
        public event Action<EnemyController2D> OnEnemyEntered;
        public event Action<EnemyController2D> OnEnemyExited;

        private readonly HashSet<EnemyController2D> _enemiesInside = new HashSet<EnemyController2D>();

        public bool PlayerInside { get; private set; }

        private void Awake() => Register();

        private void Register()
        {
            if (Instance == this)
                return;

            if (Instance != null)
            {
                Debug.LogWarning("Multiple CastleRegionTracker instances found. Using the first one.");
                return;
            }

            Instance = this;
            InstanceChanged?.Invoke(this);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
                InstanceChanged?.Invoke(null);
            }
        }

        private void OnTriggerEnter2D(Collider2D col) => UpdateContact(col, true);
        private void OnTriggerExit2D(Collider2D col) => UpdateContact(col, false);

        private void UpdateContact(Collider2D col, bool inside)
        {
            if (Instance != this)
                return;

            if (col.CompareTag("Player"))
                SetPlayerInside(inside);

            if (col.TryGetComponent(out EnemyController2D enemy))
                SetEnemyInside(enemy, inside);
        }

        private void SetPlayerInside(bool inside)
        {
            if (PlayerInside == inside)
                return;

            PlayerInside = inside;
            if (inside)
                OnPlayerEntered?.Invoke();
            else
                OnPlayerExited?.Invoke();
        }

        private bool SetEnemyInside(EnemyController2D enemy, bool inside)
        {
            bool changed = inside ? _enemiesInside.Add(enemy) : _enemiesInside.Remove(enemy);
            if (!changed)
                return false;

            if (inside)
                OnEnemyEntered?.Invoke(enemy);
            else
                OnEnemyExited?.Invoke(enemy);
            return true;
        }

        public bool EnemyInside(EnemyController2D enemy)
        {
            return _enemiesInside.Contains(enemy);
        }

        public bool ContainsPosition(Vector2 position)
        {
            var regionCollider = GetComponent<Collider2D>();
            return regionCollider != null && regionCollider.enabled && regionCollider.OverlapPoint(position);
        }

        public bool ReconcileEnemyOutsideAfterBarrierRepair(EnemyController2D enemy)
        {
            return Instance == this && enemy != null && SetEnemyInside(enemy, false);
        }

#if UNITY_EDITOR
        public void Debug_ForceInstanceForTests() => Register();

        public void Debug_SetPlayerInsideForTests(bool inside)
        {
            if (!Application.isPlaying || Instance == this)
                SetPlayerInside(inside);
        }

        public void Debug_SetEnemyInsideForTests(EnemyController2D enemy, bool inside)
        {
            if (enemy != null && (!Application.isPlaying || Instance == this))
                SetEnemyInside(enemy, inside);
        }
#endif
    }
}
