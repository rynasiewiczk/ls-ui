namespace LazySloth.Ui.Hud
{
    public abstract class HudPresenter
    {
        private readonly HudView _view;

        protected HudPresenter(HudView view)
        {
            _view = view;
        }

        public void SetParameters(HudParameters parameters) => _view.SetParameters(parameters);

        public void MoveAllElementsToBottom() => _view.MoveAllElementsToBottom();
    }
}