using Assets._Project.Develop.Runtime.UI.Core;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.ResultsPopups
{
    public class DefeatPopupPresenter : PopupPresenterBase
    {
        private const string TitleName = "ПОРАЖЕНИЕ";

        private readonly DefeatPopupView _view;

        public DefeatPopupPresenter(DefeatPopupView view)
        {
            _view = view;
        }

        public bool RestartRequested { get; private set; }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();

            _view.SetTitle(TitleName);
        }

        protected override void OnPostShow()
        {
            base.OnPostShow();

            _view.ContinueClicked += OnContinueClicked;
            _view.RestartClicked += OnRestartClicked;
        }

        protected override void OnPreHide()
        {
            base.OnPreHide();

            Unsubscribe();
        }

        public override void Dispose()
        {
            Unsubscribe();

            base.Dispose();
        }

        private void OnContinueClicked()
        {
            RestartRequested = false;

            OnCloseRequest();
        }

        private void OnRestartClicked()
        {
            RestartRequested = true;

            OnCloseRequest();
        }

        private void Unsubscribe()
        {
            _view.ContinueClicked -= OnContinueClicked;
            _view.RestartClicked -= OnRestartClicked;
        }
    }
}