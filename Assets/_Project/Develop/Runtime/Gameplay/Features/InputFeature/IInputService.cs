using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public interface IInputService
    {
        bool IsEnabled { get; set; }

        bool IsLeftMouseButtonDown { get; }

        Vector2 MousePosition { get; }
    }
}