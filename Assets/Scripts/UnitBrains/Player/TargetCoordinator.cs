using Model;
using Model.Runtime;
using Model.Runtime.Projectiles;
using Model.Runtime.ReadOnly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Utilities;

namespace UnitBrains.Player
{
    public sealed class TargetCoordinator //запрещаем наследоваться, чтобы не было несколько экземпляров класса
    {
        private static TargetCoordinator _instance;
        public Vector2Int RecommendedPoint { get; private set; }
        private readonly IReadOnlyRuntimeModel _runtimeModel;
        private readonly TimeUtil _timeUtil;
        public IReadOnlyUnit RecommendedUnit { get; private set; }
        public static TargetCoordinator Instance //свойство доступно только для чтения и instance созадётся только при использование
        { 
            get 
            {
                if (_instance == null)
                {
                    _instance = new TargetCoordinator();
                }
                return _instance; 
            } 
        }

        private TargetCoordinator() // объект создаётся только внутри класса
        {
            _runtimeModel = ServiceLocator.Get<IReadOnlyRuntimeModel>();
            _timeUtil = ServiceLocator.Get<TimeUtil>();
            _timeUtil.AddFixedUpdateAction(UpdateRecommendations);
            UpdateRecommendations(0f);
        }

        private bool IsCloseToOurBase (Vector2Int position)
        {
            float distanceToPlayerBase = Vector2Int.Distance(position, _runtimeModel.RoMap.Bases[RuntimeModel.PlayerId]);
            float distanceToEnemyBase = Vector2Int.Distance(position, _runtimeModel.RoMap.Bases[RuntimeModel.BotPlayerId]);

            return distanceToPlayerBase < distanceToEnemyBase;
        }

        private List<IReadOnlyUnit> GetOurSideBotUnit()
        {
            return _runtimeModel.RoBotUnits
                .Where(u => IsCloseToOurBase(u.Pos))
                .ToList();
        }

        private IReadOnlyUnit GetClosestBotUnit(IEnumerable<IReadOnlyUnit> botUnits)
        {
            if (botUnits == null)
            {
                return null;
            }
            IReadOnlyUnit closest = null;
            float closestDistance = float.MaxValue;
            foreach (var unit in botUnits)
            {
                float distance = Vector2Int.Distance(unit.Pos, _runtimeModel.RoMap.Bases[RuntimeModel.PlayerId]);
                if (distance < closestDistance)
                {
                    closest = unit;
                    closestDistance = distance;
                }
            }
            return closest;
        }

        private IReadOnlyUnit GetLessHealthBotUnit(IEnumerable<IReadOnlyUnit> botUnits)
        {
            if (botUnits == null)
            {
                return null;
            }
            IReadOnlyUnit lessHealthUnit = null;
            int leastHealth = int.MaxValue;
            foreach (var unit in botUnits)
            {
                int lessHealth = unit.Health;
                if (lessHealth <= leastHealth)
                {
                    lessHealthUnit = unit;
                    leastHealth = lessHealth;
                }
            }
            return lessHealthUnit;
        }

        private void UpdateRecommendations(float deltaTime) 
        {
            List<IReadOnlyUnit> enemiesOnOurSide = GetOurSideBotUnit();

            if(enemiesOnOurSide.Count > 0)
            {
                RecommendedUnit = GetClosestBotUnit(enemiesOnOurSide);
                RecommendedPoint = NextToPlayerBase();
            }
            else
            {
                RecommendedUnit = GetLessHealthBotUnit(_runtimeModel.RoBotUnits);

                IReadOnlyUnit closest = GetClosestBotUnit(_runtimeModel.RoBotUnits);
                if(closest != null)
                {
                    RecommendedPoint = GetFiringPoint(closest);
                }
                else
                {
                    RecommendedPoint = _runtimeModel.RoMap.Bases[RuntimeModel.BotPlayerId];
                }
            }
        }

        private Vector2Int NextToPlayerBase()
        {
            Vector2Int point = _runtimeModel.RoMap.Bases[RuntimeModel.PlayerId];
            while (_runtimeModel.RoMap[point])
            {
                point += Vector2Int.up;
            }
            return point;
        }

        private float GetSmallestFiringRange()
        {
            IEnumerable<IReadOnlyUnit> units = _runtimeModel.RoPlayerUnits;
            if (!units.Any())
            {
                return 0f;
            }
            return units.Min(unit => unit.Config.AttackRange);
        }

        private Vector2Int GetFiringPoint(IReadOnlyUnit enemy)
        {
            Vector2Int ourBase = _runtimeModel.RoMap.Bases[RuntimeModel.PlayerId];

            Vector2 offset = ourBase - enemy.Pos;
            Vector2 direction = offset.normalized;

            float distance = Mathf.Max(GetSmallestFiringRange() - 1f, 0f);
            Vector2Int point = Vector2Int.RoundToInt(enemy.Pos + direction * distance);

            while (_runtimeModel.RoMap[point] && distance > 0f)
            {
                distance = Mathf.Max(distance - 1f, 0f);
                point = Vector2Int.RoundToInt(enemy.Pos + direction * distance);
            }
            return point;
        }
    }
}
