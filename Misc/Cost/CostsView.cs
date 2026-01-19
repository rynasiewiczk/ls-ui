namespace _Project.Scripts.Ui
{
    using System.Collections.Generic;
    using Sirenix.OdinInspector;
    using UnityEngine;

    public class CostsView : MonoBehaviour
    {
        [SerializeField, Required] private Transform _container;

        public void Setup(IEnumerable<CostPresenter> costs)
        {
            foreach (var cost in costs)
            {
                cost.transform.SetParent(_container);
            }
        }

    }
}