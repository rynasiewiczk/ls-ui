namespace LazySloth.Ui.BackgroundPanel
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    [Serializable]
    public class BackgroundPanelInstaller
    {
        [SerializeField, Required] private BackgroundPanelView _view;

        public void Install(DiContainer container)
        {
            container.Bind<BackgroundPanelFacade>().AsSingle().NonLazy();
            container.Bind<BackgroundPanelPresenter>().AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<BackgroundPanelView>().FromInstance(_view).AsSingle();
        }
    }
}