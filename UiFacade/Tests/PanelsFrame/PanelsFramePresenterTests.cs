namespace LazySloth.Ui.Panel
{
    using NUnit.Framework;
    using NSubstitute;
    using UnityEngine;
    using BackgroundPanel;

    using System;
    using Cysharp.Threading.Tasks;

    public class PanelsFramePresenterTests
    {
        private PanelsFrameView _view;
        private BackgroundPanelFacade _mockBackgroundPanel;
        private PanelsFramePresenter _presenter;

        [SetUp]
        public void SetUp()
       {
            _view = Substitute.For<PanelsFrameView>();

            var backgroundView = Substitute.For<IBackgroundPanelView>();
            var backgroundPresenter = Substitute.For<BackgroundPanelPresenter>(backgroundView);
            _mockBackgroundPanel = Substitute.For<BackgroundPanelFacade>(backgroundPresenter);

            _presenter = new PanelsFramePresenter(_view, _mockBackgroundPanel);
        }

        [Test]
        public void PutPanelInContainer_CallsViewPutPanelInContainer()
        {
            var panelGameObject = new GameObject("Panel");
            var panelPresenter = panelGameObject.AddComponent<TestPanelView>();

            // Act
            _presenter.PutPanelInContainer(panelPresenter, true);

            // Assert
            _view.Received(1).PutPanelInContainer(panelPresenter, true);

            UnityEngine.Object.DestroyImmediate(panelGameObject);
        }

        private class TestPanelView : PanelView
        {
            public override Type ParametersType => typeof(PanelParameters);
            public override void Initialize() { }
            public override UniTask Show(PanelParameters parameters) => UniTask.CompletedTask;
            public override UniTask HideAsync(bool animate = true) => UniTask.CompletedTask;
        }
    }
}