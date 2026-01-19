namespace _Project.Scripts.Ui
{
    using Cysharp.Threading.Tasks;
    using LazySloth.Inventory;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    public class CostPresenter : MonoBehaviour
    {
        [SerializeField, Required] private CostView _view;

        [Space, SerializeField, Required] private bool _autoSetupOnEnable = true;

        [SerializeField, ShowIf("_autoSetupOnEnable")] private Cost _cost;

        [Inject] private readonly ProjectInventoryItemsCatalog _inventoryCatalog;

        private void OnEnable()
        {
            if (!_autoSetupOnEnable) { return; }

            if (string.IsNullOrEmpty(_cost.Key))
            {
                Debug.LogWarning("Presenter is set to auto setup, but inspector cost is not set");
                return;
            }

            Setup(_cost);
        }

        public void Setup(Cost cost) => SetupAsync(cost).Forget();

        private async UniTask SetupAsync(Cost cost)
        {
            if (await _inventoryCatalog.TryGetItem(cost.Key, out var itemSettings))
            {
                _view.Setup(new CostViewConfig(cost.Amount, itemSettings.Icon));
                return;
            }

            Debug.LogError($"There is nn settings entry for item with id {cost.Key}");
            _view.Hide();
        }

        public class Pool : MonoMemoryPool<Cost, CostPresenter>
        {
            protected override void Reinitialize(Cost config, CostPresenter item)
            {
                item.Setup(config);
            }
        }
    }
}