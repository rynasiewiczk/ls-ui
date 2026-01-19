namespace LazySloth.Ui.BackgroundPanel
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using Observable;
    using Utilities;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using UnityEngine.UI;

    public interface IBackgroundPanelView
    {
        IObservableEvent OnButtonClick { get; }
        bool IsActive { get; }

        UniTask Show(CancellationToken ct);
        UniTask Hide(CancellationToken ct);
        void HideImmediate();
        void SetParent(Transform parent);
        void SetSiblingIndex(int index);
        int GetSiblingIndex();
    }

    public class BackgroundPanelView : MonoBehaviour, IBackgroundPanelView
    {
        [SerializeField, Required] private Image _image;
        [SerializeField, Required] private ButtonView _button;
        [SerializeField, Required] private CanvasGroup _canvasGroup;

        [SerializeField] private float _visibleAlpha = .5f;
        [SerializeField] private float _showDuration = .22f;
        [SerializeField] private float _hideDuration = .22f;

        public IObservableEvent OnButtonClick => _button.OnClick;
        public bool IsActive => gameObject.activeSelf;

        public void SetParent(Transform parent) => transform.SetParent(parent);

        public void SetSiblingIndex(int index) => transform.SetSiblingIndex(index);

        public int GetSiblingIndex() => transform.GetSiblingIndex();

        public async UniTask Show(CancellationToken ct)
        {
            SetActive(true);
            await SetAlphaAsync(_visibleAlpha, _showDuration, ct);
        }

        public async UniTask Hide(CancellationToken ct)
        {
            await SetAlphaAsync(0, _hideDuration, ct);

            const bool setActive = false;
            const bool setVisible = false;
            const bool setInteractable = false;
            SetActiveness(setActive, setVisible, setInteractable);
        }

        public void HideImmediate()
        {
            const bool setActive = false;
            const bool setVisible = false;
            const bool setInteractable = false;
            SetActiveness(setActive, setVisible, setInteractable);
        }

        private async Task SetAlphaAsync(float alpha, float duration, CancellationToken ct) => await _image.DOFade(alpha, duration).ToUniTask(ct);

        private void SetActiveness(bool active, bool visible, bool interactable)
        {
            SetActive(active);
            _image.color = _image.color.SetAlpha(visible ? _visibleAlpha : 0);
            _canvasGroup.interactable = interactable;
            _canvasGroup.blocksRaycasts = interactable;
        }

        private void SetActive(bool active) => gameObject.SetActive(active);
    }
}