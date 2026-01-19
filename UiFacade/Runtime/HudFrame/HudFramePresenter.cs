namespace LazySloth.Ui.Hud
{
    public class HudFramePresenter
    {
        private readonly IHudFrameView _view;

        public HudFramePresenter(IHudFrameView view)
        {
            _view = view;
        }

        public void AddHud(HudView hud) => _view.AddHud(hud);

        public bool TryRemoveHud(HudView hud) => _view.TryRemoveHud(hud);
    }
}