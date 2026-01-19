namespace LazySloth.Ui.Overlay
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    [Serializable]
    public class OverlayFrameInstaller
    {
        [SerializeField, Required] private RectTransform _overlaysContainer;

        public void Install(DiContainer container)
        {
            container.Bind<OverlayFrameModel>().AsSingle().NonLazy();
            container.Bind<OverlayFrameFacade>().AsSingle().NonLazy();

            container.Bind<OverlayFrameService>().AsSingle().NonLazy();
        }
    }
}