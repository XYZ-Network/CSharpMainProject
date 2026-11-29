using Model;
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
        
        protected override void GenerateProjectiles(Vector2Int forTarget, List<BaseProjectile> intoList)
        {
            float overheatTemperature = OverheatTemperature;
            ///////////////////////////////////////
            // Homework 1.3 (1st block, 3rd module)
            ///////////////////////////////////////           
            if (GetTemperature() >= OverheatTemperature)
            {
                return;
            }
            IncreaseTemperature();

            for (int j = 0; j <= GetTemperature()-1 ; j++ )
            {
                var projectile = CreateProjectile(forTarget);
                AddProjectileToList(projectile, intoList);
            }
              ///////////////////////////////////////
        }

        public override Vector2Int GetNextStep()
        {
            if (_targetsToReach.Count == 0) //целей для движения нет - стоим
            {
                return unit.Pos;
            }
            if (GetReachableTargets().Contains(_targetsToReach[0])) //цель уже в зоне атаки - стоим
            {
                return unit.Pos;
            }
            return unit.Pos.CalcNextStepTowards(_targetsToReach[0]);
        }

        protected override List<Vector2Int> SelectTargets()
        {
            ///////////////////////////////////////
            // Homework 1.4 (1st block, 4rd module)
            ///////////////////////////////////////
            List<Vector2Int> result = new List<Vector2Int>();  //Цели, если которые можно атаковать сейчас
            List<Vector2Int> allTarget = new List<Vector2Int>(GetAllTargets()); //Храним все цели которые нашли
            List<Vector2Int> reachableTargets = GetReachableTargets(); //Цели в зоне атаки
            var enemyBase = runtimeModel.RoMap.Bases[RuntimeModel.BotPlayerId]; //Координаты базы противника

            _targetsToReach.Clear(); //Чистим старые цели
            float min = float.MaxValue;
            Vector2Int MinResult = Vector2Int.zero;
            foreach (Vector2Int i in allTarget)

                if (DistanceToOwnBase(i) < min)
                {
                    min = DistanceToOwnBase(i);
                    MinResult = i;
                }

            if (min != float.MaxValue)
            {
                if (reachableTargets.Contains(MinResult) == true) //Проверка можно ли атаковать выбранную цель сейчас
                {
                    result.Add(MinResult);
                }
                else
                {
                    _targetsToReach.Add(MinResult);
                }
            }
            else //атака базы
            {
                if (reachableTargets.Contains(enemyBase) == true) 
                {
                    result.Add(enemyBase);
                }
                else
                {
                    _targetsToReach.Add(enemyBase);
                }
            }
            return result;
            ///////////////////////////////////////

        }
        private List<Vector2Int> _targetsToReach = new(); //цели к которым нужно идти,т.к. вне досягаемости

        public override void Update(float deltaTime, float time)
        {
            if (_overheated)
            {              
                _cooldownTime += Time.deltaTime;
                float t = _cooldownTime / (OverheatCooldown/10);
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
            if(_overheated) return (int) OverheatTemperature;
            else return (int)_temperature;
        }

        private void IncreaseTemperature()
        {
            _temperature += 1f;
            if (_temperature >= OverheatTemperature) _overheated = true;
        }

        
    }
}