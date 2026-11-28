using System.Collections;
using System.Collections.Generic;
using Model;
using Model.Runtime.ReadOnly;
using UnityEngine;
using Utilities;
using System.Linq;

namespace UnitBrains.Player
{
    public class PlayerUnitCoordinator
    {
        public static PlayerUnitCoordinator Instance {get; private set;}
        
        public IReadOnlyUnit RecommendTarget {get; private set;}
        public Vector2Int RecommendTargetPosition {get; private set;}
        IReadOnlyRuntimeModel _runtimeModel;
        TimeUtil _timeUtil;
        
        float _updateTimeInterval = 0.5f;
        float _timer;
        
        public PlayerUnitCoordinator(IReadOnlyRuntimeModel runtimeModel, TimeUtil timeUtil)
        {
            Instance = this;
            _runtimeModel = runtimeModel;
            _timeUtil = timeUtil;
            UpdateRecommendations();
            _timeUtil.AddUpdateAction(OnUpdate);
        }

        private IReadOnlyUnit GetRecommendedTarget()
        {
            List<IReadOnlyUnit> enemyList = GetEnemiesOnOurHalf();
            Vector2Int ownBase = _runtimeModel.RoMap.Bases[RuntimeModel.PlayerId];
            if (enemyList.Count == 0)
                return _runtimeModel.RoUnits.Where(unit => !unit.Config.IsPlayerUnit).OrderBy(unit => unit.Health).FirstOrDefault();
            return enemyList.OrderBy(unit => Vector2Int.Distance(unit.Pos, ownBase)).FirstOrDefault();
        }

        List<IReadOnlyUnit> GetEnemiesOnOurHalf()
        {
            int middleY = _runtimeModel.RoMap.Height / 2;
            int ownBaseY = _runtimeModel.RoMap.Bases[RuntimeModel.PlayerId].y;
            bool playerBaseIsUpper = ownBaseY > middleY;
            return _runtimeModel.RoUnits.Where(unit => !unit.Config.IsPlayerUnit && (playerBaseIsUpper ? unit.Pos.y > middleY : unit.Pos.y < middleY)).ToList();
        }
        
        private void UpdateRecommendations()
        {
            RecommendTarget = GetRecommendedTarget();
            RecommendTargetPosition = GetRecommendedPosition();
        }

        private void OnUpdate(float deltaTime)
        {
            _timer += deltaTime;
            if (_timer >= _updateTimeInterval)
            {
                UpdateRecommendations();
                _timer = 0;
            }
        }
        
        private Vector2Int GetRecommendedPosition()
        {
            Vector2Int ownBase = _runtimeModel.RoMap.Bases[RuntimeModel.PlayerId];

            if (GetEnemiesOnOurHalf().Count > 0)
            {
                int middleY = _runtimeModel.RoMap.Height / 2;
                return ownBase.y > middleY ? ownBase + Vector2Int.down : ownBase + Vector2Int.up;
            }
            
            var closestEnemy = GetClosestEnemyToOwnBase();
            Vector2Int targetPosition = closestEnemy != null ? closestEnemy.Pos : _runtimeModel.RoMap.Bases[RuntimeModel.BotPlayerId];
            var playerUnit = _runtimeModel.RoUnits.FirstOrDefault(unit => unit.Config.IsPlayerUnit);

            if (playerUnit == null)
                return ownBase;

            float attackRange = playerUnit.Config.AttackRange;
            Vector2 direction = (Vector2)(ownBase - targetPosition);
            direction.Normalize();
            Vector2 position = (Vector2)targetPosition + direction * attackRange;

            return Vector2Int.RoundToInt(position);
        }
        
        private IReadOnlyUnit GetClosestEnemyToOwnBase()
        {
            Vector2Int ownBase = _runtimeModel.RoMap.Bases[RuntimeModel.PlayerId];
            return _runtimeModel.RoUnits.Where(unit => !unit.Config.IsPlayerUnit).OrderBy(unit => Vector2Int.Distance(unit.Pos, ownBase)).FirstOrDefault();
        }
    }
}

