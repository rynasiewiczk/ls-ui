namespace LazySloth.Ui.Overlay
{
    public abstract class OverlayPresenter
    {
        public abstract void Show();
        public abstract void Hide();
        public abstract void HideInstant();
    }

    public abstract class OverlayPresenter<T> : OverlayPresenter where T : OverlayParameters
    {
        protected abstract OverlayView<T> GetView();

        public virtual bool IsActive() => GetView().IsActive;

        public override void Show() => GetView().Show();

        public override void Hide() => GetView().Hide();
        public override void HideInstant() => GetView().HideInstant();

        public virtual void SetParameters(T parameters) => GetView().SetParameters(parameters);
    }
}