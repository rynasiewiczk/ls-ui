namespace LazySloth.Ui.Hud
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    [Serializable]
    public class HudFrameInstaller
    {
        [SerializeField, Required] private HudFrameView _view;

        public void Install(DiContainer container)
        {
            container.Bind<HudFrameModel>().AsSingle().NonLazy();
            container.Bind<HudFrameFacade>().AsSingle().NonLazy();
            container.BindInterfacesAndSelfTo<HudFramePresenter>().AsSingle().NonLazy();

            container.Bind<IHudFrameView>().FromInstance(_view).AsSingle().NonLazy();
        }
    }
}