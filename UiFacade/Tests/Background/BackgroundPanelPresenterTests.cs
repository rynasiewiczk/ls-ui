namespace LazySloth.Ui.Background
{
    using BackgroundPanel;
    using NUnit.Framework;
    using NSubstitute;
    using UnityEngine;
    using Observable;

    public class BackgroundPanelPresenterTests
    {
        private IBackgroundPanelView _mockView;
        private BackgroundPanelPresenter _presenter;
        private IObservableEvent _mockObservableEvent;

        [SetUp]
        public void SetUp()
        {
            _mockObservableEvent = Substitute.For<IObservableEvent>();
            _mockView = Substitute.For<IBackgroundPanelView>();
            _mockView.OnButtonClick.Returns(_mockObservableEvent);

            _presenter = new BackgroundPanelPresenter(_mockView);
        }

        [Test]
        public void Constructor_InitializesWithView()
        {
            // Assert
            Assert.IsNotNull(_presenter);
        }

        [Test]
        public void Initialize_CallsHideImmediateOnView()
        {
            // Act
            _presenter.Initialize();

            // Assert
            _mockView.Received(1).HideImmediate();
        }

        [Test]
        public void OnButtonClick_ReturnsViewOnButtonClick()
        {
            // Act
            var result = _presenter.OnButtonClick;

            // Assert
            Assert.AreEqual(_mockObservableEvent, result);
        }

        [Test]
        public void IsActive_ReturnsViewIsActive_WhenTrue()
        {
            // Arrange
            _mockView.IsActive.Returns(true);

            // Act
            var result = _presenter.IsActive;

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void IsActive_ReturnsViewIsActive_WhenFalse()
        {
            // Arrange
            _mockView.IsActive.Returns(false);

            // Act
            var result = _presenter.IsActive;

            // Assert
            Assert.IsFalse(result);
        }

        //mind that this test doesn't use instances from SetUp
        [Test]
        public void Show_SetsSiblingIndexCorrectly_WhenTargetIsLastChild()
        {
            // Arrange
            var parentGameObject = new GameObject();

            var childGameObject1 = new GameObject();
            childGameObject1.transform.SetParent(parentGameObject.transform);
            var childGameObject2 = new GameObject();
            childGameObject2.transform.SetParent(parentGameObject.transform);
            var childGameObject3 = new GameObject();
            childGameObject3.transform.SetParent(parentGameObject.transform);

            var viewGameObject = new GameObject("view1");
            var view = viewGameObject.AddComponent<BackgroundPanelView>();
            var presenter = new BackgroundPanelPresenter(view);

            // Act

            presenter.Show(childGameObject3.transform);

            // Assert
            Assert.AreEqual(presenter.GetSiblingIndex(), 2);
            Assert.AreEqual(parentGameObject.transform.childCount, 4);
        }

        [Test]
        public void SetParent_SetsParentOnViewTransform()
        {
            // Arrange
            var gameObject = new GameObject();
            var parent = gameObject.transform;

            // Act
            _presenter.SetParent(parent);

            // Assert
            //_mockViewTransform.Received(1).SetParent(mockParent, false);
            _presenter.IsActive.Returns(true);

            parent.gameObject.SetActive(false);
            _presenter.IsActive.Returns(false);
        }
    }
}