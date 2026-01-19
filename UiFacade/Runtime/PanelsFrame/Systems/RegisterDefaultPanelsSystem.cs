namespace LazySloth.Ui.Panel
{
    using System.Collections.Generic;
    using Zenject;

    public class RegisterDefaultPanelsSystem : IInitializable
    {
        private readonly IPanelsRegistrationService _registrationService;
        private readonly List<PanelViewProvider> _defaultPanelProviders;

        public RegisterDefaultPanelsSystem(
            IPanelsRegistrationService registrationService,
            List<PanelViewProvider> defaultPanelProviders
        )
        {
            _registrationService = registrationService;
            _defaultPanelProviders = defaultPanelProviders;
        }

        public void Initialize()
        {
            foreach (var panel in _defaultPanelProviders) { _registrationService.RegisterProvider(panel); }
        }
    }
}