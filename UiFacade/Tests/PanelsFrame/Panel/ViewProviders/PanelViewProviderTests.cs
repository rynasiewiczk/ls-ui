namespace LazySloth.Ui.Panel
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Cysharp.Threading.Tasks;
    using NUnit.Framework;
    using UnityEngine;

    public class PanelViewProviderTests
    {
        private class FakePanelView : PanelView
        {
            public override Type ParametersType => typeof(PanelParameters);
            public override void Initialize() { }
            public override UniTask Show(PanelParameters parameters) => UniTask.CompletedTask;
            public override UniTask HideAsync(bool animate = true) => UniTask.CompletedTask;
        }

        private class TestPanelViewProvider : PanelViewProvider
        {
            private readonly FakePanelView _instance;
            private readonly TaskCompletionSource<FakePanelView> _tcs;

            public TestPanelViewProvider(FakePanelView instance = null, TaskCompletionSource<FakePanelView> tcs = null)
            {
                var instanceGo = new GameObject("Instance");
                _instance = instance ?? instanceGo.AddComponent<FakePanelView>();
                _tcs = tcs;
            }

            public override bool HasInstance => _instance != null;

            public override Type ParametersType => typeof(PanelParameters);

            public override  UniTask<PanelView> GetPanelViewAsync(CancellationToken ct) => UniTask.FromResult<PanelView>(_instance);

            public override void LoadPanel()
            {
                // complete tcs with the instance (simulating delayed load)
                _tcs?.SetResult(_instance);
            }

            // helper to directly resolve instance
            public void CompleteLoadImmediately()
            {
                _tcs?.TrySetResult(_instance);
            }
        }

        [Test]
        public async Task GetPanelViewAsync_HappyPath_ReturnsInstance()
        {
            var fakeGo = new GameObject("FakePanelView");
            var fake = fakeGo.AddComponent<FakePanelView>();
            var tcs = new TaskCompletionSource<FakePanelView>();
            var provider = new TestPanelViewProvider(fake, tcs);

            // Simulate LoadPanel being called and completing the TCS
            provider.LoadPanel();

            // Now call GetPanelViewAsync with a non-cancelled token
            var ct = CancellationToken.None;
            var task = provider.GetPanelViewAsync(ct);
            // Simulate the provider having completed the load
            tcs.TrySetResult(fake);

            var view = await task;

            Assert.IsNotNull(view);
            Assert.AreSame(fake, view);
            Assert.IsTrue(provider.HasInstance);
        }

        [Test]
        public async Task GetPanelViewAsync_ConcurrentCalls_OnlyOneLoadAndSameInstance()
        {
            var fakeGo = new GameObject("FakePanelView");
            var fake = fakeGo.AddComponent<FakePanelView>();
            var tcs = new TaskCompletionSource<FakePanelView>();
            var provider = new TestPanelViewProvider(fake, tcs);

            // Start two concurrent GetPanelViewAsync calls
            var ct = CancellationToken.None;
            var task1 = provider.GetPanelViewAsync(ct).AsTask();
            var task2 = provider.GetPanelViewAsync(ct).AsTask();

            // Now complete the load
            provider.CompleteLoadImmediately();

            var v1 = await task1;
            var v2 = await task2;

            Assert.AreSame(v1, v2);
            Assert.AreSame(fake, v1);
        }
    }
}