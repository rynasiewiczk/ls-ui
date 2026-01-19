namespace LazySloth.Ui.Overlay
{
    using UnityEngine;

    public abstract class OverlayView : MonoBehaviour
    {
        public virtual bool IsActive => transform.gameObject.activeSelf;

        public abstract void Show();
        public abstract void Hide();
        public abstract void HideInstant();
    }

    public abstract class OverlayView<T> : OverlayView where T : OverlayParameters
    {
        protected T _parameters;

        public void SetParameters(T parameters)
        {
            _parameters = parameters;
        }
    }
}