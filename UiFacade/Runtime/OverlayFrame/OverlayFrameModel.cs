namespace LazySloth.Ui.Overlay
{
    using System.Collections.Generic;
    using Logger;

    public class OverlayFrameModel
    {
        private readonly List<OverlayPresenter> _overlays;
        private readonly ILogger _logger;

        public OverlayFrameModel(List<OverlayPresenter> overlays, ILogger logger)
        {
            _overlays = overlays;
            _logger = logger;
        }

        public virtual void RegisterOverlay(OverlayPresenter overlay) => _overlays.Add(overlay);

        public virtual void UnregisterOverlay(OverlayPresenter overlay) => _overlays.Remove(overlay);

        public virtual T GetOverlay<T>() where T : OverlayPresenter
        {
            foreach (var overlay in _overlays)
            {
                if (overlay is T overlayController)
                {
                    return overlayController;
                }
            }

            _logger.LogError($"There was no overlay with type: {typeof(T)}");
            return null;
        }
    }
}