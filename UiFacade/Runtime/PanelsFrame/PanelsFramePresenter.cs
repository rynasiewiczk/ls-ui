namespace LazySloth.Ui.Panel
{
    using BackgroundPanel;

    /// <summary>
    /// This is the centralized access point for all UI things.
    /// All your calls should be directed at this.
    /// </summary>
    public class PanelsFramePresenter
    {
        private readonly PanelsFrameView _view;
        private readonly BackgroundPanelFacade _backgroundPanel;

        public PanelsFramePresenter(
            PanelsFrameView view, //todo: The view should be created from a factory and accessible from here only.
                                  //Don't inject it in other places
                                  BackgroundPanelFacade backgroundPanel
        )
        {
            _view = view;
            _backgroundPanel = backgroundPanel;
        }

        public virtual void PutPanelInContainer(PanelView panel, bool worldPositionStays) => _view.PutPanelInContainer(panel, worldPositionStays);
    }
}