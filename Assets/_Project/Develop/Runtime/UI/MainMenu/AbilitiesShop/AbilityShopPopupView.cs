using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.MainMenu.AbilitiesShop
{
    public class AbilityShopPopupView : PopupViewBase
    {
        [field: SerializeField]
        public AbilityShopItemsListView ItemsListView { get; private set; }

        [field: SerializeField]
        public IconTextView DiamondsView { get; private set; }

        [SerializeField] private Button _closeButton;

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(OnCloseButtonClicked);
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
        }

        protected override void OnPreHide()
        {
            base.OnPreHide();

            GetComponent<CanvasGroup>().interactable = false;
        }
    }
}