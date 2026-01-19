namespace LazySloth.Ui
{
    using Sirenix.OdinInspector;
    using UnityEngine;
    using UnityEngine.UI;

    public interface IMainFrameView
    {
        void SetInputLock(bool locked);
    }

    public class MainFrameView : MonoBehaviour, IMainFrameView
    {
        [SerializeField, Required] private GraphicRaycaster _graphicRaycaster;

        public void SetInputLock(bool locked) => _graphicRaycaster.enabled = !locked;
    }
}