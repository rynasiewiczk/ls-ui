namespace LazySloth.Ui.Hud
{
    using NUnit.Framework;
    using NSubstitute;
    using UnityEngine;

    public class HudFramePresenterTests
    {
        private IHudFrameView _mockView;
        private HudFramePresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _mockView = Substitute.For<IHudFrameView>();
            _presenter = new HudFramePresenter(_mockView);
        }

        [Test]
        public void AddHud_CallsAddHudOnView()
        {
            // Arrange
            var hudGameObject = new GameObject("HudView");
            var hud = hudGameObject.AddComponent<HudView>();

            // Act
            _presenter.AddHud(hud);

            // Assert
            _mockView.Received(1).AddHud(hud);
            
            Object.DestroyImmediate(hudGameObject);
        }

        [Test]
        public void TryRemoveHud_CallsTryRemoveHudOnView_AndReturnsTrue()
        {
            // Arrange
            var hudGameObject = new GameObject("HudView");
            var hud = hudGameObject.AddComponent<HudView>();
            _mockView.TryRemoveHud(hud).Returns(true);

            // Act
            var result = _presenter.TryRemoveHud(hud);

            // Assert
            _mockView.Received(1).TryRemoveHud(hud);
            Assert.IsTrue(result);
            
            Object.DestroyImmediate(hudGameObject);
        }

        [Test]
        public void TryRemoveHud_CallsTryRemoveHudOnView_AndReturnsFalse()
        {
            // Arrange
            var hudGameObject = new GameObject("HudView");
            var hud = hudGameObject.AddComponent<HudView>();
            _mockView.TryRemoveHud(hud).Returns(false);

            // Act
            var result = _presenter.TryRemoveHud(hud);

            // Assert
            _mockView.Received(1).TryRemoveHud(hud);
            Assert.IsFalse(result);
            
            Object.DestroyImmediate(hudGameObject);
        }
    }
}