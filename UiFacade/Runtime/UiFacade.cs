namespace LazySloth.Ui
{
    using Hud;
    using Panel;
    using Zenject;

    public class UiFacade : Kernel
    {
        private readonly PanelsFrameFacade _panelsFrame;
        private readonly IHudFrame _hudFrame;

        public UiFacade(
            PanelsFrameFacade panelsFrame,
            IHudFrame hudFrame
        )
        {
            _panelsFrame = panelsFrame;
            _hudFrame = hudFrame;
        }

        public void OpenPanel<T>(T parameters) where T : PanelParameters => _panelsFrame.OpenPanel(parameters);

        public void ClosePanel(PanelFacade panel) => _panelsFrame.ClosePanel(panel);

        public void CloseCurrentPanel() => _panelsFrame.CloseCurrentPanel();

        public bool IsAnyPanelOpen() => _panelsFrame.TryGetCurrentPanel(out _);

        public void SetParametersForAllHuds(HudParameters parameters) => _hudFrame.SetParametersForAllHuds(parameters);
    }
}