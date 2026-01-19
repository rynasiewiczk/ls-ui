namespace LazySloth.Ui.Panel
{
    using System;
    using Hud;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [Serializable]
    public abstract class PanelParameters
    {
        [SerializeField, Required] private PanelSettings _settings;
        [SerializeField, Required] private HudParameters _hudOnShowParameters = null;
        [SerializeField, Required]  private HudParameters _hudOnHideParameters = new();

        public PanelSettings Settings => _settings;

        public virtual HudParameters HudOnShowParameters => _hudOnShowParameters;

        public virtual HudParameters HudOnHideParameters => _hudOnHideParameters;

        public Type Type => GetType();

        protected PanelParameters(PanelSettings settings)
        {
            _settings = settings;
        }
    }
}