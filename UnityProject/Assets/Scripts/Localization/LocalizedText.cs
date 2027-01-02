using UnityEngine;
using UnityEngine.UI;

namespace OstanniyRubizh.Localization
{
    [RequireComponent(typeof(Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] string localizationKey;
        Text label;

        void Awake() { label = GetComponent<Text>(); }
        void OnEnable()
        {
            LocalizationManager.LanguageChanged += Refresh;
            Refresh();
        }
        void OnDisable() { LocalizationManager.LanguageChanged -= Refresh; }
        public void SetKey(string key) { localizationKey = key; Refresh(); }
        public void Refresh()
        {
            if (!label) label = GetComponent<Text>();
            if (label && LocalizationManager.Instance)
                label.text = LocalizationManager.Instance.Get(localizationKey);
        }
    }
}
