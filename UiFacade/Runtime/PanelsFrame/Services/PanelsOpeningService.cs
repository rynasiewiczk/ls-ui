namespace LazySloth.Ui.Panel
{
    using System;
    using BackgroundPanel;
    using Cysharp.Threading.Tasks;
    using Hud;
    using Observable;
    using UnityEngine;
    using ILogger = Logger.ILogger;

    public interface IPanelsOpeningService
    {
        IReadOnlyObservableEvent<Type> OnPanelOpen { get; }
        IReadOnlyObservableEvent<Type> OnPanelClose { get; }
        void CloseCurrentPanel();
        void ClosePanel(PanelFacade panel);
        void OpenPanel<T>(T parameters) where T : PanelParameters;
    }

    public class PanelsOpeningService : IPanelsOpeningService
    {
        private readonly IPanelsFrameModel _model;
        private readonly MainFramePresenter _mainFramePresenter;
        private readonly BackgroundPanelFacade _background;
        private readonly IHudFrame _hudFrameFacade;
        private readonly ILogger _logger;

        private readonly ObservableEvent<Type> _onPanelOpen = new();
        private readonly ObservableEvent<Type> _onPanelClose = new();

        public IReadOnlyObservableEvent<Type> OnPanelOpen => _onPanelOpen;
        public IReadOnlyObservableEvent<Type> OnPanelClose => _onPanelClose;

        public PanelsOpeningService(
            IPanelsFrameModel model,
            MainFramePresenter mainFramePresenter,
            BackgroundPanelFacade background,
            IHudFrame hudFrameFacade,
            ILogger logger
        )
        {
            _model = model;
            _mainFramePresenter = mainFramePresenter;
            _background = background;
            _hudFrameFacade = hudFrameFacade;
            _logger = logger;
        }

        public void CloseCurrentPanel() => HideCurrentPanelAsync().Forget();


        public void ClosePanel(PanelFacade panel) => HidePanelAsync(panel).Forget();

        private async UniTask HideCurrentPanelAsync()
        {
            if (!_model.TryGetCurrentPanel(out var currentPanel))
            {
                _logger.LogWarning("Failed to get current panel");
                return;
            }

            await HidePanelAsync(currentPanel);
        }

        private async UniTask HidePanelAsync(PanelFacade panel)
        {
            if (_model.TryGetCurrentPanel(out var currentPanel) && panel.ParametersType == currentPanel.ParametersType)
            {
                SetInputLock(true);
                _model.PopHistory();
                _model.SetCurrentPanel(null);
                await panel.HideAsync();

                HideBackground();
                SetInputLock(false);

                _onPanelClose.Fire(panel.ParametersType);

                if (_model.IsQueueNotEmpty()) { await ShowNextInQueueAsync(); }
                else if (_model.IsHistoryNotEmpty()) { await ShowPreviousInHistoryAsync(); }
            }
            else
            {
                var current = currentPanel != null ? currentPanel.ParametersType.ToString() : "current is null";
                var log = $"[UI] Hide requested on parameters {panel.ParametersType} but that's not the currently open one ({current})! Ignoring request.";
                Debug.LogError(log);
            }

            return;

            void HideBackground() => _background.Hide();

            async UniTask ShowPreviousInHistoryAsync()
            {
                if (_model.IsHistoryNotEmpty())
                {
                    Debug.Log("Show previous in history");
                    var popPanel = _model.PopHistory();
                    await ShowPanelAsync(popPanel.PanelParameters);
                }
            }

            async UniTask ShowNextInQueueAsync()
            {
                Debug.Assert(_model.IsQueueNotEmpty(), "we expect to have some queue here");
                Debug.Log("Show next in queue");
                var dequeuedPanel = _model.DequeuePanel();
                await ShowPanelAsync(dequeuedPanel.PanelParameters);
            }
        }

        public void OpenPanel<T>(T parameters) where T : PanelParameters => OpenPanelAsync(parameters).Forget();

        private async UniTask OpenPanelAsync<T>(T parameters) where T : PanelParameters
        {
            var panel = _model.CreatePanel(parameters);
            if (panel == null)
            {
                _logger.LogWarning($"Failed to get panel for parameters: ${parameters.Type}");
                return;
            }

            if (_model.TryGetCurrentPanel(out var currentPanel))
            {
                var panelParametersType = typeof(T);
                var shouldEnqueue = (currentPanel.ParametersType == panelParametersType && panel.PanelSettings.EnqueueWhenSameIsOpen)
                                    || panel.PanelSettings.EnqueueWhenOtherIsOpen;
                if (shouldEnqueue)
                {
                    EnqueuePanel();
                    return;
                }

                //assume that you want to stack the same panels, not closing them
                if (panel.PanelSettings.CloseCurrentPanelOnOpen)
                {
                    var currentType = currentPanel.ParametersType;
                    await HidePanelAsync(currentPanel);

                    //we never want to open the same panel again
                    if (currentType == panelParametersType) { return; }
                }

                //ignore all calls to open the same panel, handle it on your end
                if (currentPanel.ParametersType == panelParametersType) { return; }
            }

            await ShowPanelAsync(parameters);
            return;

            void EnqueuePanel()
            {
                var historyEntry = new PanelHistoryEntry(parameters);
                _model.Enqueue(historyEntry);
            }
        }

        private async UniTask ShowPanelAsync(PanelParameters parameters)
        {
            var panel = _model.CreatePanel(parameters);
            if (panel == null)
            {
                _logger.LogWarning($"Failed to get panel of type: ${parameters.GetType()}. Panel is not registered");
                return;
            }

            var panelEntry = new PanelHistoryEntry(parameters);
            await ShowPanelAsync(panelEntry);
        }

        private async UniTask ShowPanelAsync(PanelHistoryEntry panelEntry)
        {
            SetInputLock(true);
            var panel = _model.CreatePanel(panelEntry.PanelParameters);
            if (panel == null)
            {
                _logger.LogWarning($"Failed to get panel of type: ${panelEntry.PanelParameters.GetType()}. Panel is not registered");
                return;
            }

            if (panelEntry.PanelParameters.HudOnShowParameters != null) { _hudFrameFacade.SetParametersForAllHuds(panelEntry.PanelParameters.HudOnShowParameters); }

            if (_model.TryGetCurrentPanel(out var currentPanel) && panel.ParametersType == currentPanel.ParametersType)
            {
                Debug.LogWarning(
                    $"[WindowUILayer] The requested WindowId ({currentPanel}) is already open! This will add a duplicate to the "
                    + "history and might cause inconsistent behaviour. It is recommended that if you need to open the same"
                    + "panel multiple times (eg: when implementing a warning message pop-up), it closes itself upon the player input" +
                    "that triggers the continuation of the flow.");
            }
            else if (currentPanel != null && currentPanel.PanelSettings.HideOnForegroundLost) { await currentPanel.HideAsync(); }

            _model.PushHistory(panelEntry);
            await panel.SetAsLastSiblingAsync();

            if (panel.PanelSettings.ShowBackground) { ShowBackground(panel.Root); }

            _model.SetCurrentPanel(panel);
            _onPanelOpen.Fire(panel.ParametersType);

            if (!panel.IsVisible) { await panel.ShowAsync(panelEntry.PanelParameters); }

            SetInputLock(false);
            return;

            void ShowBackground(Transform target) => _background.Show(target);
        }

        private void SetInputLock(bool locked) => _mainFramePresenter.SetInputLock(locked);
    }
}