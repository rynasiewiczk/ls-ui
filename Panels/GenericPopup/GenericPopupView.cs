namespace _Project.Ingame.Map.Buildings.Ui
{
    using JetBrains.Annotations;
    using LazySloth.Utilities;
    using Sirenix.OdinInspector;
    using TMPro;
    using UnityEngine;

    public class GenericPopupView : GamePanelView<GenericPopupParameters>
    {
        [SerializeField, Required] private TextMeshProUGUI _titleText;
        [SerializeField, Required] private TextMeshProUGUI _contentText;
        [SerializeField, Required] private ButtonView _mainButton;
        [SerializeField, Required] private TextMeshProUGUI _mainButtonText;
        [SerializeField, Required] private GameObject _secondaryButtonObject;
        [SerializeField, Required] private ButtonView _secondaryButton;
        [SerializeField, Required] private TextMeshProUGUI _secondaryButtonText;
        [SerializeField, Required] private ButtonView _backgroundButton;

        private Sprite _defaultMainButtonSprite;
        private Sprite _defaultSecondaryButtonSprite;

        protected override void HandleOpen(GenericPopupParameters parameters)
        {
            _backgroundButton.OnClick.Subscribe(HandleBackgroundClick);
            _mainButton.OnClick.Subscribe(HandleMainClicked);

            if (parameters.SecondButtonParameters == null)
            {
                SetupWithMainButtonOnly(
                    parameters.TitleText,
                    parameters.ContentText,
                    parameters.MainButtonParameters.Text,
                    parameters.MainButtonParameters.Sprite
                );
            }
            else
            {
                _secondaryButton.OnClick.Subscribe(HandleSecondaryClicked);
                SetupWithTwoButtons(
                    parameters.TitleText,
                    parameters.ContentText,
                    parameters.MainButtonParameters.Text,
                    parameters.SecondButtonParameters.Text,
                    parameters.MainButtonParameters.Sprite,
                    parameters.SecondButtonParameters.Sprite
                );
            }
        }

        protected override void HandleClose()
        {
            _backgroundButton.OnClick.Unsubscribe(HandleBackgroundClick);
            _mainButton.OnClick.Unsubscribe(HandleMainClicked);
            _secondaryButton.OnClick.Unsubscribe(HandleSecondaryClicked, true);
        }

        private void HandleBackgroundClick() => Parameters.OnBackgroundClick?.Invoke();

        private void HandleMainClicked() => Parameters.MainButtonParameters.OnClick.Invoke();

        private void HandleSecondaryClicked() => Parameters.SecondButtonParameters.OnClick.Invoke();

        private void SetupWithMainButtonOnly
        (
            string titleText,
            string contentText,
            string buttonText,
            [CanBeNull] Sprite sprite = null
        )
        {
            CacheDefaultSprites();

            _titleText.text = titleText;
            _contentText.text = contentText;
            _mainButtonText.text = buttonText;

            AssignButtonSprite(_mainButton, sprite != null ? sprite : _defaultMainButtonSprite);

            _secondaryButtonObject.SetActive(false);
        }


        private void SetupWithTwoButtons
        (
            string titleText,
            string contentText,
            string mainButtonText,
            string secondaryButtonText,
            [CanBeNull] Sprite mainButtonSprite = null,
            [CanBeNull] Sprite secondaryButtonSprite = null
        )
        {
            CacheDefaultSprites();

            _titleText.text = titleText;
            _contentText.text = contentText;
            _mainButtonText.text = mainButtonText;
            _secondaryButtonText.text = secondaryButtonText;
            _secondaryButtonObject.SetActive(true);

            AssignButtonSprite(_mainButton, mainButtonSprite != null ? mainButtonSprite : _defaultMainButtonSprite);
            AssignButtonSprite(_secondaryButton, secondaryButtonSprite != null ? secondaryButtonSprite : _defaultSecondaryButtonSprite);
        }

        private void CacheDefaultSprites()
        {
            if (_defaultMainButtonSprite == null)
            {
                _defaultMainButtonSprite = _mainButton.Sprite;
            }

            if (_defaultSecondaryButtonSprite == null)
            {
                _defaultSecondaryButtonSprite = _secondaryButton.Sprite;
            }
        }

        private void AssignButtonSprite(ButtonView button, Sprite sprite) => button.SetSprite(sprite);
    }
}