namespace LazySloth.Ui.Panel
{
    using System;
    using System.Collections.Generic;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    [Serializable]
    public class PanelsFrameInstaller
    {
        [SerializeField, Required] private PanelsFrameView _view;
        [SerializeReference, Required] private List<PanelViewProvider> _defaultProviders = new();

        private readonly PanelInstaller _panelInstaller = new ();

        public void Install(DiContainer container)
        {
            container.BindInterfacesAndSelfTo<PanelsFrameModel>().AsSingle().NonLazy();
            container.Bind<PanelsFrameFacade>().AsSingle().NonLazy();
            container.Bind<PanelsFramePresenter>().AsSingle().NonLazy();

            container.BindInstance(_view).AsSingle().NonLazy();
            container.BindInstance(_defaultProviders).AsSingle().NonLazy();

            container.BindInterfacesAndSelfTo<PanelsRegistrationService>().AsSingle();
            container.BindInterfacesAndSelfTo<PanelsOpeningService>().AsSingle();

            container.BindInterfacesAndSelfTo<BackButtonClosePanelSystem>().AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<RegisterDefaultPanelsSystem>().AsSingle().NonLazy();

            container.BindFactory<PanelCreateConfig, PanelFacade, PanelFacade.Factory>()
                .FromSubContainerResolve()
                .ByMethod(_panelInstaller.Install)
                .AsSingle().NonLazy();
        }
    }
}