namespace LazySloth.Ui.Overlay
{
    public interface IOverlayFrame
    {
        public void ShowOverlay<T>() where T : OverlayPresenter;
        public void ShowOverlay<TOverlay, TParameters>(TParameters parameters) where TOverlay : OverlayPresenter<TParameters> where TParameters : OverlayParameters;
        public void HideOverlay<T>() where T : OverlayPresenter;
        public void RegisterOverlay(OverlayPresenter overlay);
        public void UnregisterOverlay(OverlayPresenter overlay);
    }

    public class OverlayFrameFacade : IOverlayFrame
    {
        private readonly OverlayFrameService _frameService;

        public OverlayFrameFacade(OverlayFrameService frameService)
        {
            _frameService = frameService;
        }

        public void ShowOverlay<T>() where T : OverlayPresenter => _frameService.ShowOverlay<T>();

        public void ShowOverlay<TOverlay, TParameters>(TParameters parameters)
            where TOverlay : OverlayPresenter<TParameters> where TParameters : OverlayParameters => _frameService.ShowOverlay<TOverlay, TParameters>(parameters);

        public void HideOverlay<T>() where T : OverlayPresenter => _frameService.HideOverlay<T>();

        public void RegisterOverlay(OverlayPresenter overlay) => _frameService.RegisterOverlay(overlay);

        public void UnregisterOverlay(OverlayPresenter overlay) => _frameService.UnregisterOverlay(overlay);
    }
}