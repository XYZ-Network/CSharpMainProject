using System.Collections.Generic;
using System.Linq;
using Model;
using Model.Runtime.Projectiles;
using UnityEngine;
using Utilities;

namespace UnitBrains.Player
{
    public class SecondUnitBrain : DefaultPlayerUnitBrain
    {
        public SecondUnitBrain()
        {
            unitNumber = counter++;
        }

        public override string TargetUnitName => "Cobra Commando";
        private const float OverheatTemperature = 3f;
        private const float OverheatCooldown = 2f;
        private float _temperature = 0f;
        private float _cooldownTime = 0f;
        private bool _overheated;

        static int counter = 0; //счётчик
        public List<Vector2Int> unreachableTargets = new(); //цели вне зоны атаки
        int unitNumber = 0;
        const int maxUnitNumber = 3;

        protected override void GenerateProjectiles(Vector2Int forTarget, List<BaseProjectile> intoList)
        {
            float overheatTemperature = OverheatTemperature;
            ///////////////////////////////////////
            // Homework 1.3 (1st block, 3rd module)
            if (GetTemperature() >= overheatTemperature)
            {
                return;
            }

            for (int i = 0; i < _temperature + 1; i++)
            {
                var projectile = CreateProjectile(forTarget);
                AddProjectileToList(projectile, intoList);
            }

            IncreaseTemperature();
            ///////////////////////////////////////
        }


        public override Vector2Int GetNextStep()
        {
            if (HasTargetsInRange())
                return unit.Pos;

            if (unreachableTargets.Count > 0 && !IsTargetInRange(unreachableTargets[0]))
            {
                var targetPath = new SmartPath(runtimeModel, unit.Pos, unreachableTargets[0]);
                Vector2Int nextStep = targetPath.GetNextStepFrom(unit.Pos);

                if (nextStep != unit.Pos)
                    return nextStep;
            }

            if (Coordinator != null)
            {
                var path = new SmartPath(runtimeModel, unit.Pos, Coordinator.RecommendTargetPosition);
                return path.GetNextStepFrom(unit.Pos);
            }

            return base.GetNextStep();
        }
        protected override List<Vector2Int> SelectTargets()
        {
            if (TryGetRecommendTarget(out Vector2Int targetPosition))
                return new List<Vector2Int> { targetPosition };
            ///////////////////////////////////////
            // Homework 1.4 (1st block, 4rd module)
            ///////////////////////////////////////
            List<Vector2Int> allTargets = GetAllTargets().ToList();
            List<Vector2Int> result = new();

            float minDistance = float.MaxValue;
            Vector2Int target = Vector2Int.zero;

            if (allTargets.Count == 0)
            {
                int enemyBase = IsPlayerUnitBrain ? RuntimeModel.BotPlayerId : RuntimeModel.PlayerId;
                Vector2Int enemyBasePos = runtimeModel.RoMap.Bases[enemyBase];
                allTargets.Add(enemyBasePos);
            }

            SortByDistanceToOwnBase(allTargets);

            int index = unitNumber % maxUnitNumber;
            if (index >= allTargets.Count)
                index %= allTargets.Count;
            target = allTargets[index];


            // foreach (var tar in allTargets)
            // {
            //     if (DistanceToOwnBase(tar) < minDistance)
            //     {
            //         minDistance = DistanceToOwnBase(tar);
            //         target = tar;
            //     }
            // }

            unreachableTargets.Clear();
            if (IsTargetInRange(target))
            {
                result.Add(target);
            }
            else
            {
                unreachableTargets.Add(target);
            }

            return result;
            ///////////////////////////////////////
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