namespace LazySloth.Ui.Panel
{
    using System;
    using Cysharp.Threading.Tasks;
    using JetBrains.Annotations;
    using UnityEngine;
    using Zenject;
    using ZenjectTools;

    public class PanelFacade : Kernel
    {
        public class Factory : KernelFactory<PanelCreateConfig, PanelFacade>
        {
            protected Factory(DiContainer container) : base(container) { }
        }

        private readonly PanelCreateConfig _createConfig;
        private readonly PanelPresenter _presenter;

        public Type ParametersType => _createConfig.Parameters.GetType();
        public PanelSettings PanelSettings => _createConfig.PanelSettings;
        [CanBeNull] public Transform Root => _presenter.Root;
        public bool IsVisible =>  _presenter.IsVisible;

        public PanelFacade(PanelCreateConfig createConfig, PanelPresenter presenter)
        {
            _createConfig = createConfig;
            _presenter = presenter;
        }

        public async UniTask HideAsync() => await _presenter.HideAsync();

        public async UniTask SetAsLastSiblingAsync() => await _presenter.SetAsLastSiblingAsync();

        public async UniTask ShowAsync(PanelParameters parameters) => await _presenter.ShowAsync(parameters);
    }
}