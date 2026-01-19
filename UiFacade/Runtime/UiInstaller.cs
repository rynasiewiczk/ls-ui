namespace LazySloth.Ui
{
    using BackgroundPanel;
    using Hud;
    using Overlay;
    using Panel;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    public class UiInstaller : MonoInstaller
    {
        [SerializeField, Required] private MainFrameView _mainFrameView;

        [Space, SerializeField, Required] private PanelsFrameInstaller _panelsFrameInstaller;
        [SerializeField, Required] private BackgroundPanelInstaller _backgroundPanelInstaller;
        [SerializeField, Required] private HudFrameInstaller _hudFrameInstaller;
        [SerializeField, Required] private OverlayFrameInstaller _overlayFrameInstaller;

        public void Install(DiContainer container)
        {
            container.Bind<UiFacade>().AsSingle().NonLazy();
            container.Bind<MainFramePresenter>().AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<MainFrameView>().FromInstance(_mainFrameView).AsSingle().NonLazy();

            container.BindInterfacesAndSelfTo<PanelsFrameFacade>()
                .FromSubContainerResolve()
                .ByMethod(_panelsFrameInstaller.Install)
                .AsSingle().NonLazy();

            container.Bind<BackgroundPanelFacade>()
                .FromSubContainerResolve()
                .ByMethod(_backgroundPanelInstaller.Install)
                .AsSingle().NonLazy();

            container.BindInterfacesAndSelfTo<HudFrameFacade>()
                .FromSubContainerResolve()
                .ByMethod(_hudFrameInstaller.Install)
                .AsSingle().NonLazy();

            container.BindInterfacesAndSelfTo<OverlayFrameFacade>()
                .FromSubContainerResolve()
                .ByMethod(_overlayFrameInstaller.Install)
                .AsSingle().NonLazy();
        }
    }
}