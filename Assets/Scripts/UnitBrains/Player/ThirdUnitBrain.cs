using System.Collections.Generic;
using Model.Runtime.Projectiles;
using UnityEngine;

namespace UnitBrains.Player
{
    public class ThirdUnitBrain : DefaultPlayerUnitBrain
    {
        public override string TargetUnitName => "Ironclad Behemoth";

        private const float SwitchDuration = 1f;

        private enum UnitState
        {
            Moving,
            SwitchingToShoot,
            Shooting,
            SwitchingToMove
        }

        private UnitState _currentState = UnitState.Moving;

        private float _switchTimer = 0f;

        public override void Update(float deltaTime, float time)
        {        
            base.Update(deltaTime, time);

            switch (_currentState)
            {
                case UnitState.Moving:
                    if (HasTargetsInRange() || IsRecommendedTargetInRange(2f))
                    {
                        _currentState = UnitState.SwitchingToShoot;
                        _switchTimer = 0f;
                    }
                    break;

                case UnitState.SwitchingToShoot:
                    _switchTimer += deltaTime;
                    if (_switchTimer >= SwitchDuration)
                    {
                        _currentState = UnitState.Shooting;
                    }
                    break;

                case UnitState.Shooting:
                    if (!HasTargetsInRange() && !IsRecommendedTargetInRange(2f))
                    {
                        _currentState = UnitState.SwitchingToMove;
                        _switchTimer = 0f;
                    }
                    break;

                case UnitState.SwitchingToMove:
                    _switchTimer += deltaTime;
                    if (_switchTimer >= SwitchDuration)
                    {
                        _currentState = UnitState.Moving;
                    }
                    break;
            }
        }

        public override Vector2Int GetNextStep()
        {
            if (_currentState == UnitState.Moving)
            {
                return base.GetNextStep();
            }
            else
            {
                return unit.Pos; 
            }
        }

        protected override List<Vector2Int> SelectTargets()
        {
            if (_currentState == UnitState.Shooting)
            {
                return base.SelectTargets();
            }
            else
            {
                return new List<Vector2Int>();
            }
        }
    }
}