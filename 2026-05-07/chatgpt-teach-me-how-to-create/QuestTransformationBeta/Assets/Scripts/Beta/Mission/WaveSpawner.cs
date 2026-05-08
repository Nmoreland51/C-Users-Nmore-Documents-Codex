// Attach this to mission spawner objects; MissionManager starts and monitors the waves.
using System;
using System.Collections;
using System.Collections.Generic;
using TransformationPrototype.Beta.Enemies;
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Beta.Mission
{
    public class WaveSpawner : MonoBehaviour
    {
        [Serializable]
        public class WaveDefinition
        {
            public string WaveName = "Wave";
            public int FlyingDrones = 2;
            public int ShieldBots = 0;
            public int HeavyBots = 0;
        }

        [Header("Prefabs")]
        public EnemyController FlyingDronePrefab;
        public EnemyController ShieldBotPrefab;
        public EnemyController HeavyBotPrefab;
        public GameObject EnemyProjectilePrefab;

        [Header("Spawn")]
        public Transform PlayerTarget;
        public Transform[] SpawnPoints;
        public WaveDefinition[] Waves;
        public float DelayBetweenWaves = 1.5f;

        public event Action<int, int> WaveChanged;
        public event Action SequenceCompleted;

        public int CurrentWaveIndex { get; private set; } = -1;
        public int AliveCount => _aliveEnemies.Count;

        private readonly List<EnemyController> _aliveEnemies = new List<EnemyController>();
        private Coroutine _sequenceRoutine;

        public void Begin()
        {
            Stop();
            _sequenceRoutine = StartCoroutine(SequenceRoutine());
        }

        public void Stop()
        {
            if (_sequenceRoutine != null)
            {
                StopCoroutine(_sequenceRoutine);
                _sequenceRoutine = null;
            }

            for (int i = _aliveEnemies.Count - 1; i >= 0; i--)
            {
                if (_aliveEnemies[i] != null)
                {
                    Destroy(_aliveEnemies[i].gameObject);
                }
            }

            _aliveEnemies.Clear();
            CurrentWaveIndex = -1;
        }

        private IEnumerator SequenceRoutine()
        {
            if (Waves == null || Waves.Length == 0)
            {
                SequenceCompleted?.Invoke();
                yield break;
            }

            for (int i = 0; i < Waves.Length; i++)
            {
                CurrentWaveIndex = i;
                SpawnWave(Waves[i]);
                WaveChanged?.Invoke(i + 1, Waves.Length);

                yield return new WaitUntil(() => _aliveEnemies.Count == 0);
                yield return new WaitForSeconds(DelayBetweenWaves);
            }

            CurrentWaveIndex = Waves.Length;
            _sequenceRoutine = null;
            SequenceCompleted?.Invoke();
        }

        private void SpawnWave(WaveDefinition wave)
        {
            SpawnEnemies(FlyingDronePrefab, wave.FlyingDrones);
            SpawnEnemies(ShieldBotPrefab, wave.ShieldBots);
            SpawnEnemies(HeavyBotPrefab, wave.HeavyBots);
        }

        private void SpawnEnemies(EnemyController prefab, int count)
        {
            if (prefab == null || count <= 0)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Transform spawnPoint = GetSpawnPoint(i);
                EnemyController enemy = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
                enemy.Configure(PlayerTarget, EnemyProjectilePrefab);
                enemy.Defeated += HandleEnemyDefeated;

                Damageable damageable = enemy.GetComponent<Damageable>();
                if (damageable != null)
                {
                    damageable.Died += HandleDamageableDied;
                }

                _aliveEnemies.Add(enemy);
            }
        }

        private Transform GetSpawnPoint(int offset)
        {
            if (SpawnPoints != null && SpawnPoints.Length > 0)
            {
                return SpawnPoints[(CurrentWaveIndex + offset + SpawnPoints.Length) % SpawnPoints.Length];
            }

            return transform;
        }

        private void HandleEnemyDefeated(EnemyController enemy)
        {
            RemoveEnemy(enemy);
        }

        private void HandleDamageableDied(Damageable damageable)
        {
            EnemyController enemy = damageable.GetComponent<EnemyController>();
            RemoveEnemy(enemy);
        }

        private void RemoveEnemy(EnemyController enemy)
        {
            if (enemy == null)
            {
                return;
            }

            enemy.Defeated -= HandleEnemyDefeated;
            _aliveEnemies.Remove(enemy);
        }
    }
}
