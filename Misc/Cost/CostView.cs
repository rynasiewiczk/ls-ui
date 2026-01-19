namespace _Project.Scripts.Ui
{
    using Sirenix.OdinInspector;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class CostView : MonoBehaviour
    {
        [SerializeField, Required] private Transform _viewRoot;
        [SerializeField, Required] private TextMeshProUGUI _amountText;
        [SerializeField, Required] private Image _icon;

        public void Setup(CostViewConfig config)
        {
            _amountText.text = config.Amount.ToString();
            _icon.sprite = config.Sprite;

            Show();
        }

        public void Show() => SetActive(true);

        public void Hide() => SetActive(false);

        private void SetActive(bool active) => _viewRoot.gameObject.SetActive(active);


    }
}