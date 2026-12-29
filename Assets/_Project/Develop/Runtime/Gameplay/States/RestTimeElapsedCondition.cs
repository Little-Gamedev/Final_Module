using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class RestTimeElapsedCondition : ICondition, IDisposable
    {
        private readonly float _duration;

        private readonly IDisposable _enteredDisposable;
        private readonly IDisposable _exitedDisposable;

        private double _endTime;
        private bool _isActive;

        public RestTimeElapsedCondition(IState restState, float duration)
        {
            _duration = duration;

            _enteredDisposable = restState.Entered.Subscribe(OnEntered);
            _exitedDisposable = restState.Exited.Subscribe(OnExited);
        }

        public int RemainingSeconds
        {
            get
            {
                if (_isActive == false)
                    return 0;

                double remainingTime = _endTime - Time.timeAsDouble;

                return (int)Math.Ceiling(Math.Max(0, remainingTime));
            }
        }

        public bool Evaluate()
        {
            return _isActive && Time.timeAsDouble >= _endTime;
        }

        public void Dispose()
        {
            _enteredDisposable.Dispose();
            _exitedDisposable.Dispose();
        }

        private void OnEntered()
        {
            _endTime = Time.timeAsDouble + _duration;

            _isActive = true;
        }

        private void OnExited()
        {
            _isActive = false;
        }
    }
}