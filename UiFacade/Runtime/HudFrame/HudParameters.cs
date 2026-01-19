namespace LazySloth.Ui.Hud
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    [Serializable]
    public class HudParameters
    {
        [SerializeField] private bool _visible;
        [SerializeField] private List<string> _elementsOnTop;

        public bool Visible => _visible;

        public IReadOnlyList<string> ElementsOnTop => _elementsOnTop;

        public HudParameters(params string[] elementsOnTop)
        {
            _visible = true;
            _elementsOnTop = elementsOnTop.ToList();
        }

        public HudParameters(bool visible)
        {
            _visible = visible;
            _elementsOnTop = new List<string>();
        }
    }
}