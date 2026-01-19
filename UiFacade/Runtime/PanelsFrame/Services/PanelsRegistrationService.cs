namespace LazySloth.Ui.Panel
{
    using ILogger = Logger.ILogger;

    public interface IPanelsRegistrationService
    {
        void RegisterProvider(PanelViewProvider viewProvider);
        void UnregisterProvider(PanelViewProvider viewProvider);
    }

    public class PanelsRegistrationService : IPanelsRegistrationService
    {
        private readonly IPanelsFrameModel _model;
        private readonly ILogger _logger;

        public PanelsRegistrationService(
            IPanelsFrameModel model,
            ILogger logger)
        {
            _model = model;
            _logger = logger;
        }

        public void RegisterProvider(PanelViewProvider viewProvider)
        {
            if (_model.HasProvider(viewProvider.ParametersType))
            {
                _logger.LogError("[UiMainFrame] Panel for parameters is already registered. ParametersType: " + viewProvider.ParametersType.ToString());
                return;
            }

            if (viewProvider.LoadOnRegister)
            {
                viewProvider.LoadPanel();
            }

            _model.RegisterPanelProvider(viewProvider);
        }

        public void UnregisterProvider(PanelViewProvider viewProvider) => _model.UnregisterPanelProvider(viewProvider);
    }
}