namespace LazySloth.Ui.Panel
{
    using Zenject;

    public class PanelInstaller
    {
        public void Install(DiContainer container, PanelCreateConfig createConfig)
        {
            container.Bind<PanelFacade>().AsSingle().NonLazy();
            container.BindInstance(createConfig).AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<PanelPresenter>().AsSingle().NonLazy();
        }
    }
}