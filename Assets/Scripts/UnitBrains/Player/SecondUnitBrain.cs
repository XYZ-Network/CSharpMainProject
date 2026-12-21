using System.Collections.Generic;
using Model.Runtime.Projectiles;
using UnityEngine;
using System.Linq;
using Model;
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
        private List<Vector2Int> _targets = new List<Vector2Int>();

        protected override void GenerateProjectiles(Vector2Int forTarget, List<BaseProjectile> intoList)
        {
            float overheatTemperature = OverheatTemperature;

            if (GetTemperature() >= overheatTemperature)
            {
                return;
            }

            IncreaseTemperature();
            for (int i = 0; i < GetTemperature(); i++)
            {
                var projectile = CreateProjectile(forTarget);
                AddProjectileToList(projectile, intoList);
            }
        }

        public override Vector2Int GetNextStep()
        {
            if (_targets.Count == 0)
            {
                return unit.Pos;
            }
            Vector2Int target = _targets[0];
            if (IsTargetInRange(target))
            {
                return unit.Pos;
            }
            return unit.Pos.CalcNextStepTowards(target);
        }
        protected override List<Vector2Int> SelectTargets()
        {
            List<Vector2Int> allTargets = GetAllTargets().ToList();
            List<Vector2Int> result = new List<Vector2Int>();
            _targets.Clear();

            float minDistance = float.MaxValue;
            Vector2Int bestTarget = Vector2Int.zero;
            bool isTargetFound = false;

            foreach (var target in allTargets)
            {
                float distance = DistanceToOwnBase(target);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    bestTarget = target;
                    isTargetFound = true;
                }
            }
            if (isTargetFound)
            {
                if (IsTargetInRange(bestTarget))
                {
                    result.Add(bestTarget);
                }
                else
                {
                    _targets.Add(bestTarget);
                }
            }
            else
            {
                int enemyId = IsPlayerUnitBrain ? RuntimeModel.BotPlayerId : RuntimeModel.PlayerId;
                Vector2Int enemyBase = runtimeModel.RoMap.Bases[enemyId];
                if (IsTargetInRange(enemyBase))
                {
                    result.Add(enemyBase);
                }
                else
                {
                    _targets.Add(enemyBase);
                }
            }

            return result;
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