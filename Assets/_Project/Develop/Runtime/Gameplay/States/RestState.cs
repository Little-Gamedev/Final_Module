using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Mines;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class RestState : State, IUpdatableState
    {
        private readonly GroundClickService _groundClickService;
        private readonly MinePlacementService _minePlacementService;

        public RestState(
            GroundClickService groundClickService,
            MinePlacementService minePlacementService)
        {
            _groundClickService = groundClickService;
            _minePlacementService = minePlacementService;
        }

        public void Update(float deltaTime)
        {
            if (_groundClickService.TryGetClickPosition(out Vector3 position) == false)
                return;

            _minePlacementService.TryPlace(position);
        }
    }
}