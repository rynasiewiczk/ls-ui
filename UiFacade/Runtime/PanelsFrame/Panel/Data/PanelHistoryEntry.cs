namespace LazySloth.Ui.Panel
{
    public struct PanelHistoryEntry
    {
        public PanelParameters PanelParameters { get; }

        public PanelHistoryEntry(PanelParameters panelParameters)
        {
            PanelParameters = panelParameters;
        }
    }
}