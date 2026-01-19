namespace LazySloth.Ui.BackgroundPanel
{
    using Observable;
    using UnityEngine;

    public class BackgroundPanelFacade
    {
        private readonly BackgroundPanelPresenter _presenter;

        public virtual bool IsActive => _presenter.IsActive;
        public virtual IObservableEvent OnButtonClick => _presenter.OnButtonClick;

        public BackgroundPanelFacade(BackgroundPanelPresenter presenter)
        {
            _presenter = presenter;
        }

        public virtual void Show(Transform target) => _presenter.Show(target);

        public virtual void Hide() => _presenter.Hide();

        public virtual void SetParent(Transform parent) => _presenter.SetParent(parent);
    }
}