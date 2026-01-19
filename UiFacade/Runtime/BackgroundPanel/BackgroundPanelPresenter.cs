namespace LazySloth.Ui.BackgroundPanel
{
    using System.Threading;
    using Cysharp.Threading.Tasks;
    using Observable;
    using UnityEngine;
    using Zenject;

    public class BackgroundPanelPresenter : IInitializable
    {
        private readonly IBackgroundPanelView _view;
        private CancellationTokenSource _cts;

        public IObservableEvent OnButtonClick => _view.OnButtonClick;
        public bool IsActive => _view.IsActive;
        public bool IsShowingInProgress { get; private set; }
        public bool IsHidingInProgress { get; private set; }

        public BackgroundPanelPresenter(IBackgroundPanelView view)
        {
            _view = view;
        }

        public void Initialize()
        {
            _view.HideImmediate();
        }

        public void Show(Transform target)
        {
            SetAsSiblingBeforeTarget(target);
            ShowAsync().Forget();
        }

        private async UniTask ShowAsync()
        {
            IsShowingInProgress = true;
            _cts?.Cancel();
            _cts = new CancellationTokenSource();

            var cancellationToken = _cts.Token;
            await _view.Show(cancellationToken);
            IsShowingInProgress = false;
        }

        public void Hide() => HideAsync().Forget();

        private async UniTask HideAsync()
        {
            IsHidingInProgress = true;
            _cts?.Cancel();
            _cts = new CancellationTokenSource();

            var cancellationToken = _cts.Token;
            await _view.Hide(cancellationToken);
            IsHidingInProgress = false;
        }

        private void SetAsSiblingBeforeTarget(Transform target)
        {
            var targetSiblingIndex = target.GetSiblingIndex();
            SetParent(target.parent);
            _view.SetSiblingIndex(targetSiblingIndex == target.parent.childCount - 1 ? targetSiblingIndex - 1 : targetSiblingIndex);
        }

        public void SetParent(Transform parent) => _view.SetParent(parent);

        public int GetSiblingIndex() => _view.GetSiblingIndex();
    }
}