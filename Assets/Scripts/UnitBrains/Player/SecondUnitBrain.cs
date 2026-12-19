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

            SortByDistanceToOwnBase(allTarget); //сортируем цели по расстоянию к базе
            if (allTarget.Count == 0)
            {
                _targetsToReach.Add(enemyBase);
                return result;
            }
            int targetCount = allTarget.Count;
            if (targetCount > MaxTargets)
            {
                targetCount = MaxTargets;
            }
            int targetIndex = (_unitNumber - 1) % targetCount; //какую цель выберет юнит
            Vector2Int selectedTarget = allTarget[targetIndex]; //получаем координатук выбранного врага
            if (reachableTargets.Contains(selectedTarget)) //можем ли сейчас атаковать
            {
                result.Add(selectedTarget);
            }
            else _targetsToReach.Add(selectedTarget);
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

        private static int _unitCounter = 0; //Счетчик
        private int _unitNumber = ++ _unitCounter; //Храним номер юнита
        private const int MaxTargets = 3; //Максимальное кол-во целей
        

    }
}