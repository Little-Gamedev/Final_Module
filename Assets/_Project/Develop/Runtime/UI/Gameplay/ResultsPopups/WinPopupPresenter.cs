using Assets._Project.Develop.Runtime.UI.Core;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.ResultsPopups
{
    public class WinPopupPresenter : PopupPresenterBase
    {
        private const string TitleName = "ПОБЕДА!";

        private readonly WinPopupView _view;

        private readonly int _goldReward;
        private readonly int _diamondReward;

        public WinPopupPresenter(
            WinPopupView view,
            int goldReward,
            int diamondReward)
        {
            _view = view;

            _goldReward = goldReward;
            _diamondReward = diamondReward;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();

            _view.SetTitle(TitleName);

            _view.SetReward(
                _goldReward,
                _diamondReward);
        }

        protected override void OnPostShow()
        {
            base.OnPostShow();

            _view.ContinueClicked += OnContinueClicked;
        }

        protected override void OnPreHide()
        {
            base.OnPreHide();

            _view.ContinueClicked -= OnContinueClicked;
        }

        public override void Dispose()
        {
            _view.ContinueClicked -= OnContinueClicked;

            base.Dispose();
        }

        private void OnContinueClicked()
        {
            OnCloseRequest();
        }
    }
}