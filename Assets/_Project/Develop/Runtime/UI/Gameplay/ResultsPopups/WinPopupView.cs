using Assets._Project.Develop.Runtime.UI.Core;
using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.ResultsPopups
{
    public class WinPopupView : PopupViewBase
    {
        public event Action ContinueClicked;

        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _rewardText;

        [SerializeField] private Transform _trophy;

        public void SetTitle(string title)
        {
            _title.text = title;
        }

        public void SetReward(int reward)
        {
            _rewardText.text = $"+{reward} золота";
        }

        public void OnContinueClick()
        {
            ContinueClicked?.Invoke();
        }

        protected override void ModifyShowAnimation(Sequence animation)
        {
            base.ModifyShowAnimation(animation);

            animation
                .Append(_trophy
                    .DOScale(1, 0.5f)
                    .SetEase(Ease.OutBack)
                    .From(0));
        }
    }
}