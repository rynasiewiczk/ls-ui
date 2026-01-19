namespace LazySloth.Ui.ScreenTransitions
{
    using Cysharp.Threading.Tasks;
    using UnityEngine;

    public abstract class UiTransition : MonoBehaviour
    {
        /// <summary>
        /// Animate the specified target transform and execute CallWhenFinished when the animation is done.
        /// </summary>
        public abstract UniTask Animate();

        /// <summary>
        /// Forces animation to finish if it's running
        /// </summary>
        public abstract void ForceFinish();
    }
}