namespace LazySloth.Ui.Panel
{
    using System;
    using BackgroundPanel;
    using Zenject;

    public class BackButtonClosePanelSystem : IInitializable, IDisposable
    {
        private readonly IPanelsFrameModel _model;
        private readonly IPanelsOpeningService _openingService;
        private readonly BackgroundPanelFacade _background;

        public BackButtonClosePanelSystem(
            IPanelsFrameModel model,
            IPanelsOpeningService openingService,
            BackgroundPanelFacade background
            )
        {
            _model = model;
            _openingService = openingService;
            _background = background;
        }

        public void Initialize() => _background.OnButtonClick.Subscribe(TryCloseCurrentPanel);

        public void Dispose() => _background.OnButtonClick.Unsubscribe(TryCloseCurrentPanel);

        private void TryCloseCurrentPanel()
        {
            var hasCurrentPanel = _model.TryGetCurrentPanel(out var panel);
            if (!hasCurrentPanel || !panel.PanelSettings.IsClosableByBackgroundClick) { return; }

            _openingService.ClosePanel(panel);
        }
    }
}