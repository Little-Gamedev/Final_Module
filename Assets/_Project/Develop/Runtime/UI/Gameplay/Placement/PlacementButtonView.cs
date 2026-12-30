using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.Placement
{
    public class PlacementButtonView : MonoBehaviour, IView
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private GameObject _selectionFrame;

        [SerializeField] private Color _availableTextColor = Color.white;
        [SerializeField] private Color _unavailableTextColor = Color.gray;

        public event Action Clicked;

        private void OnEnable()
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        public void SetContent(string title, int price)
        {
            _text.text = $"{title}\n{price} золота";
        }

        public void SetSelected(bool isSelected)
        {
            _selectionFrame.SetActive(isSelected);
        }

        public void SetAvailable(bool isAvailable)
        {
            _button.interactable = isAvailable;

            _text.color = isAvailable
                ? _availableTextColor
                : _unavailableTextColor;
        }

        private void OnButtonClicked()
        {
            Clicked?.Invoke();
        }
    }
}