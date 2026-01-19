namespace LazySloth.Ui.Hud
{
    using System.Collections.Generic;
    using System.Linq;

    public class HudFrameModel
    {
        private readonly List<HudPresenter> _huds = new();

        public IReadOnlyList<HudPresenter> Huds => _huds;

        public void AddHud<T>(T presenter) where T : HudPresenter => _huds.Add(presenter);

        public bool TryRemoveHud<T>() where T : HudPresenter
        {
            if (_huds.All(x => x is not T)) { return false; }

            var hud = _huds.First(x => x is T);
            _huds.Remove(hud);
            return true;
        }

        public bool TryGetHud<T>(out T presenter) where T : HudPresenter
        {
            var hud = _huds.FirstOrDefault(x => x is T);
            if (hud is T hudPresenter)
            {
                presenter = hudPresenter;
                return true;
            }

            presenter = null;
            return false;
        }
    }
}