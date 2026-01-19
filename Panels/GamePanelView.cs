namespace _Project.Ingame.Map.Buildings.Ui
{
     using Cysharp.Threading.Tasks;
     using global::LazySloth.Ui.Panel;

     public abstract class GamePanelView<TParams> : PanelView<TParams> where TParams : PanelParameters
    {
        private string BackButtonEntryName => gameObject.name;

        public override async UniTask Show(PanelParameters parameters)
        {
            //Debug.Log($"show panel of type {parameters.GetType()}".AsUiLog());
            // if (parameters.HudOnShowParameters != null)
            // {
            //     UiFacade.SetParametersForAllHuds(parameters.HudOnShowParameters);
            // }

            // if (parameters is IBackButtonCloseOverride backButtonCloseOverride)
            // {
            //     Config.OverrideBackButtonClosable(backButtonCloseOverride.IsBackButtonClosable);
            // }

            // if (Config.IsClosableByBackButton)
            // {
            //     _backButtonFacade.AddEntry(new BackButtonEntry(BackButtonEntryName, HandleBackButton));
            // }

            await base.Show(parameters);
        }

        public override async UniTask HideAsync(bool animate = true)
        {
            await base.HideAsync(animate);

            // if (Parameters.HudOnHideParameters != null)
            // {
            //     UiFacade.SetParametersForAllHuds(Parameters.HudOnHideParameters);
            // }

            // if (Config.IsClosableByBackButton)
            // {
            //     _backButtonFacade.RemoveEntry(BackButtonEntryName);
            // }
        }

        protected virtual void HandleBackButton() => _onBackButtonClick.Fire();
    }
}