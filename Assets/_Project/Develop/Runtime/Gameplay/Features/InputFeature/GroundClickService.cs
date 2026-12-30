using Assets._Project.Develop.Runtime.Utilities;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class GroundClickService
    {
        private readonly IInputService _inputService;
        private readonly Camera _camera;

        private readonly List<RaycastResult> _raycastResults = new();

        public GroundClickService(
            IInputService inputService,
            Camera camera)
        {
            _inputService = inputService;
            _camera = camera;
        }

        public bool TryGetClickPosition(out Vector3 position)
        {
            position = Vector3.zero;

            if (_inputService.IsLeftMouseButtonDown == false)
                return false;

            Vector2 mousePosition = _inputService.MousePosition;

            if (IsPointerOverUI(mousePosition))
                return false;

            Ray ray = _camera.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                Mathf.Infinity,
                Layers.GroundMask))
            {
                position = hit.point;

                return true;
            }

            return false;
        }

        private bool IsPointerOverUI(Vector2 mousePosition)
        {
            EventSystem eventSystem = EventSystem.current;

            if (eventSystem == null)
                return false;

            PointerEventData pointerEventData =
                new PointerEventData(eventSystem);

            pointerEventData.position = mousePosition;

            _raycastResults.Clear();

            eventSystem.RaycastAll(
                pointerEventData,
                _raycastResults);

            foreach (RaycastResult result in _raycastResults)
                if (result.module is GraphicRaycaster)
                    return true;

            return false;
        }
    }
}