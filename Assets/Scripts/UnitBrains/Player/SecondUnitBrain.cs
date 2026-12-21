using Model;
using Model.Runtime;
using Model.Runtime.Projectiles;
using System.Collections.Generic;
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

        private static int _counter = 0;
        private int _unitNumber = _counter++;
        private const int MaxTargets = 3;

        private List<Vector2Int> _unreachableTargets = new List<Vector2Int>();

        protected override void GenerateProjectiles(Vector2Int forTarget, List<BaseProjectile> intoList)
        {
            float overheatTemperature = OverheatTemperature;
            float temperature = GetTemperature();

            if (temperature >= overheatTemperature)
            {
                return;
            }

            for (int i = 0; i < temperature; i++)
            {
                var projectile = CreateProjectile(forTarget);
                AddProjectileToList(projectile, intoList);
            }

            IncreaseTemperature();
        }

        public override Vector2Int GetNextStep()
        {
            var result = unit.Pos;

            if (_unreachableTargets.Count == 0)
            {
                return result;
            }

            var target = _unreachableTargets[0];

            if (IsTargetInRange(target))
            {
                return result;
            }

            return result.CalcNextStepTowards(target);
        }

        protected override List<Vector2Int> SelectTargets()
        {
            List<Vector2Int> result = new List<Vector2Int>(GetAllTargets());
            _unreachableTargets.Clear();

            if (result.Count == 0)
            {
                var enemyBaseId = IsPlayerUnitBrain ? RuntimeModel.BotPlayerId : RuntimeModel.PlayerId;
                result.Add(runtimeModel.RoMap.Bases[enemyBaseId]);
            }

            SortByDistanceToOwnBase(result);

            int targetIndex = _unitNumber % Mathf.Min(result.Count, MaxTargets);
            var target = result[targetIndex];

            result.Clear();
            if (IsTargetInRange(target))
            {
                result.Add(target);
            }
            else
            {
                _unreachableTargets.Add(target);
            }

            return result;
        }

        public override void Update(float deltaTime, float time)
        {
            if (_overheated)
            {
                _cooldownTime += deltaTime;
                float t = _cooldownTime / OverheatCooldown;
                _temperature = Mathf.Lerp(OverheatTemperature, 0, t);
                if (t >= 1)
                {
                    _cooldownTime = 0;
                    _overheated = false;
                    _temperature = 0;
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
