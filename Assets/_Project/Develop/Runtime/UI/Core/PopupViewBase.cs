using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.Core
{
    public abstract class PopupViewBase : MonoBehaviour, IShowableView
    {
        public event Action CloseRequest;

        [SerializeField] private CanvasGroup _mainGroup;
        [SerializeField] private Image _anticlicker;
        [SerializeField] private CanvasGroup _body;
        [SerializeField] private PopupAnimationTypes _animationType = PopupAnimationTypes.Fade;

        private float _anticlickerDefaultAlpha;
        private Tween _currentAnimation;

        private void Awake()
        {
            _anticlickerDefaultAlpha = _anticlicker.color.a;
            _mainGroup.alpha = 0;
            _mainGroup.blocksRaycasts = false;
        }

        public void OnCloseButtonClicked() => CloseRequest?.Invoke();

        public Tween Show()
        {
            KillCurrentAnimation();
            OnPreShow();

            _mainGroup.alpha = 1;
            _mainGroup.blocksRaycasts = true;

            Sequence animation = PopupAnimationsCreator.CreateShowAnimation(
                _body,
                _anticlicker,
                _animationType,
                _anticlickerDefaultAlpha);

            ModifyShowAnimation(animation);
            animation.AppendCallback(OnPostShow);

            return PlayAnimation(animation);
        }

        public Tween Hide()
        {
            KillCurrentAnimation();
            OnPreHide();

            Sequence animation = PopupAnimationsCreator.CreateHideAnimation(
                _body,
                _anticlicker,
                _animationType);

            ModifyHideAnimation(animation);
            animation.AppendCallback(FinishHide);

            return PlayAnimation(animation);
        }

        protected virtual void OnPreShow() { }

        protected virtual void OnPostShow() { }

        protected virtual void OnPreHide() { }

        protected virtual void OnPostHide() { }

        protected virtual void ModifyShowAnimation(Sequence animation) { }

        protected virtual void ModifyHideAnimation(Sequence animation) { }

        private Tween PlayAnimation(Sequence animation)
        {
            _currentAnimation = animation;

            animation.OnKill(() => _currentAnimation = null);

            return animation.SetUpdate(true).Play();
        }

        private void FinishHide()
        {
            _mainGroup.alpha = 0;
            _mainGroup.blocksRaycasts = false;

            OnPostHide();
        }

        private void OnDestroy()
        {
            KillCurrentAnimation();
        }

        internal void KillCurrentAnimation()
        {
            if (_currentAnimation != null)
                _currentAnimation.Kill();
        }
    }
}