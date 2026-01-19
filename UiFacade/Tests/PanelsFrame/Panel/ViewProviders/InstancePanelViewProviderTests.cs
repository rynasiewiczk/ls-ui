namespace LazySloth.Ui.Panel
{
    using System;
    using System.Reflection;
    using System.Threading.Tasks;
    using NUnit.Framework;
    using UnityEngine;
    using Cysharp.Threading.Tasks;

    public class InstancePanelViewProviderTests
    {
        private class TestPanelView : PanelView
        {
            public override Type ParametersType => typeof(PanelParameters);
            public bool HideCalled;
            public override void Initialize() { }
            public override UniTask Show(PanelParameters parameters) => UniTask.CompletedTask;
            public override UniTask HideAsync(bool animate = true)
            {
                HideCalled = true;
                return UniTask.CompletedTask;
            }
        }

        private class TestPanelViewOfParam : PanelView<TestPanelParameters>
        {
            public override Type ParametersType => typeof(TestPanelParameters);
            public bool HideCalled;
            public override void Initialize() { }
            protected override void HandleOpen(TestPanelParameters parameters) { }
            protected override void HandleClose() { }
            public override UniTask Show(PanelParameters parameters) => UniTask.CompletedTask;
            public override UniTask HideAsync(bool animate = true)
            {
                HideCalled = true;
                return UniTask.CompletedTask;
            }
        }

        private class TestPanelParameters : PanelParameters
        {
            public TestPanelParameters() : base(PanelSettings.CreateDefault()) { }
        }

        [Test]
        public void NonGeneric_HasInstance_GetPanelViewAsync_ReturnsInstance_And_LoadPanelCallsHide()
        {
            var go = new GameObject("panel");
            var panel = go.AddComponent<TestPanelView>();

            var provider = new InstancePanelViewProvider();

            // set private field _panel via reflection
            var fi = typeof(InstancePanelViewProvider).GetField("_panel", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(fi, "_panel field not found");
            fi.SetValue(provider, panel);

            Assert.IsTrue(provider.HasInstance);
            Assert.AreEqual(panel.ParametersType, provider.ParametersType);

            var task = provider.GetPanelViewAsync(default).AsTask();
            var result = task.Result; // GetPanelViewAsync returns completed UniTask
            Assert.AreSame(panel, result);

            // LoadPanel should call HideAsync(false) on the panel (fire-and-forget)
            provider.LoadPanel();
            Assert.IsTrue(panel.HideCalled);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public async Task Generic_GetPanelOfType_ParametersType_IsCorrect_And_LoadPanelCallsHide()
        {
            var go = new GameObject("panelGeneric");
            var panel = go.AddComponent<TestPanelViewOfParam>();

            var providerType = typeof(InstancePanelViewProvider<TestPanelViewOfParam, TestPanelParameters>);
            var provider = Activator.CreateInstance(providerType);

            var fi = providerType.GetField("_panel", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(fi, "_panel field not found on generic provider");
            fi.SetValue(provider, panel);

            var hasInstanceProp = providerType.GetProperty("HasInstance");
            Assert.IsNotNull(hasInstanceProp);
            Assert.IsTrue((bool)hasInstanceProp.GetValue(provider));

            var parametersTypeProp = providerType.GetProperty("ParametersType");
            Assert.IsNotNull(parametersTypeProp);
            Assert.AreEqual(typeof(TestPanelParameters), parametersTypeProp.GetValue(provider));

            var getPanelOfTypeMethod = providerType.GetMethod("GetPanelOfType");
            Assert.IsNotNull(getPanelOfTypeMethod);
            var uniTask = (UniTask<TestPanelViewOfParam>)getPanelOfTypeMethod.Invoke(provider, null);
            var result = await uniTask;
            Assert.AreSame(panel, result);

            var loadMethod = providerType.GetMethod("LoadPanel");
            loadMethod!.Invoke(provider, null);
            Assert.IsTrue(panel.HideCalled);

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}