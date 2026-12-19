using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.UnitBrains.Pathfinding;
using Model;
using Model.Runtime.Projectiles;
using UnityEngine;

namespace UnitBrains.Player
{
    public class DefaultPlayerUnitBrain : BaseUnitBrain
    {
        protected PlayerUnitsCoordinator Coordinator => PlayerUnitsCoordinator.Instance;

        private static readonly Vector2Int[] SpreadOffsets = new[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
            new Vector2Int(1, 1),
            new Vector2Int(-1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, -1),
            new Vector2Int(2, 0),
            new Vector2Int(-2, 0),
            new Vector2Int(0, 2),
            new Vector2Int(0, -2),
        };

        protected float DistanceToOwnBase(Vector2Int fromPos) =>
            Vector2Int.Distance(fromPos, runtimeModel.RoMap.Bases[RuntimeModel.PlayerId]);

        protected void SortByDistanceToOwnBase(List<Vector2Int> list)
        {
            list.Sort(CompareByDistanceToOwnBase);
        }

        private int CompareByDistanceToOwnBase(Vector2Int a, Vector2Int b)
        {
            var distanceA = DistanceToOwnBase(a);
            var distanceB = DistanceToOwnBase(b);
            return distanceA.CompareTo(distanceB);
        }

        protected bool IsPointWithinAttackMultiplier(Vector2Int point, float multiplier)
        {
            var maxRange = unit.Config.AttackRange * multiplier;
            var diff = point - unit.Pos;
            return diff.sqrMagnitude <= maxRange * maxRange;
        }

        protected bool IsRecommendedTargetInRange(float multiplier = 2f)
        {
            var coordinator = Coordinator;
            if (!coordinator.HasRecommendation)
                return false;

            return IsPointWithinAttackMultiplier(coordinator.RecommendedTarget, multiplier);
        }

        public override Vector2Int GetNextStep()
        {
            var coordinator = Coordinator;
            if (coordinator.HasRecommendation)
            {
                var personalPoint = GetPersonalPoint(coordinator.RecommendedPoint);
                return GetNextStepTowardsPoint(personalPoint);
            }

            return base.GetNextStep();
        }

        protected override List<Vector2Int> SelectTargets()
        {
            var coordinator = Coordinator;
            if (coordinator.HasRecommendation && IsRecommendedTargetInRange(2f))
            {
                return new List<Vector2Int> { coordinator.RecommendedTarget };
            }

            return base.SelectTargets();
        }

        protected Vector2Int GetNextStepTowardsPoint(Vector2Int point)
        {
            if (unit.Pos == point)
                return unit.Pos;

            bool needNewPath = _activePath == null ||
                               _activePath.EndPoint != point ||
                               !_activePath.GetPath().Contains(unit.Pos);

            if (!needNewPath)
            {
                var nextStep = _activePath.GetNextStepFrom(unit.Pos);
                if (nextStep != unit.Pos &&
                    runtimeModel.RoUnits.Any(u => u.Pos == nextStep && u != unit))
                {
                    needNewPath = true;
                }
                else
                {
                    return nextStep;
                }
            }

            _activePath = new AStarUnitPath(runtimeModel, unit.Pos, point);
            return _activePath.GetNextStepFrom(unit.Pos);
        }

        protected Vector2Int GetPersonalPoint(Vector2Int basePoint)
        {
            var offset = SpreadOffsets[BrainId % SpreadOffsets.Length];
            var candidate = basePoint + offset;

            if (IsTerrainWalkable(candidate))
                return candidate;

            if (IsTerrainWalkable(basePoint))
                return basePoint;

            return FindNearestWalkable(basePoint);
        }

        protected bool IsTerrainWalkable(Vector2Int pos) => !runtimeModel.RoMap[pos];

        protected Vector2Int FindNearestWalkable(Vector2Int around)
        {
            var map = runtimeModel.RoMap;
            for (int radius = 1; radius <= 5; radius++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        if (Mathf.Abs(dx) != radius && Mathf.Abs(dy) != radius)
                            continue;

                        var candidate = around + new Vector2Int(dx, dy);
                        if (!map[candidate])
                            return candidate;
                    }
                }
            }

            return around;
        }
    }
}