using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace OstanniyRubizh.Localization
{
    public enum GameLanguage
    {
        Auto, Ukrainian, English, Polish, Czech, German, French, Spanish,
        Portuguese, PortugueseBrazil, Turkish, Russian, Arabic, Japanese,
        Korean, ChineseSimplified, Hindi, Italian
    }

    public sealed class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }
        public static event Action LanguageChanged;
        const string PreferenceKey = "game_language";
        readonly Dictionary<string, string[]> translations = new Dictionary<string, string[]>();
        GameLanguage selectedLanguage = GameLanguage.Auto;

        static readonly GameLanguage[] Supported =
        {
            GameLanguage.Ukrainian, GameLanguage.English, GameLanguage.Polish,
            GameLanguage.Czech, GameLanguage.German, GameLanguage.French,
            GameLanguage.Spanish, GameLanguage.Portuguese, GameLanguage.PortugueseBrazil,
            GameLanguage.Turkish, GameLanguage.Russian, GameLanguage.Arabic,
            GameLanguage.Japanese, GameLanguage.Korean, GameLanguage.ChineseSimplified,
            GameLanguage.Hindi, GameLanguage.Italian
        };

        public GameLanguage SelectedLanguage => selectedLanguage;
        public GameLanguage ActiveLanguage => selectedLanguage == GameLanguage.Auto
            ? DetectSystemLanguage() : selectedLanguage;
        public IReadOnlyList<GameLanguage> Languages => Supported;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildDictionary();
            int saved = PlayerPrefs.GetInt(PreferenceKey, 0);
            selectedLanguage = Enum.IsDefined(typeof(GameLanguage), saved)
                ? (GameLanguage)saved : GameLanguage.Auto;
        }

        public void SetLanguage(GameLanguage language)
        {
            selectedLanguage = language;
            PlayerPrefs.SetInt(PreferenceKey, (int)language);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke();
        }

        public static GameLanguage DetectSystemLanguage()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Ukrainian: return GameLanguage.Ukrainian;
                case SystemLanguage.Polish: return GameLanguage.Polish;
                case SystemLanguage.Czech: return GameLanguage.Czech;
                case SystemLanguage.German: return GameLanguage.German;
                case SystemLanguage.French: return GameLanguage.French;
                case SystemLanguage.Spanish: return GameLanguage.Spanish;
                case SystemLanguage.Portuguese: return GameLanguage.Portuguese;
                case SystemLanguage.Turkish: return GameLanguage.Turkish;
                case SystemLanguage.Russian: return GameLanguage.Russian;
                case SystemLanguage.Arabic: return GameLanguage.Arabic;
                case SystemLanguage.Japanese: return GameLanguage.Japanese;
                case SystemLanguage.Korean: return GameLanguage.Korean;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified: return GameLanguage.ChineseSimplified;
                case SystemLanguage.Hindi: return GameLanguage.Hindi;
                case SystemLanguage.Italian: return GameLanguage.Italian;
                default: return GameLanguage.English;
            }
        }

        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            if (!translations.TryGetValue(key, out string[] values)) return key;
            int index = (int)ActiveLanguage - 1;
            if (index >= 0 && index < values.Length && !string.IsNullOrEmpty(values[index]))
                return values[index];
            return values[0];
        }

        void BuildDictionary()
        {
            // Translation columns follow Supported order; empty entries fall back to Ukrainian.
            Add("menu.play", "ГРАТИ", "PLAY", "GRAJ", "HRÁT", "SPIELEN", "JOUER", "JUGAR", "JOGAR", "JOGAR", "OYNA", "ИГРАТЬ", "العب", "プレイ", "플레이", "开始游戏", "खेलें", "GIOCA");
            Add("menu.settings", "НАЛАШТУВАННЯ", "SETTINGS", "USTAWIENIA", "NASTAVENÍ", "EINSTELLUNGEN", "PARAMÈTRES", "AJUSTES", "DEFINIÇÕES", "CONFIGURAÇÕES", "AYARLAR", "НАСТРОЙКИ", "الإعدادات", "設定", "설정", "设置", "सेटिंग्स", "IMPOSTAZIONI");
            Add("menu.language", "МОВА", "LANGUAGE", "JĘZYK", "JAZYK", "SPRACHE", "LANGUE", "IDIOMA", "IDIOMA", "IDIOMA", "DİL", "ЯЗЫК", "اللغة", "言語", "언어", "语言", "भाषा", "LINGUA");
            Add("menu.auto", "МОВА ПРИСТРОЮ", "DEVICE LANGUAGE", "JĘZYK URZĄDZENIA", "JAZYK ZAŘÍZENÍ", "GERÄTESPRACHE", "LANGUE DE L’APPAREIL", "IDIOMA DEL DISPOSITIVO", "IDIOMA DO DISPOSITIVO", "IDIOMA DO DISPOSITIVO", "CİHAZ DİLİ", "ЯЗЫК УСТРОЙСТВА", "لغة الجهاز", "端末の言語", "기기 언어", "设备语言", "डिवाइस भाषा", "LINGUA DEL DISPOSITIVO");
            Add("hud.reload", "ПЕРЕЗАРЯДЖАННЯ...", "RELOADING...", "PRZEŁADOWANIE...", "PŘEBÍJENÍ...", "NACHLADEN...", "RECHARGEMENT...", "RECARGANDO...", "RECARREGANDO...", "RECARREGANDO...", "YENİDEN DOLDURULUYOR...", "ПЕРЕЗАРЯДКА...", "إعادة التلقيم...", "リロード中...", "재장전 중...", "正在装弹...", "रीलोड हो रहा है...", "RICARICAMENTO...");
            Add("hud.no_ammo", "НЕМАЄ НАБОЇВ", "NO AMMO", "BRAK AMUNICJI", "DOŠLA MUNICE", "KEINE MUNITION", "PLUS DE MUNITIONS", "SIN MUNICIÓN", "SEM MUNIÇÃO", "SEM MUNIÇÃO", "MERMİ YOK", "НЕТ ПАТРОНОВ", "لا توجد ذخيرة", "弾切れ", "탄약 없음", "没有弹药", "गोला-बारूद नहीं", "MUNIZIONI ESAURITE");
            Add("hud.eliminations", "усунень", "eliminations", "eliminacji", "eliminací", "Eliminierungen", "éliminations", "eliminaciones", "eliminações", "eliminações", "elemeler", "устранений", "إقصاءات", "キル", "처치", "淘汰", "एलिमिनेशन", "eliminazioni");
            Add("hud.next_level", "ще {0} до наступного рівня", "{0} to next level", "{0} do następnego poziomu", "{0} do další úrovně", "{0} bis zur nächsten Stufe", "{0} avant le niveau suivant", "{0} para el siguiente nivel", "{0} para o próximo nível", "{0} para o próximo nível", "sonraki seviye için {0}", "{0} до следующего уровня", "{0} للمستوى التالي", "次のレベルまで {0}", "다음 레벨까지 {0}", "距离下一级还需 {0}", "अगले स्तर के लिए {0}", "{0} al livello successivo");
            Add("hud.max_level", "МАКСИМУМ", "MAX LEVEL", "MAKSYMALNY POZIOM", "MAXIMÁLNÍ ÚROVEŇ", "MAXIMALSTUFE", "NIVEAU MAXIMUM", "NIVEL MÁXIMO", "NÍVEL MÁXIMO", "NÍVEL MÁXIMO", "MAKSİMUM SEVİYE", "МАКСИМУМ", "المستوى الأقصى", "最大レベル", "최대 레벨", "最高等级", "अधिकतम स्तर", "LIVELLO MASSIMO");
        }

        void Add(string key, params string[] values) { translations[key] = values; }
    }
}
