using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class RestState : State, IUpdatableState
    {
        private readonly GroundClickService _groundClickService;
        private readonly PlacementService _placementService;

        public RestState(
            GroundClickService groundClickService,
            PlacementService placementService)
        {
            _groundClickService = groundClickService;
            _placementService = placementService;
        }

        public override void Enter()
        {
            base.Enter();

            _placementService.Enable();
        }

        public void Update(float deltaTime)
        {
            if (_groundClickService.TryGetClickPosition(out Vector3 position) == false)
                return;

            _placementService.TryPlace(position);
        }

        public override void Exit()
        {
            _placementService.Disable();

            base.Exit();
        }
    }
}