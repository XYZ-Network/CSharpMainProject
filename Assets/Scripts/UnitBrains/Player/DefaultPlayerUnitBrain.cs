using System.Collections.Generic;
using Model;
using Model.Runtime.Projectiles;
using UnityEngine;

namespace UnitBrains.Player
{
    public class DefaultPlayerUnitBrain : BaseUnitBrain
    {
        protected PlayerUnitCoordinator Coordinator => PlayerUnitCoordinator.Instance;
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
        
        protected bool TryGetRecommendTarget(out Vector2Int targetPosition)
        {
            targetPosition = Vector2Int.zero;
            var target = PlayerUnitCoordinator.Instance?.RecommendTarget;

            if (target == null)
                return false;

            float maxDistance = unit.Config.AttackRange * 2f;

            if (Vector2Int.Distance(unit.Pos, target.Pos) > maxDistance)
                return false;

            targetPosition = target.Pos;
            return true;
        }
        protected override List<Vector2Int> SelectTargets()
        {
            if (TryGetRecommendTarget(out Vector2Int targetPosition))
                return new List<Vector2Int> { targetPosition };

            return base.SelectTargets();
        }
        
        public override Vector2Int GetNextStep()
        {
            if (HasTargetsInRange())
                return unit.Pos;

            if (Coordinator == null)
                return base.GetNextStep();

            var path = new SmartPath(runtimeModel,unit.Pos,Coordinator.RecommendTargetPosition);
            return path.GetNextStepFrom(unit.Pos);
        }
    }
}