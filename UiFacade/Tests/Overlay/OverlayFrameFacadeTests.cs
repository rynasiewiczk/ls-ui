namespace LazySloth.Ui.Overlay
{
    using NUnit.Framework;
    using NSubstitute;
    using System.Collections.Generic;
    using UnityEngine;
    using ILogger = Logger.ILogger;

    public class OverlayFrameFacadeTests
    {
        private OverlayFrameService _mockService;
        private OverlayFrameFacade _facade;
        private List<GameObject> _gameObjectsToDestroy;

        [SetUp]
        public void SetUp()
        {
            var logger = Substitute.For<ILogger>();
            var overlays = Substitute.For<List<OverlayPresenter>>();
            var mockModel = Substitute.For<OverlayFrameModel>(overlays, logger);
            _mockService = Substitute.For<OverlayFrameService>(mockModel);
            _facade = new OverlayFrameFacade(_mockService);
            _gameObjectsToDestroy = new List<GameObject>();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _gameObjectsToDestroy)
            {
                if (go != null) { Object.DestroyImmediate(go); }
            }
        }

        [Test]
        public void ShowOverlay_CallsServiceShowOverlay()
        {
            // Act
            _facade.ShowOverlay<TestOverlayPresenter>();

            // Assert
            _mockService.Received(1).ShowOverlay<TestOverlayPresenter>();
        }

        [Test]
        public void ShowOverlay_WithParameters_CallsServiceShowOverlay()
        {
            // Arrange
            var parameters = new TestOverlayParameters();

            // Act
            _facade.ShowOverlay<TestOverlayPresenter, TestOverlayParameters>(parameters);

            // Assert
            _mockService.Received(1).ShowOverlay<TestOverlayPresenter, TestOverlayParameters>(parameters);
        }

        [Test]
        public void HideOverlay_CallsServiceHideOverlay()
        {
            // Act
            _facade.HideOverlay<TestOverlayPresenter>();

            // Assert
            _mockService.Received(1).HideOverlay<TestOverlayPresenter>();
        }

        [Test]
        public void RegisterOverlay_CallsServiceRegisterOverlay()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);

            // Act
            _facade.RegisterOverlay(overlayPresenter);

            // Assert
            _mockService.Received(1).RegisterOverlay(overlayPresenter);
        }

        [Test]
        public void UnregisterOverlay_CallsServiceUnregisterOverlay()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);

            // Act
            _facade.UnregisterOverlay(overlayPresenter);

            // Assert
            _mockService.Received(1).UnregisterOverlay(overlayPresenter);
        }

        private T CreateMockOverlay<T>() where T : OverlayView
        {
            var gameObject = new GameObject(typeof(T).Name);
            _gameObjectsToDestroy.Add(gameObject);
            return gameObject.AddComponent<T>();
        }

        private class TestOverlayPresenter : OverlayPresenter<TestOverlayParameters>
        {
            private readonly TestOverlayView _view;

            public TestOverlayPresenter(TestOverlayView view)
            {
                _view = view;
            }

            protected override OverlayView<TestOverlayParameters> GetView() => _view;
        }

        private class TestOverlayView : OverlayView<TestOverlayParameters>
        {
            public override void Show() => gameObject.SetActive(true);

            public override void Hide() => gameObject.SetActive(false);

            public override void HideInstant() => gameObject.SetActive(false);
        }

        private class TestOverlayParameters : OverlayParameters { }

        private class TestOverlayViewWithParameters : OverlayView<TestOverlayParameters>
        {
            public override void Show() => gameObject.SetActive(true);

            public override void Hide() => gameObject.SetActive(false);

            public override void HideInstant() => gameObject.SetActive(false);
        }
    }
}