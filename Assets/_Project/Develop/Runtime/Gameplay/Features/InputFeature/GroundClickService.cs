using Assets._Project.Develop.Runtime.Utilities;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class GroundClickService
    {
        private readonly IInputService _inputService;
        private readonly Camera _camera;

        public GroundClickService(IInputService inputService, Camera camera)
        {
            _inputService = inputService;
            _camera = camera;
        }

        public bool TryGetClickPosition(out Vector3 position)
        {
            position = Vector3.zero;

            if (_inputService.IsLeftMouseButtonDown == false)
                return false;

            Ray ray = _camera.ScreenPointToRay(_inputService.MousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, Layers.GroundMask))
            {
                position = hit.point;
                return true;
            }

            return false;
        }
    }
}