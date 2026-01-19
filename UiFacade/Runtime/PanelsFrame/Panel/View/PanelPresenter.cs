namespace LazySloth.Ui.Panel
{
    using System;
    using System.Threading;
    using Cysharp.Threading.Tasks;
    using UnityEngine;
    using Zenject;

    public class PanelPresenter : IInitializable, IDisposable
    {
        private readonly PanelCreateConfig _createConfig;

        public bool IsVisible => _view.IsVisible;
        public Transform Root => _view.transform;

        private readonly CancellationTokenSource _cts = new();
        private PanelView _view;

        public PanelPresenter(PanelCreateConfig createConfig)
        {
            _createConfig = createConfig;
        }

        public void Initialize()
        {
            SpawnViewAsync().Forget();
        }

        public void Dispose()
        {
            _cts.Cancel();
        }

        private async UniTask SpawnViewAsync()
        {
            _view = await _createConfig.ViewProvider.GetPanelViewAsync(_cts.Token);
            await _view.HideAsync(animate: false);
        }

        public async UniTask HideAsync()
        {
            await UniTask.WaitUntil(() =>_view != null, cancellationToken: _cts.Token);
            if(_cts.IsCancellationRequested) { return; }

            await _view.HideAsync();
        }

        public async UniTask SetAsLastSiblingAsync()
        {
            await UniTask.WaitUntil(() =>_view != null, cancellationToken: _cts.Token);
            if(_cts.IsCancellationRequested) { return; }

            _view.SetAsLastSibling();
        }

        public async UniTask ShowAsync(PanelParameters parameters)
        {
            await UniTask.WaitUntil(() =>_view != null, cancellationToken: _cts.Token);
            if(_cts.IsCancellationRequested) { return; }

            await _view.Show(parameters);
        }
    }
}