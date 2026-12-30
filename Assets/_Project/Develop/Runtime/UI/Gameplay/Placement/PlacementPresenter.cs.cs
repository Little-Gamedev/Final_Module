using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.Placement
{
    public class PlacementPresenter : IPresenter
    {
        private readonly PlacementPanelView _view;
        private readonly PlacementService _placementService;
        private readonly IReadOnlyVariable<int> _gold;

        private IDisposable _selectedTypeChangedDisposable;
        private IDisposable _isEnabledChangedDisposable;
        private IDisposable _goldChangedDisposable;

        public PlacementPresenter(
            PlacementPanelView view,
            PlacementService placementService,
            IReadOnlyVariable<int> gold)
        {
            _view = view;
            _placementService = placementService;
            _gold = gold;
        }

        public void Initialize()
        {
            _view.MineButton.Clicked += OnMineButtonClicked;
            _view.TurretButton.Clicked += OnTurretButtonClicked;
            _view.ToxicPuddleButton.Clicked += OnToxicPuddleButtonClicked;

            _selectedTypeChangedDisposable = _placementService
                .SelectedType
                .Subscribe(OnSelectedTypeChanged);

            _isEnabledChangedDisposable = _placementService
                .IsEnabled
                .Subscribe(OnIsEnabledChanged);

            _goldChangedDisposable = _gold.Subscribe(OnGoldChanged);

            SetupButtons();

            UpdateSelection();
            UpdateAvailability();
            UpdateVisibility();
        }

        public void Dispose()
        {
            _view.MineButton.Clicked -= OnMineButtonClicked;
            _view.TurretButton.Clicked -= OnTurretButtonClicked;
            _view.ToxicPuddleButton.Clicked -= OnToxicPuddleButtonClicked;

            _selectedTypeChangedDisposable?.Dispose();
            _isEnabledChangedDisposable?.Dispose();
            _goldChangedDisposable?.Dispose();
        }

        private void SetupButtons()
        {
            _view.MineButton.SetContent(
                "Мина",
                _placementService.GetPrice(PlacementTypes.Mine));

            _view.TurretButton.SetContent(
                "Турель",
                _placementService.GetPrice(PlacementTypes.Turret));

            _view.ToxicPuddleButton.SetContent(
                "Токсичная лужа",
                _placementService.GetPrice(PlacementTypes.ToxicPuddle));
        }

        private void UpdateSelection()
        {
            PlacementTypes selectedType =
                _placementService.SelectedType.Value;

            _view.MineButton.SetSelected(
                selectedType == PlacementTypes.Mine);

            _view.TurretButton.SetSelected(
                selectedType == PlacementTypes.Turret);

            _view.ToxicPuddleButton.SetSelected(
                selectedType == PlacementTypes.ToxicPuddle);
        }

        private void UpdateAvailability()
        {
            _view.MineButton.SetAvailable(
                HasEnoughGold(PlacementTypes.Mine));

            _view.TurretButton.SetAvailable(
                HasEnoughGold(PlacementTypes.Turret));

            _view.ToxicPuddleButton.SetAvailable(
                HasEnoughGold(PlacementTypes.ToxicPuddle));
        }

        private void UpdateVisibility()
        {
            if (_placementService.IsEnabled.Value)
                _view.Show();
            else
                _view.Hide();
        }

        private bool HasEnoughGold(PlacementTypes type)
        {
            return _gold.Value >= _placementService.GetPrice(type);
        }

        private void OnMineButtonClicked()
        {
            _placementService.Select(PlacementTypes.Mine);
        }

        private void OnTurretButtonClicked()
        {
            _placementService.Select(PlacementTypes.Turret);
        }

        private void OnToxicPuddleButtonClicked()
        {
            _placementService.Select(PlacementTypes.ToxicPuddle);
        }

        private void OnSelectedTypeChanged(
            PlacementTypes oldValue,
            PlacementTypes newValue)
        {
            UpdateSelection();
        }

        private void OnIsEnabledChanged(bool oldValue, bool newValue)
        {
            UpdateVisibility();
        }

        private void OnGoldChanged(int oldValue, int newValue)
        {
            UpdateAvailability();
        }
    }
}