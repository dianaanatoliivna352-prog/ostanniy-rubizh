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
            // Unity reports Portuguese without a region on some Android devices.
            // Read the device locale tag so Brazilian Portuguese is selected correctly.
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (AndroidJavaClass localeClass = new AndroidJavaClass("java.util.Locale"))
                using (AndroidJavaObject locale = localeClass.CallStatic<AndroidJavaObject>("getDefault"))
                {
                    string languageTag = locale.Call<string>("toLanguageTag");
                    if (!string.IsNullOrEmpty(languageTag) &&
                        languageTag.StartsWith("pt-BR", StringComparison.OrdinalIgnoreCase))
                        return GameLanguage.PortugueseBrazil;
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not read Android locale; using Unity system language. " + exception.Message);
            }
#endif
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
            Add("arsenal.desc.assault", "Універсальна автоматична зброя для бою на короткій і середній дистанції.", "Versatile automatic weapon for close- and mid-range combat.", "Wszechstronna broń automatyczna do walki na krótkim i średnim dystansie.", "Univerzální automatická zbraň pro boj na krátkou a střední vzdálenost.", "Vielseitige automatische Waffe für kurze und mittlere Distanzen.", "Arme automatique polyvalente pour les combats à courte et moyenne portée.", "Arma automática versátil para combates a corta y media distancia.", "Arma automática versátil para combates de curta e média distância.", "Arma automática versátil para combates de curta e média distância.", "Yakın ve orta mesafeli çatışmalar için çok yönlü otomatik silah.", "Универсальное автоматическое оружие для ближнего и среднего боя.", "سلاح آلي متعدد الاستخدامات للقتال القريب والمتوسط.", "近距離から中距離戦に適した汎用自動火器。", "근거리 및 중거리 전투에 적합한 다목적 자동화기.", "适用于近距离和中距离战斗的多用途自动武器。", "कम और मध्यम दूरी की लड़ाई के लिए बहुउपयोगी स्वचालित हथियार।", "Arma automatica versatile per il combattimento a corto e medio raggio.");
            Add("arsenal.desc.smg", "Легка й мобільна зброя з високим темпом стрільби для ближнього бою.", "Light, mobile weapon with a high rate of fire for close combat.", "Lekka i mobilna broń o dużej szybkostrzelności do walki z bliska.", "Lehká a mobilní zbraň s vysokou kadencí pro boj zblízka.", "Leichte, mobile Waffe mit hoher Feuerrate für den Nahkampf.", "Arme légère et mobile à cadence élevée pour le combat rapproché.", "Arma ligera y móvil con alta cadencia para el combate cercano.", "Arma leve e móvel com alta cadência para combate próximo.", "Arma leve e móvel com alta cadência para combate próximo.", "Hafif ve hareketli, yakın çatışmalar için yüksek atış hızlı silah.", "Лёгкое мобильное оружие с высокой скорострельностью для ближнего боя.", "سلاح خفيف وسريع الحركة بمعدل إطلاق مرتفع للقتال القريب.", "近距離戦向けの軽量で機動性が高く、連射速度に優れた武器。", "근접전에 적합한 가볍고 기동성이 뛰어나며 연사력이 높은 무기.", "适合近战的轻型机动武器，射速较高。", "करीबी लड़ाई के लिए हल्का, तेज़ गति से चलने वाला और उच्च फायर रेट वाला हथियार।", "Arma leggera e mobile ad alta cadenza per il combattimento ravvicinato.");
            Add("arsenal.desc.sniper", "Далекобійна зброя для точних пострілів по віддалених цілях.", "Long-range weapon designed for precise shots at distant targets.", "Broń dalekiego zasięgu przeznaczona do precyzyjnego ostrzału odległych celów.", "Zbraň dlouhého dosahu určená k přesným výstřelům na vzdálené cíle.", "Weitreichende Waffe für präzise Schüsse auf entfernte Ziele.", "Arme à longue portée conçue pour des tirs précis sur des cibles éloignées.", "Arma de largo alcance diseñada para disparos precisos a objetivos lejanos.", "Arma de longo alcance projetada para disparos precisos contra alvos distantes.", "Arma de longo alcance projetada para disparos precisos contra alvos distantes.", "Uzak hedeflere hassas atışlar yapmak için tasarlanmış uzun menzilli silah.", "Дальнобойное оружие для точных выстрелов по удалённым целям.", "سلاح بعيد المدى مصمم لإصابة الأهداف البعيدة بدقة.", "遠距離の標的を正確に狙うための長射程武器。", "먼 거리의 표적을 정확히 사격하기 위한 장거리 무기.", "用于精准射击远距离目标的远程武器。", "दूर स्थित लक्ष्यों पर सटीक निशाना लगाने के लिए लंबी दूरी का हथियार।", "Arma a lungo raggio progettata per colpire con precisione bersagli distanti.");
            Add("arsenal.desc.marksman", "Точна напівавтоматична зброя для контрольованих пострілів на середній і великій дистанції.", "Precise semi-automatic weapon for controlled shots at medium and long range.", "Precyzyjna broń półautomatyczna do kontrolowanych strzałów na średnim i dużym dystansie.", "Přesná poloautomatická zbraň pro kontrolované výstřely na střední a dlouhou vzdálenost.", "Präzise halbautomatische Waffe für kontrollierte Schüsse auf mittlere und große Entfernung.", "Arme semi-automatique précise pour des tirs maîtrisés à moyenne et longue portée.", "Arma semiautomática precisa para disparos controlados a media y larga distancia.", "Arma semiautomática precisa para disparos controlados a médias e longas distâncias.", "Arma semiautomática precisa para disparos controlados a médias e longas distâncias.", "Orta ve uzun mesafede kontrollü atışlar için hassas yarı otomatik silah.", "Точное полуавтоматическое оружие для контролируемой стрельбы на средней и дальней дистанции.", "سلاح نصف آلي دقيق لإطلاق طلقات محسوبة على المدى المتوسط والبعيد.", "中距離から遠距離での精密な射撃に適したセミオート武器。", "중거리 및 장거리에서 정밀하게 사격할 수 있는 반자동 무기.", "适合中远距离精准点射的半自动武器。", "मध्यम और लंबी दूरी पर नियंत्रित सटीक फायर के लिए अर्ध-स्वचालित हथियार।", "Arma semiautomatica precisa per tiri controllati a media e lunga distanza.");
            Add("arsenal.desc.shotgun", "Потужна зброя ближнього бою, найефективніша на короткій дистанції.", "Powerful close-combat weapon, most effective at short range.", "Potężna broń do walki z bliska, najskuteczniejsza na krótkim dystansie.", "Výkonná zbraň pro boj zblízka, nejúčinnější na krátkou vzdálenost.", "Leistungsstarke Nahkampfwaffe, am effektivsten auf kurze Distanz.", "Arme puissante de combat rapproché, plus efficace à courte portée.", "Arma potente para combate cercano, más eficaz a corta distancia.", "Arma potente para combate próximo, mais eficaz a curta distância.", "Arma potente para combate próximo, mais eficaz a curta distância.", "Kısa mesafede en etkili olan güçlü yakın dövüş silahı.", "Мощное оружие ближнего боя, наиболее эффективное на короткой дистанции.", "سلاح قوي للقتال القريب، وتكون فعاليته أكبر على المسافات القصيرة.", "近距離で最も効果を発揮する強力な武器。", "짧은 거리에서 가장 효과적인 강력한 근접 전투 무기.", "强力的近距离武器，在短距离内效果最佳。", "करीबी मुकाबले का शक्तिशाली हथियार, कम दूरी पर सबसे प्रभावी।", "Arma potente per il combattimento ravvicinato, più efficace a corto raggio.");
            Add("arsenal.desc.lmg", "Зброя вогневої підтримки з великим запасом набоїв для тривалих черг.", "Support weapon with a large ammunition capacity for sustained fire.", "Broń wsparcia z dużym zapasem amunicji do prowadzenia długiego ognia.", "Podpůrná zbraň s velkou kapacitou munice pro dlouhou palbu.", "Unterstützungswaffe mit großer Munitionskapazität für anhaltendes Feuer.", "Arme d’appui avec une grande capacité de munitions pour un tir soutenu.", "Arma de apoyo con gran capacidad de munición para fuego sostenido.", "Arma de apoio com grande capacidade de munição para fogo contínuo.", "Arma de apoio com grande capacidade de munição para fogo contínuo.", "Uzun süreli ateş için yüksek mühimmat kapasitesine sahip destek silahı.", "Оружие поддержки с большим боезапасом для продолжительного огня.", "سلاح دعم بسعة ذخيرة كبيرة لإطلاق نار متواصل.", "継続的な射撃を行うための大容量弾薬を備えた支援火器。", "지속 사격을 위해 탄약 용량이 큰 지원 화기.", "拥有较大弹药容量、适合持续火力压制的支援武器。", "लगातार फायरिंग के लिए बड़ी गोला-बारूद क्षमता वाला सहायक हथियार।", "Arma di supporto con grande capacità di munizioni per il fuoco prolungato.");
            Add("arsenal.desc.sidearm", "Компактна резервна зброя, яку зручно швидко діставати в небезпечний момент.", "Compact backup weapon that can be drawn quickly in a dangerous moment.", "Kompaktowa broń zapasowa, którą można szybko dobyć w niebezpiecznej sytuacji.", "Kompaktní záložní zbraň, kterou lze rychle vytáhnout v nebezpečné chvíli.", "Kompakte Ersatzwaffe, die in Gefahr schnell gezogen werden kann.", "Arme secondaire compacte, facile à dégainer rapidement en cas de danger.", "Arma secundaria compacta que puede desenfundarse rápidamente en un momento peligroso.", "Arma reserva compacta que pode ser sacada rapidamente em uma situação perigosa.", "Arma reserva compacta que pode ser sacada rapidamente em uma situação perigosa.", "Tehlikeli bir anda hızla çekilebilen kompakt yedek silah.", "Компактное запасное оружие, которое можно быстро достать в опасный момент.", "سلاح احتياطي صغير يسهل سحبه بسرعة عند الخطر.", "危険な場面ですぐに取り出せるコンパクトな予備武器。", "위급한 순간 빠르게 꺼낼 수 있는 소형 보조 무기.", "可在危险时刻迅速拔出的紧凑型备用武器。", "खतरे के समय तुरंत निकाला जा सकने वाला छोटा बैकअप हथियार।", "Arma secondaria compatta da estrarre rapidamente nei momenti di pericolo.");
            Add("arsenal.desc.melee", "Зброя для безшумного бою на дуже короткій дистанції.", "Weapon for silent combat at very close range.", "Broń do cichej walki na bardzo krótkim dystansie.", "Zbraň pro tichý boj na velmi krátkou vzdálenost.", "Waffe für lautlosen Kampf auf sehr kurze Distanz.", "Arme destinée au combat silencieux à très courte portée.", "Arma para combate silencioso a muy corta distancia.", "Arma para combate silencioso a curtíssima distância.", "Arma para combate silencioso a curtíssima distância.", "Çok yakın mesafede sessiz çatışma için silah.", "Оружие для бесшумного боя на очень короткой дистанции.", "سلاح للقتال الصامت من مسافة قريبة جدًا.", "至近距離での静かな戦闘に使う武器。", "매우 가까운 거리에서 조용히 전투할 때 사용하는 무기.", "用于极近距离无声战斗的武器。", "बहुत कम दूरी पर शांत मुकाबले के लिए हथियार।", "Arma per il combattimento silenzioso a distanza ravvicinata.");
            Add("arsenal.desc.tactical", "Тактичний предмет для підтримки, захисту, лікування або контролю ділянки.", "Tactical equipment for support, defense, healing, or area control.", "Wyposażenie taktyczne do wsparcia, obrony, leczenia lub kontroli terenu.", "Taktické vybavení pro podporu, obranu, léčení nebo kontrolu prostoru.", "Taktische Ausrüstung zur Unterstützung, Verteidigung, Heilung oder Gebietskontrolle.", "Équipement tactique pour le soutien, la défense, les soins ou le contrôle d’une zone.", "Equipo táctico para apoyo, defensa, curación o control de una zona.", "Equipamento tático para apoio, defesa, cura ou controle de área.", "Equipamento tático para apoio, defesa, cura ou controle de área.", "Destek, savunma, iyileştirme veya alan kontrolü için taktik ekipman.", "Тактическое снаряжение для поддержки, защиты, лечения или контроля участка.", "معدات تكتيكية للدعم أو الدفاع أو العلاج أو السيطرة على منطقة.", "支援、防御、回復、エリア制圧に使う戦術装備。", "지원, 방어, 회복 또는 지역 통제를 위한 전술 장비.", "用于支援、防御、治疗或区域控制的战术装备。", "सहायता, रक्षा, उपचार या क्षेत्र नियंत्रण के लिए सामरिक उपकरण।", "Equipaggiamento tattico per supporto, difesa, cura o controllo dell’area.");
            Add("arsenal.description", "Опис предмета та його призначення.", "Item description and intended use.", "Opis przedmiotu i jego przeznaczenie.", "Popis předmětu a jeho určení.", "Beschreibung des Gegenstands und seiner Verwendung.", "Description de l’objet et de son usage.", "Descripción del objeto y su uso.", "Descrição do item e sua finalidade.", "Descrição do item e sua finalidade.", "Eşyanın açıklaması ve kullanım amacı.", "Описание предмета и его назначение.", "وصف العنصر والغرض منه.", "アイテムの説明と用途。", "아이템 설명 및 용도.", "物品说明及其用途。", "वस्तु का विवरण और उसका उद्देश्य।", "Descrizione dell’oggetto e del suo utilizzo.");
        }

        void ValidateTranslations()
        {
            if (Supported.Length != NativeLanguageNames.Length)
                Debug.LogError("Localization language list and native display names are out of sync.");

            if (Enum.GetValues(typeof(GameLanguage)).Length != Supported.Length + 1)
                Debug.LogError("GameLanguage enum contains a language missing from the supported language list.");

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

        void Add(string key, params string[] values)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                Debug.LogError("Localization key cannot be empty.");
                return;
            }

            if (translations.ContainsKey(key))
            {
                Debug.LogError("Duplicate localization key: " + key);
                return;
            }

            translations.Add(key, values);
        }
    }
}
