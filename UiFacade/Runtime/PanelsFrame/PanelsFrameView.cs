namespace LazySloth.Ui.Panel
{
    using Sirenix.OdinInspector;
    using UnityEngine;

    public class PanelsFrameView : MonoBehaviour
    {
        [SerializeField, Required] private Transform _panelsContainer;

        public void PutPanelInContainer(PanelView panel, bool worldPositionStays) => panel.transform.SetParent(_panelsContainer, worldPositionStays);
    }
}