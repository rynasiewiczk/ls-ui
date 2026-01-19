namespace LazySloth.Ui.Hud
{
    using System.Collections.Generic;
    using Sirenix.OdinInspector;
    using UnityEngine;

    public class HudFrameView : MonoBehaviour, IHudFrameView
    {
        [SerializeField, Required] private RectTransform _container;

        private readonly List<HudView> _huds = new();

        public void AddHud(HudView hud)
        {
            hud.SetParent(_container);
            _huds.Add(hud);
        }

        public bool TryRemoveHud(HudView hud)
        {
            if (!_huds.Contains(hud)) { return false; }

            _huds.Remove(hud);
            return true;
        }
    }
}