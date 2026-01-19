namespace LazySloth.Ui.Overlay
{
    using System.Collections.Generic;
    using NUnit.Framework;
    using NSubstitute;
    using UnityEngine;
    using Object = UnityEngine.Object;

    public class OverlayFrameModelTests
    {
        private LazySloth.Logger.ILogger _mockLogger;
        private List<OverlayPresenter> _overlays;
        private OverlayFrameModel _model;
        private List<GameObject> _gameObjectsToDestroy;

        [SetUp]
        public void SetUp()
        {
            _mockLogger = Substitute.For<LazySloth.Logger.ILogger>();
            _overlays = new List<OverlayPresenter>();
            _model = new OverlayFrameModel(_overlays, _mockLogger);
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
        public void RegisterOverlay_AddsToOverlaysList()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);

            // Act
            _model.RegisterOverlay(overlayPresenter);

            // Assert
            CollectionAssert.Contains(_overlays, overlayPresenter);
        }

        [Test]
        public void UnregisterOverlay_RemovesFromOverlaysList()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);
            _overlays.Add(overlayPresenter);

            // Act
            _model.UnregisterOverlay(overlayPresenter);

            // Assert
            CollectionAssert.DoesNotContain(_overlays, overlayPresenter);
        }

        [Test]
        public void GetOverlay_ReturnsCorrectOverlay_WhenExists()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);

            _overlays.Add(overlayPresenter);

            // Act
            var result = _model.GetOverlay<TestOverlayPresenter>();

            // Assert
            Assert.AreEqual(overlayPresenter, result);
        }

        [Test]
        public void GetOverlay_ReturnsNullAndLogsError_WhenDoesNotExist()
        {
            // Act
            var result = _model.GetOverlay<TestOverlayPresenter>();

            // Assert
            Assert.IsNull(result);
            _mockLogger.Received(1).LogError(Arg.Any<string>());
        }

        private T CreateMockOverlay<T>() where T : OverlayView
        {
            var gameObject = new GameObject(typeof(T).Name);
            _gameObjectsToDestroy.Add(gameObject);
            return gameObject.AddComponent<T>();
        }

        private class TestOverlayParameters : OverlayParameters { }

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
            public override void Show() { }

            public override void Hide() { }

            public override void HideInstant() { }
        }
    }
}