namespace LazySloth.Ui
{
    public class MainFramePresenter
    {
        private readonly IMainFrameView _view;

        public MainFramePresenter(IMainFrameView view)
        {
            _view = view;
        }

        public void SetInputLock(bool isLocked) => _view.SetInputLock(isLocked);
    }
}