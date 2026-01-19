namespace LazySloth.Ui.Panel
{
    using Zenject;

    public class PanelsFrameFacade : Kernel
    {
        private readonly IPanelsFrameModel _model;
        private readonly IPanelsOpeningService _openingService;

        public PanelsFrameFacade(IPanelsFrameModel model, IPanelsOpeningService openingService)
        {
            _model = model;
            _openingService = openingService;
        }

        public void OpenPanel<T>(T parameters) where T : PanelParameters => _openingService.OpenPanel(parameters);

        public void ClosePanel(PanelFacade panel) => _openingService.ClosePanel(panel);

        public void CloseCurrentPanel() => _openingService.CloseCurrentPanel();

        public bool TryGetCurrentPanel(out PanelFacade panel) => _model.TryGetCurrentPanel(out panel);
    }
}