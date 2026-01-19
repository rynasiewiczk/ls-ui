namespace LazySloth.Ui.TransitionComponents
{
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Utilities;

    public class ScalePanelTransition : TranslatePanelTransition
    {
        private const float ShownScale = 1;

        [SerializeField, Required] private float _hiddenScale = .35f;

        protected override async UniTask HandleAnimateAsync(RectTransform target)
        {
            var startScale = IsShowTransition ? _hiddenScale : ShownScale;
            var targetScale = IsShowTransition ? ShownScale : _hiddenScale;
            target.localScale = Vector3.one * startScale;

            var task = DOVirtual.Float(0, 1, _duration, progress =>
            {
                var evaluation = Evaluate(startScale, targetScale, progress);
                target.localScale = Vector3.one * evaluation;
            }).ToUniTask(Cts.Token);
            await task;
        }
    }
}