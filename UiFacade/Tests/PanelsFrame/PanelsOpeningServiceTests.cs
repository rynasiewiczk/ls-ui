namespace LazySloth.Ui.Panel
{
    using System;
    using System.Reflection;
    using System.Threading.Tasks;
    using BackgroundPanel;
    using Cysharp.Threading.Tasks;
    using Hud;
    using NUnit.Framework;
    using NSubstitute;
    using ILogger = Logger.ILogger;

    [TestFixture]
    public class PanelsOpeningServiceTests
    {
        private IPanelsFrameModel _mockModel;
        private MainFramePresenter _mainPresenter;
        private BackgroundPanelFacade _background;
        private IHudFrame _hudFrame;
        private ILogger _mockLogger;
        private PanelsOpeningService _service;

        [SetUp]
        public void SetUp()
        {
            _mockModel = Substitute.For<IPanelsFrameModel>();
            _mainPresenter = new MainFramePresenter(Substitute.For<IMainFrameView>());

            var bgPanelView = Substitute.For<IBackgroundPanelView>();
            _background = Substitute.For<BackgroundPanelFacade>(Substitute.For<BackgroundPanelPresenter>(bgPanelView));

            _hudFrame = Substitute.For<IHudFrame>();
            _mockLogger = Substitute.For<ILogger>();

            _service = new PanelsOpeningService(_mockModel, _mainPresenter, _background, _hudFrame, _mockLogger);
        }

        private static MethodInfo GetGenericOpenMethod(Type serviceType)
        {
            foreach (var mi in serviceType.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (mi.Name != "OpenPanelAsync") { continue; }
                if (mi.IsGenericMethodDefinition && mi.GetParameters().Length == 1) { return mi; }
            }

            return null;
        }

        private static MethodInfo GetHideCurrentMethod(Type serviceType)
        {
            return serviceType.GetMethod("HideCurrentPanelAsync", BindingFlags.NonPublic | BindingFlags.Instance);
        }

        private static MethodInfo GetShowPanelMethod(Type serviceType)
        {
            return serviceType.GetMethod("ShowPanelAsync", BindingFlags.NonPublic | BindingFlags.Instance, null, new Type[] { typeof(PanelParameters) }, null);
        }

        private async Task InvokeOpenAsync<T>(T parameters) where T : PanelParameters
        {
            var mi = GetGenericOpenMethod(typeof(PanelsOpeningService));
            Assert.IsNotNull(mi, "Couldn't find OpenPanelAsync via reflection");
            var generic = mi.MakeGenericMethod(typeof(T));
            var result = generic.Invoke(_service, new object[] { parameters });
            var task = (UniTask)result;
            await task.AsTask().ConfigureAwait(false);
        }

        private async Task InvokeHideCurrentAsync()
        {
            var mi = GetHideCurrentMethod(typeof(PanelsOpeningService));
            Assert.IsNotNull(mi, "Couldn't find HideCurrentPanelAsync via reflection");
            var result = mi.Invoke(_service, Array.Empty<object>());
            var task = (UniTask)result;
            await task.AsTask().ConfigureAwait(false);
        }

        private async Task InvokeShowPanelAsync(PanelParameters parameters)
        {
            var mi = GetShowPanelMethod(typeof(PanelsOpeningService));
            Assert.IsNotNull(mi, "Couldn't find ShowPanelAsync(PanelParameters) via reflection");
            var result = mi.Invoke(_service, new object[] { parameters });
            var task = (UniTask)result;
            await task.AsTask().ConfigureAwait(false);
        }

        private class TestPanelParameters : PanelParameters
        {
            public TestPanelParameters() : base(PanelSettings.CreateDefault()) { }
        }

        [Test]
        public async Task OpenPanel_WhenCreatePanelReturnsNull_LogsWarning()
        {
            // Arrange
            _mockModel.CreatePanel(Arg.Any<PanelParameters>()).Returns((PanelFacade)null);

            // Act
            await InvokeOpenAsync(new TestPanelParameters());

            // Assert
            _mockLogger.Received(1).LogWarning(Arg.Any<string>());
        }

        [Test]
        public async Task CloseCurrentPanel_WhenNoCurrent_LogsWarning()
        {
            // Arrange
            _mockModel.TryGetCurrentPanel(out _).Returns(x => { x[0] = null; return false; });

            // Act
            await InvokeHideCurrentAsync();

            // Assert
            _mockLogger.Received(1).LogWarning("Failed to get current panel");
        }

        [Test]
        public async Task ShowPanel_WhenCreatePanelReturnsNull_LogsWarning()
        {
            // Arrange
            _mockModel.CreatePanel(Arg.Any<PanelParameters>()).Returns((PanelFacade)null);

            // Act
            await InvokeShowPanelAsync(new TestPanelParameters());

            // Assert
            _mockLogger.Received(1).LogWarning(Arg.Any<string>());
        }
    }
}