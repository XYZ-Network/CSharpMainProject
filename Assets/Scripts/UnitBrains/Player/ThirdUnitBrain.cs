using Model;
using Model.Runtime.Projectiles;
using System.Collections.Generic;
using UnityEngine;

namespace UnitBrains.Player
{
    public class ThirdUnitBrain : DefaultPlayerUnitBrain
    {
        public override string TargetUnitName => "Ironclad Behemoth";

        private enum UnitState
        {
            Moving,
            Attacking,
            Switching
        }

        private UnitState _currentState = UnitState.Moving;
        private float _switchTimer = 0f;
        private const float SwitchDuration = 1f;


        private UnitState _nextState = UnitState.Moving;


        private bool _hasTargetsInRange;

        public override void Update(float deltaTime, float time)
        {
            base.Update(deltaTime, time);


            _hasTargetsInRange = HasTargetsInRange();


            if (_currentState == UnitState.Switching)
            {
                _switchTimer += deltaTime;
                if (_switchTimer >= SwitchDuration)
                {
                    _switchTimer = 0f;
                    _currentState = _nextState;
                }
                return;
            }

            
            if (_hasTargetsInRange && _currentState == UnitState.Moving)
            {
                
                _currentState = UnitState.Switching;
                _nextState = UnitState.Attacking;
                _switchTimer = 0f;
            }
            else if (!_hasTargetsInRange && _currentState == UnitState.Attacking)
            {
                
                _currentState = UnitState.Switching;
                _nextState = UnitState.Moving;
                _switchTimer = 0f;
            }
        }

        protected override List<Vector2Int> SelectTargets()
        {
            
            if (_currentState != UnitState.Attacking)
            {
                return new List<Vector2Int>();
            }

            
            var reachable = GetReachableTargets();
            if (reachable.Count > 0)
            {
               
                SortByDistanceToOwnBase(reachable);
                return new List<Vector2Int> { reachable[0] };
            }

            return new List<Vector2Int>();
        }

        public override Vector2Int GetNextStep()
        {
            
            if (_currentState != UnitState.Moving)
            {
                return unit.Pos;
            }

            
            return base.GetNextStep();

        }


    }
}

