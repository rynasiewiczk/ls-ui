namespace _Project.Ingame.Map.Buildings.Ui
{
    using System;
    using global::LazySloth.Ui.Panel;
    using JetBrains.Annotations;
    using UnityEngine;

    public class GenericPopupParameters : PanelParameters
    {
        public GenericPopupButtonParameters MainButtonParameters { get; }
        public GenericPopupButtonParameters SecondButtonParameters { get; }
        public Action OnBackgroundClick { get; }
        public string TitleText { get; }
        public string ContentText { get; }
        public bool IsBackButtonClosable { get; }

        public GenericPopupParameters
        (
            GenericPopupButtonParameters mainButtonParameters,
            string titleText,
            string contentText,
            Action onBackgroundClick,
            PanelSettings settings,
            GenericPopupButtonParameters secondButtonParameters = null,
            bool isClosableByBackButton = false
        ) : base(settings)
        {
            MainButtonParameters = mainButtonParameters;
            SecondButtonParameters = secondButtonParameters;
            OnBackgroundClick = onBackgroundClick;
            TitleText = titleText;
            ContentText = contentText;
            IsBackButtonClosable = isClosableByBackButton;
        }
    }

    [Serializable]
    public class GenericPopupButtonParameters
    {
        public Action OnClick { get; }
        public string Text { get; }
        [CanBeNull] public Sprite Sprite { get; }

        public GenericPopupButtonParameters(
            Action onClick,
            string text,
            [CanBeNull] Sprite sprite = null
            )
        {
            OnClick = onClick;
            Text = text;
            Sprite = sprite;
        }
    }
}