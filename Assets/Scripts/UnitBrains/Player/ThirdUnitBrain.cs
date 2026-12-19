using System.Collections.Generic;
using UnityEngine;

namespace UnitBrains.Player
{
    public class ThirdUnitBrain : DefaultPlayerUnitBrain
    {
        public override string TargetUnitName => "Ironclad Behemoth";
        private bool _isAttacking = false; //юнит сейчас атакует?
        private bool _isTransitioning = false; //происходит ли сейчас переход между фазами?
        private float _transitionTimer = 0f; //сколько длится перехода
        private const float _transitioningDuration = 1f; //продолжительность перехода
        private bool _targetAttackingMode;

        public override Vector2Int GetNextStep() //движение
        {
            if (_isAttacking || _isTransitioning)
            {
                return unit.Pos; //остаемся на месте

            }

            return base.GetNextStep();
        }
        protected override List<Vector2Int> SelectTargets() //стрельба
        {
            if (!_isAttacking || _isTransitioning)
            {
                return new List<Vector2Int>(); //возвращшаем пустой список

            }

            return base.SelectTargets();
        }

        public override void Update(float deltaTime, float time)
        {
            bool shouldAttack = HasTargetsInRange(); //есть ли противник или вражеская база в радиусе атаки.

            if (shouldAttack != _isAttacking && !_isTransitioning)
            {
                _isTransitioning = true;
                _transitionTimer = 0f;
                _targetAttackingMode = shouldAttack;
            }
            if (_isTransitioning)
            {
                _transitionTimer += deltaTime;

                if (_transitionTimer >= _transitioningDuration)
                {
                    _isAttacking = _targetAttackingMode;
                    _isTransitioning = false;
                    _transitionTimer = 0f;
                }
            }

        }

    }
}