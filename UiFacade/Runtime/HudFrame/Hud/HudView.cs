namespace LazySloth.Ui.Hud
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using UnityEngine.Rendering;

    public class HudView : MonoBehaviour
    {
        [Serializable] public class HudElementGameObjectDict : SerializedDictionary<string, GameObject> { }

        [SerializeField, Required] private Transform _backgroundLayer;
        [SerializeField, Required] private Transform _foregroundLayer;
        [SerializeField, Required] private HudElementGameObjectDict _elementsMap;

        public void SetParameters(HudParameters parameters)
        {
            foreach (var element in parameters.ElementsOnTop)
            {
                if (!_elementsMap.TryGetValue(element, out var value)) { continue; }

                if (value == null)
                {
                    Debug.LogError($"No hud element object provided for: {element}. It will be ignored.");
                    continue;
                }

                _elementsMap[element].transform.SetParent(_foregroundLayer);
            }
        }

        public void MoveAllElementsToBottom()
        {
            foreach (var element in _elementsMap)
            {
                if (element.Value == null)
                {
                    Debug.LogError($"No hud element object provided for: {element.Key}. It will be ignored.");
                    continue;
                }

                element.Value.transform.SetParent(_backgroundLayer);
            }
        }

        public void SetParent(Transform parent) => transform.SetParent(parent);
    }
}