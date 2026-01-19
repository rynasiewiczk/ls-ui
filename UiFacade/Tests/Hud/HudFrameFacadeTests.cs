namespace LazySloth.Ui.Hud
{
    using NUnit.Framework;
    using NSubstitute;
    using System.Linq;
    using UnityEngine;
    using ILogger = Logger.ILogger;

    public class HudFrameFacadeTests
    {
        private HudFrameModel _model;
        private HudFramePresenter _mockPresenter;
        private ILogger _mockLogger;
        private HudFrameFacade _facade;

        [SetUp]
        public void SetUp()
        {
            _model = new HudFrameModel();
            _mockPresenter = Substitute.For<HudFramePresenter>(Substitute.For<IHudFrameView>());
            _mockLogger = Substitute.For<ILogger>();
            _facade = new HudFrameFacade(_model, _mockPresenter, _mockLogger);
        }

        [Test]
        public void AddHud_AddsHudToModel()
        {
            // Arrange
            var hud = Substitute.For<HudPresenter>(null as HudView);

            // Act
            _facade.AddHud(hud);

            // Assert
            Assert.Contains(hud, (System.Collections.ICollection)_model.Huds);
        }

        [Test]
        public void TryRemoveHud_RemovesHudFromModel()
        {
            // Arrange
            var hud = Substitute.For<TestHudPresenter>(null as HudView);
            _model.AddHud(hud);

            // Act
            var result = _facade.TryRemoveHud<TestHudPresenter>();

            // Assert
            Assert.IsTrue(result);
            Assert.IsFalse(_model.Huds.Contains(hud));
        }

        [Test]
        public void SetParameters_CallsSetParametersOnHud_WhenFound()
        {
            // Arrange
            var hudView = new GameObject().AddComponent<HudView>();
            var hud = Substitute.For<TestHudPresenter>(hudView);
            _model.AddHud(hud);
            var parameters = new HudParameters(true);

            // Act
            _facade.SetParameters<TestHudPresenter>(parameters);

            // Assert
            hud.Received(1).SetParameters(parameters);
        }

        [Test]
        public void SetParameters_LogsError_WhenHudNotFound()
        {
            // Arrange
            var parameters = new HudParameters(true);

            // Act
            _facade.SetParameters<TestHudPresenter>(parameters);

            // Assert
            _mockLogger.Received(1).LogError(Arg.Any<string>());
        }

        [Test]
        public void SetParametersForAllHuds_CallsSetParametersOnAllHuds()
        {
            // Arrange
            var hudView1 = new GameObject().AddComponent<HudView>();
            var hud1 = Substitute.For<TestHudPresenter>(hudView1);
            var hudView2 = new GameObject().AddComponent<HudView>();
            var hud2 = Substitute.For<AnotherTestHudPresenter>(hudView2);
            _model.AddHud(hud1);
            _model.AddHud(hud2);
            var parameters = new HudParameters(true);

            // Act
            _facade.SetParametersForAllHuds(parameters);

            // Assert
            hud1.Received(1).SetParameters(parameters);
            hud2.Received(1).SetParameters(parameters);
        }

        public abstract class TestHudPresenter : HudPresenter
        {
            protected TestHudPresenter(HudView view) : base(view) { }
        }

        public abstract class AnotherTestHudPresenter : HudPresenter
        {
            protected AnotherTestHudPresenter(HudView view) : base(view) { }
        }
    }
}