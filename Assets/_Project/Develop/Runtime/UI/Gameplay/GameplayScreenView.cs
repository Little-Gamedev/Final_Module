using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Gameplay.Placement;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayScreenView : MonoBehaviour, IView
    {
        [field: SerializeField] public BarWithText BuildingHealthBar { get; private set; }

        [field: SerializeField] public IconTextListView WalletView { get; private set; }

        [field: SerializeField] public IconTextView WaveNumberView { get; private set; }

        [field: SerializeField] public TextView RestTimerView { get; private set; }

        [field: SerializeField] public PlacementPanelView PlacementPanelView { get; private set; }
    }
}