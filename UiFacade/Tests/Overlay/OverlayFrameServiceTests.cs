namespace LazySloth.Ui.Overlay
{
    using NUnit.Framework;
    using NSubstitute;
    using UnityEngine;
    using System.Collections.Generic;
    using ILogger = Logger.ILogger;

    public class OverlayFrameServiceTests
    {
        private OverlayFrameModel _mockModel;
        private OverlayFrameService _service;
        private List<GameObject> _gameObjectsToDestroy;

        [SetUp]
        public void SetUp()
        {
            var mockLogger = Substitute.For<ILogger>();
            _mockModel = Substitute.For<OverlayFrameModel>(new List<OverlayPresenter>(), mockLogger);
            _service = new OverlayFrameService(_mockModel);
            _gameObjectsToDestroy = new List<GameObject>();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _gameObjectsToDestroy)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
        }

        [Test]
        public void ShowOverlay_CallsShowOnOverlay()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);
            _mockModel.GetOverlay<TestOverlayPresenter>().Returns(overlayPresenter);

            // Act
            _service.ShowOverlay<TestOverlayPresenter>();

            // Assert
            Assert.IsTrue(overlayView.WasShowCalled);
        }

        [Test]
        public void ShowOverlay_WithParameters_SetsParametersAndCallsShow()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayViewWithParameters>();
            var overlayPresenter = new TestOverlayWithParametersPresenter(overlayView);

            var parameters = new TestOverlayParameters();
            _mockModel.GetOverlay<TestOverlayWithParametersPresenter>().Returns(overlayPresenter);

            // Act
            _service.ShowOverlay<TestOverlayWithParametersPresenter, TestOverlayParameters>(parameters);

            // Assert
            Assert.AreEqual(parameters, overlayView.Parameters);
            Assert.IsTrue(overlayView.WasShowCalled);
        }

        [Test]
        public void HideOverlay_CallsHideOnOverlay()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);

            _mockModel.RegisterOverlay(overlayPresenter);
            _mockModel.GetOverlay<TestOverlayPresenter>().Returns(overlayPresenter);

            // Act
            _service.HideOverlay<TestOverlayPresenter>();

            // Assert
            Assert.IsTrue(overlayView.WasHideCalled);
            Assert.IsFalse(overlayPresenter.IsActive());
        }

        [Test]
        public void RegisterOverlay_RegistersInModelAndDeactivatesGameObject()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);

            // Act
            _service.RegisterOverlay(overlayPresenter);

            // Assert
            _mockModel.Received(1).RegisterOverlay(overlayPresenter);
            Assert.IsFalse(overlayPresenter.IsActive());
        }

        [Test]
        public void UnregisterOverlay_UnregistersFromModel()
        {
            // Arrange
            var overlayView = CreateMockOverlay<TestOverlayView>();
            var overlayPresenter = new TestOverlayPresenter(overlayView);

            // Act
            _service.UnregisterOverlay(overlayPresenter);

            // Assert
            _mockModel.Received(1).UnregisterOverlay(overlayPresenter);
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
            public bool WasShowCalled { get; private set; }
            public bool WasHideCalled { get; private set; }

            public override void Show()
            {
                WasShowCalled = true;
                gameObject.SetActive(true);
            }

            public override void Hide()
            {
                WasHideCalled = true;
                gameObject.SetActive(false);
            }

            public override void HideInstant()
            {
                WasHideCalled = true;
                gameObject.SetActive(false);
            }
        }

        private class TestOverlayParameters : OverlayParameters { }

        private class TestOverlayWithParametersPresenter : OverlayPresenter<TestOverlayParameters>
        {
            private readonly TestOverlayViewWithParameters _view;

            public TestOverlayWithParametersPresenter(TestOverlayViewWithParameters view)
            {
                _view = view;
            }

            protected override OverlayView<TestOverlayParameters> GetView() => _view;
        }

        private class TestOverlayViewWithParameters : OverlayView<TestOverlayParameters>
        {
            public bool WasShowCalled { get; private set; }
            public TestOverlayParameters Parameters => _parameters;

            public override void Show()
            {
                WasShowCalled = true;
                gameObject.SetActive(true);
            }

            public override void Hide() => gameObject.SetActive(false);

            public override void HideInstant() => gameObject.SetActive(false);
        }
    }
}