namespace LazySloth.Ui
{
    using Logger;
    using Overlay;

    public class OverlayFrameService
    {
        private readonly OverlayFrameModel _frameModel;

        public OverlayFrameService(OverlayFrameModel frameModel)
        {
            _frameModel = frameModel;
        }

        public virtual void ShowOverlay<T>() where T : OverlayPresenter
        {
            var overlay = GetOverlay<T>();
            overlay?.Show();
        }

        public virtual void ShowOverlay<TOverlay, TParameters>(TParameters parameters)
            where TOverlay : OverlayPresenter<TParameters>
            where TParameters : OverlayParameters
        {
            var overlay = GetOverlay<TOverlay>();
            if (overlay == null)
            {
                return;
            }

            overlay.SetParameters(parameters);
            overlay.Show();
        }

        public virtual void HideOverlay<T>() where T : OverlayPresenter
        {
            var overlay = GetOverlay<T>();
            overlay?.Hide();
        }

        public virtual void RegisterOverlay(OverlayPresenter overlay)
        {
            _frameModel.RegisterOverlay(overlay);
            overlay.Hide();
        }

        public virtual void UnregisterOverlay(OverlayPresenter overlay) => _frameModel.UnregisterOverlay(overlay);

        private T GetOverlay<T>() where T : OverlayPresenter => _frameModel.GetOverlay<T>();
    }
}