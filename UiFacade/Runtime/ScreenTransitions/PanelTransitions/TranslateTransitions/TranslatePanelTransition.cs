namespace LazySloth.Ui.TransitionComponents
{
    using System;
    using DG.Tweening;
    using Sirenix.OdinInspector;
    using UnityEngine;

    public abstract class TranslatePanelTransition : PanelTransition
    {
        [SerializeField, Required, Toggle("Value")]
        protected MyToggleable _isSetToEase = new(true);

        [SerializeField, Required, ShowIf("UseInCurve")]
        private AnimationCurve _inCurve = new(new Keyframe(0, 0), new Keyframe(.5f, .5f), new Keyframe(1, 1));

        [SerializeField, Required, ShowIf("UseOutCurve")]
        private AnimationCurve _outCurve = new(new Keyframe(0, 0), new Keyframe(.5f, .5f), new Keyframe(1, 1));

        [SerializeField, Required, ShowIf("UseInEase")]
        private Ease _inEase = Ease.InBack;

        [SerializeField, Required, ShowIf("UseOutEase")]
        private Ease _outEase = Ease.OutBack;

        [Header("Evaluation test")]
        [ShowInInspector, Range(0, 1)]
        private float TestProgress { get; set; }

        [ShowInInspector, ReadOnly] private float TestEvaluation => Evaluate(0, 1, TestProgress);

        private bool UseAnimationCurve => !_isSetToEase.Value;
        private bool UseEase => _isSetToEase.Value;

        private bool UseInEase => UseEase && IsShowTransition;
        private bool UseOutEase => UseEase && !IsShowTransition;
        private bool UseInCurve => UseAnimationCurve && IsShowTransition;
        private bool UseOutCurve => UseAnimationCurve && !IsShowTransition;

        public override void ForceFinish() => Cts?.Cancel();

        protected float Evaluate(float start, float end, float progress)
        {
            var eased = EaseProgress(progress);
            var evaluation = Mathf.LerpUnclamped(start, end, eased);
            return evaluation;
        }

        private float EaseProgress(float progress)
        {
            if (UseAnimationCurve) { return IsShowTransition ? _inCurve.Evaluate(progress) : _outCurve.Evaluate(progress); }

            var ease = IsShowTransition ? _inEase : _outEase;
            var easedValue = DOVirtual.EasedValue(0, 1, progress, ease);
            return easedValue;
        }

        [Serializable]
        protected class MyToggleable
        {
            // ReSharper disable once InconsistentNaming
            public bool Value;

            public MyToggleable(bool value) => Value = value;
        }
    }
}