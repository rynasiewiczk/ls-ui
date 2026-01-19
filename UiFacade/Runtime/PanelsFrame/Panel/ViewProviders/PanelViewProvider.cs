namespace LazySloth.Ui.Panel
{
    using System;
    using System.Threading;
    using Cysharp.Threading.Tasks;
    using UnityEngine;

    [Serializable]
    public abstract class PanelViewProvider
    {
        [SerializeField] private bool _keepInstance;
        [SerializeField] private bool _loadOnRegister;

        public virtual bool KeepInstance => _keepInstance;
        public virtual bool LoadOnRegister => _loadOnRegister;

        public abstract bool HasInstance { get; }
        public abstract Type ParametersType { get; }

        public abstract UniTask<PanelView> GetPanelViewAsync(CancellationToken ct);
        public abstract void LoadPanel();
    }
}