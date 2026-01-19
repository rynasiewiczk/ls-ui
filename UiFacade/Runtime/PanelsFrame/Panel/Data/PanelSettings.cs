namespace LazySloth.Ui.Panel
{
    using System;
    using UnityEngine;

    [Serializable]
    public class PanelSettings
    {
        [SerializeField] private bool _hideOnForegroundLost;
        [SerializeField] private bool _isClosableByBackButton = true;
        [SerializeField] private bool _closeCurrentPanelOnOpen = true;
        [SerializeField] private bool _showBackground = true;
        [SerializeField] private bool _isClosableByBackgroundClick = true;
        [SerializeField] private bool _enqueueWhenSameIsOpen = false;
        [SerializeField] private bool _enqueueWhenOtherIsOpen = false;

        public bool HideOnForegroundLost => _hideOnForegroundLost;
        public bool IsClosableByBackButton => _isClosableByBackButton;
        public virtual bool CloseCurrentPanelOnOpen => _closeCurrentPanelOnOpen;
        public bool IsClosableByBackgroundClick => _isClosableByBackgroundClick;
        public bool ShowBackground => _showBackground;
        public bool EnqueueWhenSameIsOpen => _enqueueWhenSameIsOpen;
        public bool EnqueueWhenOtherIsOpen => _enqueueWhenOtherIsOpen;

        public PanelSettings(
            bool hideOnForegroundLost = false,
            bool enqueueWhenSameIsOpen = false,
            bool enqueueWhenOtherIsOpen = false,
            bool isClosableByBackButton = true,
            bool closeCurrentPanelOnOpen = true,
            bool showBackground = true,
            bool isClosableByBackgroundClick = true)
        {
            _hideOnForegroundLost = hideOnForegroundLost;
            _isClosableByBackButton = isClosableByBackButton;
            _closeCurrentPanelOnOpen = closeCurrentPanelOnOpen;
            _showBackground = showBackground;
            _isClosableByBackgroundClick = isClosableByBackgroundClick;
            _enqueueWhenSameIsOpen = enqueueWhenSameIsOpen;
            _enqueueWhenOtherIsOpen = enqueueWhenOtherIsOpen;
        }

        public static PanelSettings CreateDefault() => new();

        public PanelSettings WithBackButtonClosable(bool value)
        {
            Debug.Log($"{nameof(PanelSettings)}: overriding back button closable. Current value: {_isClosableByBackButton}. New value: {value}");
            _isClosableByBackButton = value;
            return this;
        }

        public PanelSettings WithEnqueueWhenSameIsOpen(bool value)
        {
            _enqueueWhenSameIsOpen = value;
            return this;
        }

        public PanelSettings WithEnqueueWhenOtherIsOpen(bool value)
        {
            _enqueueWhenOtherIsOpen = value;
            return this;
        }
    }
}