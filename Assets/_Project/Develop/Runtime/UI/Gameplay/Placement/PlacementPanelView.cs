using Assets._Project.Develop.Runtime.UI.Core;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.Placement
{
    public class PlacementPanelView : MonoBehaviour, IView
    {
        [field: SerializeField] public PlacementButtonView MineButton { get; private set; }

        [field: SerializeField] public PlacementButtonView TurretButton { get; private set; }

        [field: SerializeField] public PlacementButtonView ToxicPuddleButton { get; private set; }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}