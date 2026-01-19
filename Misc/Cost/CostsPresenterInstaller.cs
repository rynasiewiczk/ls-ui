namespace _Project.Scripts.Ui
{
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    public class CostsPresenterInstaller : MonoInstaller
    {
        [SerializeField, Required] private CostsPresenter _presenter;
        [SerializeField, Required] private CostPresenter _costPrefab;
        [SerializeField, Required] private Transform _poolContainer;

        public override void InstallBindings()
        {
            Container.BindInstance(_presenter).AsSingle().NonLazy();
            Container.BindMemoryPool<CostPresenter, CostPresenter.Pool>()
                .FromComponentInNewPrefab(_costPrefab)
                .UnderTransform(_poolContainer)
                .AsSingle();
        }
    }
}