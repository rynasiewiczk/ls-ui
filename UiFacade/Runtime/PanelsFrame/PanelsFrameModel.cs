namespace LazySloth.Ui.Panel
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using JetBrains.Annotations;
    using ModestTree;
    using UnityEngine;

    public interface IPanelsFrameModel
    {
        bool TryGetCurrentPanel(out PanelFacade panel);
        bool HasProvider(Type parametersType);
        [CanBeNull] PanelFacade CreatePanel(PanelParameters parameters);
        void RegisterPanelProvider(PanelViewProvider viewProvider);
        void UnregisterPanelProvider(PanelViewProvider viewProvider);
        void SetCurrentPanel(PanelFacade panelOrNull);
        void PushHistory(PanelHistoryEntry entry);
        PanelHistoryEntry PopHistory();
        void Enqueue(PanelHistoryEntry entry);
        PanelHistoryEntry Dequeue();
        bool IsQueueEmpty();
        bool IsQueueNotEmpty();
        bool IsHistoryEmpty();
        bool IsHistoryNotEmpty();
        PanelHistoryEntry DequeuePanel();
    }

    public class PanelsFrameModel : IPanelsFrameModel
    {
        private readonly PanelFacade.Factory _panelFactory;
        private readonly List<PanelViewProvider> _registeredProviders = new();
        private readonly Queue<PanelHistoryEntry> _panelsQueue = new();
        private readonly Stack<PanelHistoryEntry> _panelsHistory = new();

        [CanBeNull] private PanelFacade _currentPanel;

        public PanelsFrameModel(PanelFacade.Factory panelFactory)
        {
            _panelFactory = panelFactory;
        }

        public bool HasProvider(Type parametersType) => _registeredProviders.Any(kv => kv.ParametersType == parametersType);

        public bool TryGetCurrentPanel(out PanelFacade panel)
        {
            panel = _currentPanel;
            return panel != null;
        }

        public PanelFacade CreatePanel(PanelParameters parameters)
        {
            var provider = _registeredProviders.FirstOrDefault(kv => kv.ParametersType == parameters.GetType());
            if (provider == null) { return null; }

            var createConfig = new PanelCreateConfig(parameters, provider);
            var presenter = _panelFactory.Create(createConfig);
            return presenter;
        }

        public void RegisterPanelProvider(PanelViewProvider viewProvider) => _registeredProviders.Add(viewProvider);

        public void UnregisterPanelProvider(PanelViewProvider viewProvider)
        {
            if (!_registeredProviders.Remove(viewProvider))
            {
                Debug.LogError($"[AUILayerController] Panel provider not registered for: {viewProvider.ParametersType}");
            }
        }

        public virtual void SetCurrentPanel(PanelFacade panelOrNull) => _currentPanel = panelOrNull;

        public virtual void PushHistory(PanelHistoryEntry entry) => _panelsHistory.Push(entry);

        public virtual PanelHistoryEntry PopHistory() => _panelsHistory.Pop();

        public virtual void Enqueue(PanelHistoryEntry entry) => _panelsQueue.Enqueue(entry);

        public virtual PanelHistoryEntry Dequeue() => _panelsQueue.Dequeue();

        public virtual bool IsQueueEmpty() => _panelsQueue.IsEmpty();

        public virtual bool IsQueueNotEmpty() => !IsQueueEmpty();

        public virtual bool IsHistoryEmpty() => _panelsHistory.IsEmpty();

        public virtual bool IsHistoryNotEmpty() => !_panelsHistory.IsEmpty();

        public virtual PanelHistoryEntry DequeuePanel() => _panelsQueue.Dequeue();
    }
}