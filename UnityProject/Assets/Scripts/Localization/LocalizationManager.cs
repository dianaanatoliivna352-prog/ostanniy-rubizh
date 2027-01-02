using System;
using System.Collections.Generic;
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

        static readonly string[] NativeLanguageNames =
        {
            "Українська", "English", "Polski", "Čeština", "Deutsch", "Français",
            "Español", "Português", "Português (Brasil)", "Türkçe", "Русский",
            "العربية", "日本語", "한국어", "简体中文", "हिन्दी", "Italiano"
        };

        public string GetLanguageDisplayName(GameLanguage language)
        {
            if (language == GameLanguage.Auto) return Get("menu.auto");
            int index = Array.IndexOf(Supported, language);
            return index >= 0 && index < NativeLanguageNames.Length
                ? NativeLanguageNames[index] : language.ToString();
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildDictionary();
            ValidateTranslations();
            int saved = PlayerPrefs.GetInt(PreferenceKey, 0);
            selectedLanguage = Enum.IsDefined(typeof(GameLanguage), saved)
                ? (GameLanguage)saved : GameLanguage.Auto;
        }

        public void SetLanguage(GameLanguage language)
        {
            if (!Enum.IsDefined(typeof(GameLanguage), language))
                language = GameLanguage.Auto;

            if (selectedLanguage == language) return;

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
            Add("arsenal.cat.tactical", "Тактичне", "Tactical", "Taktyczne", "Taktické", "Taktisch", "Tactique", "Táctico", "Tático", "Tático", "Taktiksel", "Тактическое", "تكتيكي", "戦術", "전술", "战术", "सामरिक", "Tattico");
            Add("arsenal.cat.melee", "Ближній бій", "Melee", "Wręcz", "Zbraň na blízko", "Nahkampf", "Corps à corps", "Cuerpo a cuerpo", "Corpo a corpo", "Corpo a corpo", "Yakın dövüş", "Ближний бой", "قتال قريب", "近接武器", "근접 무기", "近战武器", "हाथापाई", "Corpo a corpo");
            Add("arsenal.cat.sidearm", "Пістолет", "Sidearm", "Broń krótka", "Krátká zbraň", "Kurzwaffe", "Arme de poing", "Arma corta", "Arma secundária", "Arma secundária", "Tabanca", "Пистолет", "سلاح جانبي", "サイドアーム", "보조무기", "手枪", "साइडआर्म", "Arma corta");
            Add("arsenal.cat.lmg", "Кулемет", "Light machine gun", "Lekki karabin maszynowy", "Lehký kulomet", "Leichtes Maschinengewehr", "Mitrailleuse légère", "Ametralladora ligera", "Metralhadora leve", "Metralhadora leve", "Hafif makineli tüfek", "Ручной пулемёт", "رشاش خفيف", "軽機関銃", "경기관총", "轻机枪", "लाइट मशीन गन", "Mitragliatrice leggera");
            Add("arsenal.cat.shotgun", "Дробовик", "Shotgun", "Strzelba", "Brokovnice", "Schrotflinte", "Fusil à pompe", "Escopeta", "Escopeta", "Escopeta", "Pompalı tüfek", "Дробовик", "بندقية خرطوش", "ショットガン", "산탄총", "霰弹枪", "शॉटगन", "Fucile a pompa");
            Add("arsenal.cat.marksman", "Марксманська", "Marksman rifle", "Karabin wyborowy", "Puška pro střelce", "Präzisionsgewehr", "Fusil de tireur", "Rifle de tirador", "Rifle de atirador", "Rifle de atirador", "Nişancı tüfeği", "Марксманская винтовка", "بندقية رماة", "マークスマンライフル", "지정사수소총", "射手步枪", "मार्क्समैन राइफल", "Fucile da tiratore");
            Add("arsenal.cat.sniper", "Снайперська", "Sniper rifle", "Karabin snajperski", "Odstřelovací puška", "Scharfschützengewehr", "Fusil de précision", "Rifle de francotirador", "Rifle de precisão", "Rifle de precisão", "Keskin nişancı tüfeği", "Снайперская винтовка", "بندقية قنص", "スナイパーライフル", "저격소총", "狙击步枪", "स्नाइपर राइफल", "Fucile di precisione");
            Add("arsenal.cat.smg", "Пістолет-кулемет", "Submachine gun", "Pistolet maszynowy", "Samopal", "Maschinenpistole", "Pistolet-mitrailleur", "Subfusil", "Submetralhadora", "Submetralhadora", "Hafif makineli", "Пистолет-пулемёт", "رشاش", "サブマシンガン", "기관단총", "冲锋枪", "सबमशीन गन", "Mitraglietta");
            Add("arsenal.cat.assault", "Штурмова", "Assault rifle", "Karabin szturmowy", "Útočná puška", "Sturmgewehr", "Fusil d’assaut", "Fusil de asalto", "Rifle de assalto", "Rifle de assalto", "Taarruz tüfeği", "Штурмовая винтовка", "بندقية هجومية", "アサルトライフル", "돌격소총", "突击步枪", "असॉल्ट राइफल", "Fucile d’assalto");
            Add("arsenal.progression", "Рівні відкриваються за усунення: 5 / 15 / 30 / 50. Без купівлі рівнів.", "TIERS UNLOCK AT 5 / 15 / 30 / 50 ELIMINATIONS. NO PAID TIERS.", "POZIOMY ODBLOKOWUJĄ SIĘ PO 5 / 15 / 30 / 50 ELIMINACJACH. BEZ PŁATNYCH POZIOMÓW.", "ÚROVNĚ SE ODEMYKAJÍ PO 5 / 15 / 30 / 50 ELIMINACÍCH. BEZ PLACENÝCH ÚROVNÍ.", "STUFEN WERDEN BEI 5 / 15 / 30 / 50 ELIMINIERUNGEN FREIGESCHALTET. KEINE KAUFSTUFEN.", "NIVEAUX DÉBLOQUÉS À 5 / 15 / 30 / 50 ÉLIMINATIONS. AUCUN NIVEAU PAYANT.", "NIVELES SE DESBLOQUEAN CON 5 / 15 / 30 / 50 ELIMINACIONES. SIN NIVELES DE PAGO.", "NÍVEIS DESBLOQUEADOS COM 5 / 15 / 30 / 50 ELIMINAÇÕES. SEM NÍVEIS PAGOS.", "NÍVEIS DESBLOQUEADOS COM 5 / 15 / 30 / 50 ELIMINAÇÕES. SEM NÍVEIS PAGOS.", "KADEMELER 5 / 15 / 30 / 50 ELEMEDE AÇILIR. ÜCRETLİ KADEME YOK.", "УРОВНИ ОТКРЫВАЮТСЯ ЗА 5 / 15 / 30 / 50 УСТРАНЕНИЙ. БЕЗ ПОКУПКИ УРОВНЕЙ.", "تُفتح المستويات عند 5 / 15 / 30 / 50 إقصاءات. لا توجد مستويات مدفوعة.", "5 / 15 / 30 / 50 キルで段階を解除。課金による段階なし。", "처치 5 / 15 / 30 / 50회로 단계 해제. 유료 단계 없음.", "达到 5 / 15 / 30 / 50 次淘汰解锁等级。不出售等级。", "5 / 15 / 30 / 50 एलिमिनेशन पर स्तर खुलते हैं। भुगतान वाले स्तर नहीं।", "LIVELLI SBLOCCATI A 5 / 15 / 30 / 50 ELIMINAZIONI. NESSUN LIVELLO A PAGAMENTO.");
            Add("arsenal.tactical", "ТАКТИЧНИЙ ПРЕДМЕТ", "TACTICAL ITEM", "PRZEDMIOT TAKTYCZNY", "TAKTICKÝ PŘEDMĚT", "TAKTISCHER GEGENSTAND", "OBJET TACTIQUE", "OBJETO TÁCTICO", "ITEM TÁTICO", "ITEM TÁTICO", "TAKTİKSEL EŞYA", "ТАКТИЧЕСКИЙ ПРЕДМЕТ", "عنصر تكتيكي", "戦術アイテム", "전술 아이템", "战术物品", "सामरिक वस्तु", "OGGETTO TATTICO");
            Add("arsenal.equip", "ОБРАТИ ЗБРОЮ", "EQUIP WEAPON", "WYPOSAŻ BROŃ", "VYBAVIT ZBRAŇ", "WAFFE AUSRÜSTEN", "ÉQUIPER L’ARME", "EQUIPAR ARMA", "EQUIPAR ARMA", "EQUIPAR ARMA", "SİLAHI KUŞAN", "ВЫБРАТЬ ОРУЖИЕ", "تجهيز السلاح", "武器を装備", "무기 장착", "装备武器", "हथियार सुसज्जित करें", "EQUIPAGGIA ARMA");
            Add("arsenal.appearance", "Рівень вигляду:", "Appearance tier:", "Poziom wyglądu:", "Úroveň vzhledu:", "Aussehensstufe:", "Niveau d’apparence :", "Nivel de aspecto:", "Nível visual:", "Nível visual:", "Görünüm seviyesi:", "Уровень внешнего вида:", "مستوى المظهر:", "外観レベル：", "외형 단계:", "外观等级：", "रूप स्तर:", "Livello estetico:");
            Add("arsenal.eliminations", "Усунень цією зброєю:", "Eliminations with this weapon:", "Eliminacje tą bronią:", "Eliminace touto zbraní:", "Eliminierungen mit dieser Waffe:", "Éliminations avec cette arme :", "Eliminaciones con esta arma:", "Eliminações com esta arma:", "Eliminações com esta arma:", "Bu silahla elemeler:", "Устранений этим оружием:", "الإقصاءات بهذا السلاح:", "この武器でのキル：", "이 무기로 처치:", "使用此武器淘汰数：", "इस हथियार से एलिमिनेशन:", "Eliminazioni con quest'arma:");
            Add("arsenal.remaining", "До наступного рівня:", "To next tier:", "Do następnego poziomu:", "Do další úrovně:", "Bis zur nächsten Stufe:", "Avant le niveau suivant :", "Para el siguiente nivel:", "Para o próximo nível:", "Para o próximo nível:", "Sonraki seviyeye:", "До следующего уровня:", "للمستوى التالي:", "次の段階まで：", "다음 단계까지:", "距离下一等级：", "अगले स्तर तक:", "Al livello successivo:");
            Add("arsenal.max_tier", "Досягнуто максимального рівня.", "Maximum tier reached.", "Osiągnięto maksymalny poziom.", "Dosaženo maximální úrovně.", "Maximale Stufe erreicht.", "Niveau maximum atteint.", "Se alcanzó el nivel máximo.", "Nível máximo alcançado.", "Nível máximo alcançado.", "Maksimum seviyeye ulaşıldı.", "Достигнут максимальный уровень.", "تم الوصول إلى المستوى الأقصى.", "最大段階に到達しました。", "최대 단계에 도달했습니다.", "已达到最高等级。", "अधिकतम स्तर प्राप्त हुआ।", "Livello massimo raggiunto.");
            Add("arsenal.tier.standard", "Звичайний", "Standard", "Zwykły", "Běžný", "Standard", "Standard", "Estándar", "Padrão", "Padrão", "Standart", "Обычный", "عادي", "標準", "일반", "普通", "सामान्य", "Standard");
            Add("arsenal.tier.rare", "Рідкісний", "Rare", "Rzadki", "Vzácný", "Selten", "Rare", "Raro", "Raro", "Raro", "Nadir", "Редкий", "نادر", "レア", "희귀", "稀有", "दुर्लभ", "Raro");
            Add("arsenal.tier.epic", "Епічний", "Epic", "Epicki", "Epický", "Episch", "Épique", "Épico", "Épico", "Épico", "Destansı", "Эпический", "ملحمي", "エピック", "에픽", "史诗", "महाकाव्य", "Epico");
            Add("arsenal.tier.legendary", "Легендарний", "Legendary", "Legendarny", "Legendární", "Legendär", "Légendaire", "Legendario", "Lendário", "Lendário", "Efsanevi", "Легендарный", "أسطوري", "レジェンダリー", "전설", "传说", "पौराणिक", "Leggendario");
            Add("arsenal.tier.mythic", "Міфічний", "Mythic", "Mityczny", "Mýtický", "Mythisch", "Mythique", "Mítico", "Mítico", "Mítico", "Mitik", "Мифический", "خرافي", "ミシック", "신화", "神话", "पौराणिक", "Mitico");
            Add("ui.close", "ЗАКРИТИ", "CLOSE", "ZAMKNIJ", "ZAVŘÍT", "SCHLIESSEN", "FERMER", "CERRAR", "FECHAR", "FECHAR", "KAPAT", "ЗАКРЫТЬ", "إغلاق", "閉じる", "닫기", "关闭", "बंद करें", "CHIUDI");
            Add("arsenal.title", "АРСЕНАЛ — 70 ПРЕДМЕТІВ", "ARSENAL — 70 ITEMS", "ARSENAŁ — 70 PRZEDMIOTÓW", "ARSENÁL — 70 PŘEDMĚTŮ", "ARSENAL — 70 OBJEKTE", "ARSENAL — 70 OBJETS", "ARSENAL — 70 OBJETOS", "ARSENAL — 70 ITENS", "ARSENAL — 70 ITENS", "CEPHANELİK — 70 EŞYA", "АРСЕНАЛ — 70 ПРЕДМЕТОВ", "ترسانة — 70 عنصرًا", "武器庫 — 70 アイテム", "무기고 — 아이템 70개", "军械库 — 70 件物品", "शस्त्रागार — 70 वस्तुएँ", "ARSENALE — 70 OGGETTI");
            Add("arsenal.open", "АРСЕНАЛ", "ARSENAL", "ARSENAŁ", "ARSENÁL", "ARSENAL", "ARSENAL", "ARSENAL", "ARSENAL", "ARSENAL", "CEPHANELİK", "АРСЕНАЛ", "ترسانة", "武器庫", "무기고", "军械库", "शस्त्रागार", "ARSENALE");
            Add("arsenal.description", "Опис предмета та його призначення.", "Item description and intended use.", "Opis przedmiotu i jego przeznaczenie.", "Popis předmětu a jeho určení.", "Beschreibung des Gegenstands und seiner Verwendung.", "Description de l’objet et de son usage.", "Descripción del objeto y su uso.", "Descrição do item e sua finalidade.", "Descrição do item e sua finalidade.", "Eşyanın açıklaması ve kullanım amacı.", "Описание предмета и его назначение.", "وصف العنصر والغرض منه.", "アイテムの説明と用途。", "아이템 설명 및 용도.", "物品说明及其用途。", "वस्तु का विवरण और उसका उद्देश्य।", "Descrizione dell’oggetto e del suo utilizzo.");
        }

        void ValidateTranslations()
        {
            foreach (KeyValuePair<string, string[]> entry in translations)
            {
                if (entry.Value == null || entry.Value.Length != Supported.Length)
                {
                    Debug.LogError("Localization entry '" + entry.Key +
                        "' has " + (entry.Value == null ? 0 : entry.Value.Length) +
                        " translations; expected " + Supported.Length + ".");
                    continue;
                }

                for (int i = 0; i < entry.Value.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(entry.Value[i]))
                        Debug.LogWarning("Missing " + Supported[i] +
                            " translation for localization key '" + entry.Key + "'.");
                }
            }
        }

        void Add(string key, params string[] values) { translations[key] = values; }
    }
}
