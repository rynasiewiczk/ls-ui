namespace LazySloth.Ui.Overlay
{
    using NUnit.Framework;
    using UnityEngine;
    using System.Collections.Generic;

    public class OverlayPresenterTests
    {
        private TestOverlayView _mockView;
        private TestOverlayPresenter _presenter;
        private List<GameObject> _gameObjectsToDestroy;

        [SetUp]
        public void SetUp()
        {
            _gameObjectsToDestroy = new List<GameObject>();
            var gameObject = new GameObject("TestOverlayView");
            _gameObjectsToDestroy.Add(gameObject);
            _mockView = gameObject.AddComponent<TestOverlayView>();
            _presenter = new TestOverlayPresenter(_mockView);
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
        public void Show_CallsViewShow()
        {
            // Act
            _presenter.Show();

            // Assert
            Assert.IsTrue(_mockView.WasShowCalled);
        }

        [Test]
        public void Hide_CallsViewHide()
        {
            // Act
            _presenter.Hide();

            // Assert
            Assert.IsTrue(_mockView.WasHideCalled);
        }

        [Test]
        public void SetParameters_CallsViewSetParameters()
        {
            // Arrange
            var parameters = new TestOverlayParameters();

            // Act
            _presenter.SetParameters(parameters);

            // Assert
            Assert.AreEqual(parameters, _mockView.Parameters);
        }

        private class TestOverlayParameters : OverlayParameters { }

        private class TestOverlayView : OverlayView<TestOverlayParameters>
        {
            public bool WasShowCalled { get; private set; }
            public bool WasHideCalled { get; private set; }
            public TestOverlayParameters Parameters => _parameters;

            public override void Show() => WasShowCalled = true;
            public override void Hide() => WasHideCalled = true;
            public override void HideInstant() => WasHideCalled = true;
        }

        private class TestOverlayPresenter : OverlayPresenter<TestOverlayParameters>
        {
            private readonly OverlayView<TestOverlayParameters> _view;

            public TestOverlayPresenter(OverlayView<TestOverlayParameters> view)
            {
                _view = view;
            }

            protected override OverlayView<TestOverlayParameters> GetView() => _view;
        }
    }
}