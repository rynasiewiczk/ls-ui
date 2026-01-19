namespace LazySloth.Ui.Panel
{
    using System;
    using System.Threading;
    using Cysharp.Threading.Tasks;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [Serializable]
    public class InstancePanelViewProvider : PanelViewProvider
    {
        [SerializeField, Required] private PanelView _panel;

        public override bool HasInstance => true;
        public override Type ParametersType => _panel.ParametersType;

        public override UniTask<PanelView> GetPanelViewAsync(CancellationToken ct)=> UniTask.FromResult(_panel);

        public override void LoadPanel() => _panel.HideAsync(false).Forget();
    }

    [Serializable]
    public class InstancePanelViewProvider<TView, TParameters> : PanelViewProvider
        where TView : PanelView<TParameters>
        where TParameters : PanelParameters
    {
        [SerializeField, Required] private TView _panel;

        public Type PanelType => typeof(TView);

        public override bool HasInstance => true;
        public override Type ParametersType => typeof(TParameters);

        public override UniTask<PanelView> GetPanelViewAsync(CancellationToken ct) => UniTask.FromResult<PanelView>(_panel);

        public UniTask<TView> GetPanelOfType() => UniTask.FromResult(_panel);

        public override void LoadPanel()
        {
            _panel.HideAsync(false).Forget();
        }
    }
}