using System.Collections.Generic;
using System.Linq;
using Model;
using Model.Runtime.ReadOnly;
using UnityEngine;
using Utilities;

namespace UnitBrains.Player
{
    public class PlayerUnitsCoordinator
    {
        private static PlayerUnitsCoordinator _instance;

        public static PlayerUnitsCoordinator Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new PlayerUnitsCoordinator();
                return _instance;
            }
        }

        private readonly IReadOnlyRuntimeModel _runtimeModel;
        private readonly TimeUtil _timeUtil;

        private bool _hasRecommendation;
        private Vector2Int _recommendedTarget;
        private Vector2Int _recommendedPoint;

        public bool HasRecommendation => _hasRecommendation;
        public Vector2Int RecommendedTarget => _recommendedTarget;
        public Vector2Int RecommendedPoint => _recommendedPoint;

        private const float ShotDistance = 3.5f;

        private PlayerUnitsCoordinator()
        {
            _runtimeModel = ServiceLocator.Get<IReadOnlyRuntimeModel>();
            _timeUtil = ServiceLocator.Get<TimeUtil>();

            _timeUtil.AddFixedUpdateAction(OnFixedUpdate);
            UpdateRecommendations();
        }

        private void OnFixedUpdate(float deltaTime)
        {
            if (_runtimeModel.Stage != RuntimeModel.GameStage.Simulation)
                return;

            UpdateRecommendations();
        }

        public void UpdateRecommendations()
        {
            _hasRecommendation = false;

            var enemies = _runtimeModel.RoBotUnits.ToList();
            if (enemies.Count == 0)
                return;

            var map = _runtimeModel.RoMap;
            var ourBase = map.Bases[RuntimeModel.PlayerId];
            var enemyBase = map.Bases[RuntimeModel.BotPlayerId];
            var midY = (ourBase.y + enemyBase.y) / 2;
            var ourHalfIsBottom = ourBase.y < enemyBase.y;

            var enemiesOnOurHalf = enemies
                .Where(e => ourHalfIsBottom ? e.Pos.y < midY : e.Pos.y > midY)
                .ToList();

            if (enemiesOnOurHalf.Count > 0)
            {
                var target = enemiesOnOurHalf
                    .OrderBy(e => Vector2Int.Distance(e.Pos, ourBase))
                    .First();

                _recommendedTarget = target.Pos;
                _recommendedPoint = FindPointInFrontOfBase(ourBase);
                _hasRecommendation = true;
            }
            else
            {
                var target = enemies
                    .OrderBy(e => e.Health)
                    .First();

                var nearestEnemy = enemies
                    .OrderBy(e => Vector2Int.Distance(e.Pos, ourBase))
                    .First();

                _recommendedTarget = target.Pos;
                _recommendedPoint = FindPointAtShotDistanceFrom(nearestEnemy.Pos, ourBase);
                _hasRecommendation = true;
            }
        }

        private Vector2Int FindPointInFrontOfBase(Vector2Int basePos)
        {
            var map = _runtimeModel.RoMap;
            var enemyBase = map.Bases[RuntimeModel.BotPlayerId];
            var dir = new Vector2Int(0, enemyBase.y >= basePos.y ? 1 : -1);

            var preferred = basePos + dir * 2;
            var near = FindWalkableNear(preferred, 3);
            if (near.HasValue)
                return near.Value;

            for (int distance = 1; distance < Mathf.Max(map.Width, map.Height); distance++)
            {
                var candidate = basePos + dir * distance;
                if (!map[candidate])
                    return candidate;
            }

            return basePos + dir;
        }

        private Vector2Int FindPointAtShotDistanceFrom(Vector2Int enemyPos, Vector2Int ourBase)
        {
            var map = _runtimeModel.RoMap;
            var toBase = ((Vector2)(ourBase - enemyPos)).normalized;
            var desired = (Vector2)enemyPos + toBase * ShotDistance;

            var radius = Mathf.CeilToInt(ShotDistance);
            Vector2Int? best = null;
            var bestScore = float.MaxValue;

            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    var candidate = enemyPos + new Vector2Int(dx, dy);
                    if (map[candidate])
                        continue;

                    var distToEnemy = Vector2.Distance((Vector2)candidate, (Vector2)enemyPos);
                    if (distToEnemy > ShotDistance)
                        continue;

                    var score = Vector2.Distance((Vector2)candidate, desired);
                    if (score < bestScore)
                    {
                        bestScore = score;
                        best = candidate;
                    }
                }
            }

            if (best.HasValue)
                return best.Value;

            var rounded = new Vector2Int(
                Mathf.RoundToInt(desired.x),
                Mathf.RoundToInt(desired.y));

            return FindWalkableNear(rounded, radius) ?? rounded;
        }

        private Vector2Int? FindWalkableNear(Vector2Int around, int maxRadius)
        {
            var map = _runtimeModel.RoMap;
            Vector2Int? best = null;
            var bestDist = float.MaxValue;

            for (int dx = -maxRadius; dx <= maxRadius; dx++)
            {
                for (int dy = -maxRadius; dy <= maxRadius; dy++)
                {
                    var candidate = around + new Vector2Int(dx, dy);
                    if (map[candidate])
                        continue;

                    var dist = (candidate - around).sqrMagnitude;
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        best = candidate;
                    }
                }
            }

            return best;
        }
    }
}