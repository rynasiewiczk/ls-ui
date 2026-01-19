namespace LazySloth.Ui.Panel
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Cysharp.Threading.Tasks;
    using NUnit.Framework;
    using UnityEngine;

    public class PanelPresenterTests
    {
        private class TestPanelView : PanelView
        {
            public override Type ParametersType => typeof(PanelParameters);
            public bool HideCalled { get; private set; }
            public PanelParameters LastShowParameters;

            public override void Initialize() { }

            public override UniTask Show(PanelParameters parameters)
            {
                LastShowParameters = parameters;
                return UniTask.CompletedTask;
            }

            public override UniTask HideAsync(bool animate = true)
            {
                HideCalled = true;
                return UniTask.CompletedTask;
            }
        }

        private class DelayedProvider : PanelViewProvider
        {
            private readonly TaskCompletionSource<PanelView> _tcs = new();
            private readonly PanelView _toReturn;

            public DelayedProvider(PanelView toReturn = null)
            {
                _toReturn = toReturn;
            }

            public void CompleteWith(PanelView v) => _tcs.TrySetResult(v ?? _toReturn);

            public override bool HasInstance => _toReturn != null || _tcs.Task.IsCompleted;

            public override Type ParametersType => typeof(PanelParameters);

            public override async UniTask<PanelView> GetPanelViewAsync(CancellationToken ct)
            {
                var result = await _tcs.Task.ConfigureAwait(false);
                return result;
            }

            public override void LoadPanel() => _tcs.TrySetResult(_toReturn);
        }

        [Test]
        public async Task SpawnViewAsync_SetsViewAndCallsHideAsync()
        {
            var go = new GameObject("panel");
            var view = go.AddComponent<TestPanelView>();

            var provider = new DelayedProvider(view);
            provider.CompleteWith(view);
            var createConfig = new PanelCreateConfig(new PanelParametersMock(), provider);
            var presenter = new PanelPresenter(createConfig);
            presenter.Initialize();
            provider.LoadPanel();
            await provider.GetPanelViewAsync(CancellationToken.None);

            Assert.IsNotNull(presenter.Root);
            Assert.IsTrue(view.HideCalled);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public async Task HideAsync_WaitsForViewThenCallsHide()
        {
            var go = new GameObject("panel2");
            var view = go.AddComponent<TestPanelView>();

            var provider = new DelayedProvider();
            provider.CompleteWith(view);
            var createConfig = new PanelCreateConfig(new PanelParametersMock(), provider);
            var presenter = new PanelPresenter(createConfig);
            presenter.Initialize();
            provider.LoadPanel();
            await provider.GetPanelViewAsync(CancellationToken.None);

            var hideTask = presenter.HideAsync().AsTask();
            await hideTask;

            Assert.IsTrue(view.HideCalled);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public async Task ShowAsync_WaitsForViewAndCallsShowWithParameters()
        {
            var go = new GameObject("panel3");
            var view = go.AddComponent<TestPanelView>();

            var provider = new DelayedProvider();
            provider.CompleteWith(view);
            var createConfig = new PanelCreateConfig(new PanelParametersMock(), provider);
            var presenter = new PanelPresenter(createConfig);
            presenter.Initialize();
            provider.LoadPanel();
            await provider.GetPanelViewAsync(CancellationToken.None);

            var parameters = new PanelParametersMock();
            var showTask = presenter.ShowAsync(parameters).AsTask();
            await showTask;

            Assert.AreSame(parameters, view.LastShowParameters);

            UnityEngine.Object.DestroyImmediate(go);
        }

        private class PanelParametersMock : PanelParameters
        {
            public PanelParametersMock() : base(PanelSettings.CreateDefault()) { }
        }
    }
}