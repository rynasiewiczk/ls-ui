namespace LazySloth.Ui.TransitionComponents
{
    using System.Threading;
    using Cysharp.Threading.Tasks;
    using ScreenTransitions;
    using Sirenix.OdinInspector;
    using UnityEngine;

    public abstract class PanelTransition : UiTransition
    {
        [SerializeField] private bool _isShowTransition;
        [SerializeField] protected float _duration = .35f;

        [Space, SerializeField, Required] private RectTransform _target;

        protected bool IsActive { get; private set; }
        protected CancellationTokenSource Cts { get; private set; }

        public bool IsShowTransition => _isShowTransition;

        public override async UniTask Animate()
        {
            Cts?.Cancel();
            Cts = new CancellationTokenSource();

            IsActive = true;
            await HandleAnimateAsync(_target);
            IsActive = false;
        }

        protected abstract UniTask HandleAnimateAsync(RectTransform target);
    }
}