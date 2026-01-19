namespace LazySloth.Ui.Hud
{
    public interface IHudFrameView
    {
        void AddHud(HudView hud);
        bool TryRemoveHud(HudView hud);
    }
}