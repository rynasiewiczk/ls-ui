namespace LazySloth.Ui.Hud
{
    using Logger;

    public interface IHudFrame
    {
        void AddHud<T>(T presenter) where T : HudPresenter;
        bool TryRemoveHud<T>() where T : HudPresenter;
        void SetParameters<T>(HudParameters parameters) where T : HudPresenter;
        void SetParametersForAllHuds(HudParameters parameters);
    }

    public class HudFrameFacade : IHudFrame
    {
        private readonly HudFrameModel _model;
        private readonly HudFramePresenter _presenter;
        private readonly ILogger  _logger;

        public HudFrameFacade(
            HudFrameModel model,
            HudFramePresenter presenter,
            ILogger logger
            )
        {
            _model = model;
            _presenter = presenter;
            _logger = logger;
        }

        public void AddHud<T>(T hud) where T : HudPresenter => _model.AddHud(hud);

        public bool TryRemoveHud<T>() where T : HudPresenter  => _model.TryRemoveHud<T>();

        public void SetParameters<T>(HudParameters parameters) where T : HudPresenter
        {
            if (_model.TryGetHud<T>(out var hud))
            {
                hud.SetParameters(parameters);
            }

            _logger.LogError($"Failed to get hud of type {typeof(T).Name}");
        }

        public void SetParametersForAllHuds(HudParameters parameters)
        {
            foreach (var hud in _model.Huds)
            {
                hud.SetParameters(parameters);
            }
        }
    }
}