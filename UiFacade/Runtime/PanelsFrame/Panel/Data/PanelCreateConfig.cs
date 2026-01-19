namespace LazySloth.Ui.Panel
{
    public class PanelCreateConfig
    {
        public PanelParameters Parameters { get; }
        public PanelSettings PanelSettings => Parameters.Settings;
        public PanelViewProvider ViewProvider { get; }

        public PanelCreateConfig(PanelParameters parameters, PanelViewProvider viewProvider)
        {
            Parameters = parameters;
            ViewProvider = viewProvider;
        }
    }
}