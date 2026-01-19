namespace LazySloth.Ui.Panel
{
    using System;
    using System.Linq;
    using Cysharp.Threading.Tasks;
    using Observable;
    using ScreenTransitions;
    using Sirenix.OdinInspector;
    using TransitionComponents;
    using UnityEngine;

    public abstract class PanelView : MonoBehaviour
    {
        [ SerializeField] protected PanelSettings _settings = new();

        protected readonly ObservableEvent _onBackButtonClick = new();

        public virtual PanelSettings Settings => _settings;
        public IObservableEvent OnBackButtonClick => _onBackButtonClick;

        public abstract Type ParametersType { get; }

        /// <summary>
        /// Is this panel currently visible?
        /// </summary>
        /// <value><c>true</c> if visible; otherwise, <c>false</c>.</value>
        public bool IsVisible { get; protected set; }

        public bool IsOpen { get; protected set; }

        public abstract void Initialize();

        public abstract UniTask Show(PanelParameters parameters);

        public abstract UniTask HideAsync(bool animate = true);

        public void SetAsLastSibling() => transform.SetAsLastSibling();
    }

    public abstract class PanelView<TParam> : PanelView where TParam : PanelParameters
    {
        [SerializeField, Required] private Transform _viewRoot;

        [Header("Panel Animations")] [Tooltip("Animation that shows the panel")] [SerializeField]
        private UiTransition _animIn;

        [Tooltip("Animation that hides the panel")] [SerializeField]
        private UiTransition _animOut;

        private bool _isInShowAnimation;
        private bool _isInHideAnimation;

        protected bool IsInAnimation => _isInShowAnimation || _isInHideAnimation;

        public override Type ParametersType => typeof(TParam);

        protected TParam Parameters { get; set; }

        public override void Initialize()
        {
            HandleInitialization();
        }

        /// <summary>
        /// Hides the panel
        /// </summary>
        /// <param name="animate">Should animation be played? (defaults to true)</param>
        public override async UniTask HideAsync(bool animate = true)
        {
            IsOpen = false;
            HandleClose();

            _isInHideAnimation = true;
            await DoAnimation(animate ? _animOut : null, false);
            _isInHideAnimation = false;

            OnTransitionOutFinished();
            return;

            void OnTransitionOutFinished()
            {
                IsVisible = false;
                gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Show this panel with the specified parameters.
        /// </summary>
        public override async UniTask Show(PanelParameters parameters)
        {
            IsOpen = true;
            Parameters = parameters as TParam;

            gameObject.SetActive(true);
            HandleOpen(Parameters);

            _isInShowAnimation = true;
            await DoAnimation(_animIn, true);
            _isInShowAnimation = false;

            OnTransitionInFinished();
            return;

            void OnTransitionInFinished() => IsVisible = true;
        }

        /// <summary>
        /// Called just after panel is registered in MainFrame. Use for some one time initialization
        /// </summary>
        protected virtual void HandleInitialization() { }

        /// <summary>
        /// Called whenever panel is open.
        /// </summary>
        protected abstract void HandleOpen(TParam parameters);

        /// <summary>
        /// Called whenever panel is closed. (also after CloseSelf call)
        /// </summary>
        protected abstract void HandleClose();

        private async UniTask DoAnimation(UiTransition caller, bool isVisible)
        {
            StopCurrentAnimations();

            if (caller == null) { gameObject.SetActive(isVisible); }
            else
            {
                if (isVisible && !gameObject.activeSelf) { gameObject.SetActive(true); }

                await caller.Animate();
            }

            return;

            void StopCurrentAnimations()
            {
                if (_animIn != null) { _animIn.ForceFinish(); }

                if (_animOut != null) { _animOut.ForceFinish(); }
            }
        }

        private void OnValidate()
        {
            if (_viewRoot == null)
            {
                for (var i = 0; i < transform.childCount; i++)
                {
                    var child = transform.GetChild(i);
                    if (child.name != "ViewRoot") { continue; }

                    _viewRoot = child;
                    return;
                }
            }

            AssignDefaultTransitions();
            return;

            void AssignDefaultTransitions()
            {
                if (_animIn != null && _animOut != null) { return; }

                var transitions = GetComponentsInChildren<PanelTransition>();

                if (_animIn == null) { _animIn = transitions.FirstOrDefault(t => t.IsShowTransition); }

                if (_animOut == null) { _animOut = transitions.FirstOrDefault(t => !t.IsShowTransition); }
            }
        }
    }
}