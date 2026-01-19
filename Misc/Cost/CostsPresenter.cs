namespace _Project.Scripts.Ui
{
    using System.Collections.Generic;
    using LazySloth.Inventory;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    [RequireComponent(typeof(CostsPresenterInstaller))]
    public class CostsPresenter : MonoBehaviour
    {
        [SerializeField, Required] private CostsView _view;

        [Space, SerializeField, Required] private bool _autoSetupOnEnable = true;
        [SerializeField, ShowIf("_autoSetupOnEnable")]
        private Costs _costs;

        [Inject] private CostPresenter.Pool _pool;
        [Inject] private readonly ProjectInventoryItemsCatalog _inventoryCatalog;

        private readonly List<CostPresenter> _instances = new();

        private void OnEnable()
        {
            if (!_autoSetupOnEnable) { return; }

            Setup(_costs);
        }

        private void OnDisable()
        {
            DespawnAll();
        }

        public void Setup(Costs costs)
        {
            DespawnAll();

            foreach (var cost in costs.Cost)
            {
                if (string.IsNullOrEmpty(cost.Key))
                {
                    Debug.LogWarning("Invalid error");
                    continue;
                }

                var instance = _pool.Spawn(cost);
                _instances.Add(instance);
            }
        }

        private void DespawnAll()
        {
            foreach (var presenter in _instances)
            {
                _pool.Despawn(presenter);
            }

            _instances.Clear();
        }
    }
}