using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace OstanniyRubizh.Localization
{
    public enum GameLanguage
    {
        Ukrainian,
        English,
        Polish,
        German,
        French,
        Spanish,
        Portuguese,
        Turkish,
        Arabic,
        Japanese,
        Korean,
        ChineseSimplified
    }

    public static class GameLocalization
    {
        const string PreferenceKey = "game_language";
        public static event Action LanguageChanged;

        static GameLanguage? current;
        static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            { "menu.play", new[] { "ГРАТИ", "PLAY", "GRAJ", "SPIELEN", "JOUER", "JUGAR", "JOGAR", "OYNA", "العب", "プレイ", "플레이", "开始游戏" } },
            { "menu.settings", new[] { "НАЛАШТУВАННЯ", "SETTINGS", "USTAWIENIA", "EINSTELLUNGEN", "PARAMÈTRES", "AJUSTES", "DEFINIÇÕES", "AYARLAR", "الإعدادات", "設定", "설정", "设置" } },
            { "menu.exit", new[] { "ВИХІД", "EXIT", "WYJŚCIE", "BEENDEN", "QUITTER", "SALIR", "SAIR", "ÇIKIŞ", "خروج", "終了", "종료", "退出" } },
            { "hud.health", new[] { "ЗДОРОВ'Я", "HEALTH", "ZDROWIE", "GESUNDHEIT", "SANTÉ", "SALUD", "SAÚDE", "SAĞLIK", "الصحة", "体力", "체력", "生命值" } },
            { "hud.reload", new[] { "ПЕРЕЗАРЯДЖАННЯ", "RELOADING", "PRZEŁADOWANIE", "NACHLADEN", "RECHARGEMENT", "RECARGANDO", "RECARREGANDO", "DOLDURULUYOR", "إعادة التلقيم", "リロード中", "재장전 중", "正在装填" } },
            { "hud.no_ammo", new[] { "НЕМАЄ НАБОЇВ", "NO AMMO", "BRAK AMUNICJI", "KEINE MUNITION", "PLUS DE MUNITIONS", "SIN MUNICIÓN", "SEM MUNIÇÃO", "MERMİ YOK", "لا توجد ذخيرة", "弾切れ", "탄약 없음", "没有弹药" } }
        };

        static readonly string[] LanguageNames =
        {
            "Українська", "English", "Polski", "Deutsch", "Français", "Español",
            "Português", "Türkçe", "العربية", "日本語", "한국어", "简体中文"
        };

        public static GameLanguage Current
        {
            get
            {
                if (!current.HasValue) current = LoadLanguage();
                return current.Value;
            }
        }

        public static string[] AvailableLanguageNames => (string[])LanguageNames.Clone();

        static GameLanguage LoadLanguage()
        {
            if (PlayerPrefs.HasKey(PreferenceKey))
                return (GameLanguage)Mathf.Clamp(PlayerPrefs.GetInt(PreferenceKey), 0, LanguageNames.Length - 1);

            string code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
            switch (code)
            {
                case "uk": return GameLanguage.Ukrainian;
                case "pl": return GameLanguage.Polish;
                case "de": return GameLanguage.German;
                case "fr": return GameLanguage.French;
                case "es": return GameLanguage.Spanish;
                case "pt": return GameLanguage.Portuguese;
                case "tr": return GameLanguage.Turkish;
                case "ar": return GameLanguage.Arabic;
                case "ja": return GameLanguage.Japanese;
                case "ko": return GameLanguage.Korean;
                case "zh": return GameLanguage.ChineseSimplified;
                default: return GameLanguage.English;
            }
        }

        public static void SetLanguage(GameLanguage language)
        {
            current = language;
            PlayerPrefs.SetInt(PreferenceKey, (int)language);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke();
        }

        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            if (!Table.TryGetValue(key, out string[] translations)) return key;
            int index = (int)Current;
            return index >= 0 && index < translations.Length ? translations[index] : translations[(int)GameLanguage.English];
        }
    }

    [DisallowMultipleComponent]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] string key;
        Text target;

        void Awake()
        {
            target = GetComponent<Text>();
            Refresh();
        }

        void OnEnable()
        {
            GameLocalization.LanguageChanged += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            GameLocalization.LanguageChanged -= Refresh;
        }

        public void Refresh()
        {
            if (!target) target = GetComponent<Text>();
            if (target) target.text = GameLocalization.Get(key);
        }
    }
}
