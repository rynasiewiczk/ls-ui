namespace _Project.Scripts.Ui
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [Serializable]
    public class CostViewConfig
    {
        [SerializeField, Required] private int _amount;
        [SerializeField, Required] private Sprite _sprite;

        public int Amount =>  _amount;
        public Sprite Sprite => _sprite;

        public CostViewConfig(int amount, Sprite sprite)
        {
            _amount = amount;
            _sprite = sprite;
        }
    }
}