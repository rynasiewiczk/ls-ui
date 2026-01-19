namespace LazySloth.Ui.Panel
{
    using NUnit.Framework;
    using NSubstitute;
    using ILogger = Logger.ILogger;

    [TestFixture]
    public class PanelsRegistrationServiceTests
    {
        private IPanelsFrameModel _mockModel;
        private ILogger _mockLogger;
        private PanelsRegistrationService _service;

        [SetUp]
        public void SetUp()
        {
            _mockModel = Substitute.For<IPanelsFrameModel>();
            _mockLogger = Substitute.For<ILogger>();
            _service = new PanelsRegistrationService(_mockModel, _mockLogger);
        }

        [Test]
        public void RegisterProvider_ShouldRegister_WhenNotRegistered()
        {
            // Arrange
            var provider = Substitute.For<PanelViewProvider>();
            provider.ParametersType.Returns(typeof(PanelParameters));
            _mockModel.HasProvider(typeof(PanelParameters)).Returns(false);

            // Act
            _service.RegisterProvider(provider);

            // Assert
            _mockModel.Received(1).RegisterPanelProvider(provider);
            _mockLogger.DidNotReceiveWithAnyArgs().LogError(null);
        }

        [Test]
        public void RegisterProvider_ShouldLogError_WhenAlreadyRegistered()
        {
            // Arrange
            var provider = Substitute.For<PanelViewProvider>();
            provider.ParametersType.Returns(typeof(PanelParameters));
            _mockModel.HasProvider(typeof(PanelParameters)).Returns(true);

            // Act
            _service.RegisterProvider(provider);

            // Assert
            _mockModel.DidNotReceive().RegisterPanelProvider(provider);
            _mockLogger.Received(1).LogError(Arg.Any<string>());
        }

        [Test]
        public void RegisterProvider_ShouldLoadPanel_WhenLoadOnRegisterIsTrue()
        {
            // Arrange
            var provider = Substitute.For<PanelViewProvider>();
            provider.ParametersType.Returns(typeof(PanelParameters));
            provider.LoadOnRegister.Returns(true);
            _mockModel.HasProvider(typeof(PanelParameters)).Returns(false);

            // Act
            _service.RegisterProvider(provider);

            // Assert
            provider.Received(1).LoadPanel();
            _mockModel.Received(1).RegisterPanelProvider(provider);
        }

        [Test]
        public void RegisterProvider_ShouldNotLoadPanel_WhenLoadOnRegisterIsFalse()
        {
            // Arrange
            var provider = Substitute.For<PanelViewProvider>();
            provider.ParametersType.Returns(typeof(PanelParameters));
            provider.LoadOnRegister.Returns(false);
            _mockModel.HasProvider(typeof(PanelParameters)).Returns(false);

            // Act
            _service.RegisterProvider(provider);

            // Assert
            provider.DidNotReceive().LoadPanel();
            _mockModel.Received(1).RegisterPanelProvider(provider);
        }

        [Test]
        public void UnregisterProvider_ShouldUnregisterInModel()
        {
            // Arrange
            var provider = Substitute.For<PanelViewProvider>();

            // Act
            _service.UnregisterProvider(provider);

            // Assert
            _mockModel.Received(1).UnregisterPanelProvider(provider);
        }
    }
}