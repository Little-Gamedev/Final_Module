using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class DesktopInput : IInputService
    {
        public bool IsEnabled { get; set; } = true;

        public bool IsLeftMouseButtonDown
        {
            get
            {
                if (IsEnabled == false || Mouse.current == null)
                    return false;

                return Mouse.current.leftButton.wasPressedThisFrame;
            }
        }

        public Vector2 MousePosition
        {
            get
            {
                if (IsEnabled == false || Mouse.current == null)
                    return Vector2.zero;

                return Mouse.current.position.ReadValue();
            }
        }
    }
}