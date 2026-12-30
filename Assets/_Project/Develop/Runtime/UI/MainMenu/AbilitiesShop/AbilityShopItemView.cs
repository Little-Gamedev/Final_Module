using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.MainMenu.AbilitiesShop
{
    public class AbilityShopItemView : MonoBehaviour, IView
    {
        public event Action BuyClicked;

        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _description;

        [SerializeField] private Image _priceIcon;
        [SerializeField] private TMP_Text _priceText;

        [SerializeField] private Button _buyButton;
        [SerializeField] private TMP_Text _buyButtonText;

        private void OnEnable()
        {
            _buyButton.onClick.AddListener(OnBuyClicked);
        }

        private void OnDisable()
        {
            _buyButton.onClick.RemoveListener(OnBuyClicked);
        }

        public void SetTitle(string title)
        {
            _title.text = title;
        }

        public void SetDescription(string description)
        {
            _description.text = description;
        }

        public void SetPrice(int price, Sprite icon)
        {
            _priceText.text = price.ToString();
            _priceIcon.sprite = icon;
        }

        public void SetButtonText(string text)
        {
            _buyButtonText.text = text;
        }

        public void SetButtonInteractable(bool isInteractable)
        {
            _buyButton.interactable = isInteractable;
        }

        public void SetPriceVisible(bool isVisible)
        {
            _priceIcon.gameObject.SetActive(isVisible);
            _priceText.gameObject.SetActive(isVisible);
        }

        private void OnBuyClicked()
        {
            BuyClicked?.Invoke();
        }
    }
}