using Model;
using Model.Runtime.Projectiles;
using System.Collections.Generic;
using System.Linq;
using UnitBrains.Pathfinding;
using UnityEngine;
using Utilities;

namespace UnitBrains.Player
{
    public class SecondUnitBrain : DefaultPlayerUnitBrain
    {
        public override string TargetUnitName => "Cobra Commando";
        private const float OverheatTemperature = 3f;
        private const float OverheatCooldown = 2f;
        private float _temperature = 0f;
        private float _cooldownTime = 0f;
        private bool _overheated;

        
        private static int _unitCounter = 0;

        private const int MaxPriority = 3;
        private int _unitId;
        private List<Vector2Int> _targetsOutOfRange = new List<Vector2Int>();

        
        public SecondUnitBrain()
        {
            
            _unitId = _unitCounter;
            _unitCounter++;

            
            Debug.Log($"Мой юнт с ID: {_unitId}");
        }

        protected override void GenerateProjectiles(Vector2Int forTarget, List<BaseProjectile> intoList)
        {
            float overheatTemperature = OverheatTemperature;
            float currentTemperature = GetTemperature();

            if (currentTemperature >= overheatTemperature)
            {
                return;
            }

            int projectileCount = (int)currentTemperature + 1;

            for (int i = 0; i < projectileCount; i++)
            {
                var projectile = CreateProjectile(forTarget);
                AddProjectileToList(projectile, intoList);
            }

            IncreaseTemperature();
        }

        protected override List<Vector2Int> SelectTargets()
        {
            List<Vector2Int> result = new List<Vector2Int>();
            _targetsOutOfRange.Clear();

            
            List<Vector2Int> enemies = new List<Vector2Int>();

            
            foreach (var target in GetAllTargets())
            {
                if (runtimeModel.RoUnits.Any(u => u.Pos == target)) 
                {
                    enemies.Add(target);
                }
            }

            
            if (enemies.Count == 0)
            {
                int myId = (int)RuntimeModel.PlayerId;
                int enemyId = myId == 0 ? 1 : 0;
                Vector2Int enemyBase = runtimeModel.RoMap.Bases[enemyId];

                if (IsTargetInRange(enemyBase))
                {
                    result.Add(enemyBase);
                }
                else
                {
                    _targetsOutOfRange.Add(enemyBase);
                }
                return result;
            }

            
            SortByDistanceToOwnBase(enemies);

            int targetIndex = _unitId % MaxPriority;

            
            if (targetIndex >= enemies.Count)
            {
                targetIndex = enemies.Count - 1;
            }

            Vector2Int bestTarget = enemies[targetIndex];

            
            if (IsTargetInRange(bestTarget))
            {
                result.Add(bestTarget);
            }
            else
            {
                _targetsOutOfRange.Add(bestTarget);
            }

            return result;
        }

        public override Vector2Int GetNextStep()
        {
            if (_targetsOutOfRange.Count > 0)
            {
                Vector2Int target = _targetsOutOfRange[0];

                if (IsTargetInRange(target))
                {
                    return unit.Pos;
                }

                return unit.Pos.CalcNextStepTowards(target);
            }

            return base.GetNextStep();
        }

        public override void Update(float deltaTime, float time)
        {
            if (_overheated)
            {
                _cooldownTime += Time.deltaTime;
                float t = _cooldownTime / (OverheatCooldown / 10);
                _temperature = Mathf.Lerp(OverheatTemperature, 0, t);
                if (t >= 1)
                {
                    _cooldownTime = 0;
                    _overheated = false;
                }
            }
        }

        private int GetTemperature()
        {
            if (_overheated) return (int)OverheatTemperature;
            else return (int)_temperature;
        }

        private void IncreaseTemperature()
        {
            _temperature += 1f;
            if (_temperature >= OverheatTemperature) _overheated = true;
        }
    }
}