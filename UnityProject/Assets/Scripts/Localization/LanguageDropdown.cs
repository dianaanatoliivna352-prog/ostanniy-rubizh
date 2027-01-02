using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OstanniyRubizh.Localization
{
    [RequireComponent(typeof(Dropdown))]
    public sealed class LanguageDropdown : MonoBehaviour
    {
        Dropdown dropdown;
        bool updating;
        void Start()
        {
            dropdown = GetComponent<Dropdown>();
            if (!LocalizationManager.Instance)
            {
                var manager = new GameObject("LocalizationManager");
                manager.AddComponent<LocalizationManager>();
            }
            BuildOptions();
            LocalizationManager.LanguageChanged += SyncSelection;
            SyncSelection();
        }
        void OnDestroy() { LocalizationManager.LanguageChanged -= SyncSelection; }
        void BuildOptions()
        {
            var options = new List<Dropdown.OptionData>();
            options.Add(new Dropdown.OptionData(LocalizationManager.Instance.GetLanguageDisplayName(GameLanguage.Auto)));
            foreach (GameLanguage language in LocalizationManager.Instance.Languages)
                options.Add(new Dropdown.OptionData(LocalizationManager.Instance.GetLanguageDisplayName(language)));
            dropdown.ClearOptions();
            dropdown.AddOptions(options);
            dropdown.onValueChanged.AddListener(OnValueChanged);
        }
        void OnValueChanged(int index)
        {
            if (updating || !LocalizationManager.Instance) return;
            LocalizationManager.Instance.SetLanguage(index == 0
                ? GameLanguage.Auto : (GameLanguage)index);
        }
        void SyncSelection()
        {
            if (!dropdown || !LocalizationManager.Instance) return;
            updating = true;
            dropdown.value = (int)LocalizationManager.Instance.SelectedLanguage;
            dropdown.RefreshShownValue();
            updating = false;
        }
    }
}
