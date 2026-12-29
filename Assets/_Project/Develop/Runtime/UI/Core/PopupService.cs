using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Core
{
    public abstract class PopupService : IDisposable
    {
        protected readonly ViewsFactory ViewsFactory;

        private readonly Dictionary<PopupPresenterBase, PopupInfo> _presenterToInfo = new();

        protected PopupService(ViewsFactory viewsFactory)
        {
            ViewsFactory = viewsFactory;
        }

        protected abstract Transform PopupLayer { get; }

        public void ClosePopup(PopupPresenterBase popup)
        {
            if (_presenterToInfo.TryGetValue(popup, out PopupInfo info) == false)
                return;

            if (info.IsClosing)
                return;

            info.IsClosing = true;

            popup.CloseRequest -= ClosePopup;

            popup.Hide(() =>
            {
                if (_presenterToInfo.Remove(popup) == false)
                    return;

                DisposeFor(popup, info);

                info.ClosedCallback?.Invoke();
            });
        }

        public void Dispose()
        {
            foreach (KeyValuePair<PopupPresenterBase, PopupInfo> pair in _presenterToInfo)
                DisposeFor(pair.Key, pair.Value);

            _presenterToInfo.Clear();
        }

        protected void OnPopupCreated(
            PopupPresenterBase popup,
            PopupViewBase view,
            Action closedCallback = null)
        {
            _presenterToInfo.Add(popup, new PopupInfo(view, closedCallback));

            popup.Initialize();

            popup.CloseRequest += ClosePopup;

            popup.Show();
        }

        private void DisposeFor(PopupPresenterBase popup, PopupInfo info)
        {
            popup.CloseRequest -= ClosePopup;

            popup.Dispose();

            if (info.View == null)
                return;

            info.View.KillCurrentAnimation();

            ViewsFactory.Release(info.View);
        }

        private class PopupInfo
        {
            public PopupInfo(PopupViewBase view, Action closedCallback)
            {
                View = view;
                ClosedCallback = closedCallback;
            }

            public PopupViewBase View { get; }

            public Action ClosedCallback { get; }

            public bool IsClosing { get; set; }
        }
    }
}