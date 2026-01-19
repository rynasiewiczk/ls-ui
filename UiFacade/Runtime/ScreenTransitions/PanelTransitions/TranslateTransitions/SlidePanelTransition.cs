namespace LazySloth.Ui.TransitionComponents
{
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Utilities;

    public class SlidePanelTransition : TranslatePanelTransition
    {
        private static readonly Vector2 ShownViewport = new(0, 0);

        [SerializeField, Required] private int _padding = 50;
        [SerializeField, Required] private Vector2 _hiddenViewport = new(0, -1);

        protected override async UniTask HandleAnimateAsync(RectTransform target)
        {
            var viewportSize = new Vector2(target.rect.width + _padding, target.rect.height + _padding);
            var startViewport = IsShowTransition ? _hiddenViewport : ShownViewport;
            var startPosition = startViewport * viewportSize;
            target.localPosition = startPosition;

            var targetViewport = IsShowTransition ? ShownViewport : _hiddenViewport;
            var targetPosition = targetViewport * viewportSize;

            var task = DOVirtual.Float(0, 1, _duration, progress =>
            {
                var evaluationX = Evaluate(startPosition.x, targetPosition.x, progress);
                var evaluationY = Evaluate(startPosition.y, targetPosition.y, progress);
                target.localPosition = new Vector2(evaluationX, evaluationY);
            }).ToUniTask(Cts.Token);
            await task;
        }

    }
}