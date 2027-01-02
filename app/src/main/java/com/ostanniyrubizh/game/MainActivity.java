package com.ostanniyrubizh.game;

import android.app.Activity;
import android.os.Bundle;
import android.view.WindowManager;
import android.view.MotionEvent;
import android.opengl.GLSurfaceView;
import android.widget.FrameLayout;
import android.widget.TextView;
import android.widget.Toast;
import android.widget.EditText;
import android.widget.Spinner;
import android.widget.ArrayAdapter;
import android.widget.SeekBar;
import android.widget.LinearLayout;
import android.graphics.Color;
import android.graphics.Typeface;
import android.graphics.drawable.GradientDrawable;
import android.view.Gravity;
import android.view.View;
import android.os.Handler;
import android.os.Looper;
import android.content.SharedPreferences;
import android.content.ClipboardManager;
import android.content.ClipData;
import com.android.billingclient.api.BillingClient;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.PendingPurchasesParams;
import com.android.billingclient.api.ProductDetails;
import com.android.billingclient.api.QueryProductDetailsParams;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

public class MainActivity extends Activity {
    private GameSurface game;
    private TextView hud, crosshairOverlay, outfitLabel, weatherLabel, fireLabel, medkitLabel, reloadLabel, lootLabel, inventoryLabel, inventoryPanel, mapLabel, mapPanel, shopLabel, shopBalance;
    private LinearLayout shopPanel, reportPanel, committeePanel, ownerPanel, trainingPanel, weeklyPanel, profilePanel, modePanel, friendsPanel;
    private LinearLayout demoFeedbackPanel;
    private EditText nicknameInput;
    private TextView profileNameLabel;
    private TextView weeklyCountdown;
    private EditText reportPlayerInput, reportDetailsInput;
    private Spinner reportReasonSpinner;
    private TextView reportCountLabel;
    private BillingClient billingClient;
    private SharedPreferences gamePrefs;
    private int lastRewardedKills = 0;
    private int coinBalance = 0;
    private int rubyBalance = 0;
    private float aimSensitivity = 0.006f;
    private final Map<String, TextView> rubyPriceViews = new HashMap<>();
    private final Map<String, ProductDetails> rubyProducts = new HashMap<>();
    private static final String[] RUBY_PRODUCT_IDS = {"rubies_100", "rubies_550", "rubies_1200"};
    private final Handler handler = new Handler(Looper.getMainLooper());
    private final Runnable refresh = new Runnable() {
        @Override public void run() {
            if (game != null && hud != null) {
                int currentKills = game.renderer.getKills();
                if (currentKills < lastRewardedKills) lastRewardedKills = 0;
                if (currentKills > lastRewardedKills) {
                    coinBalance += (currentKills - lastRewardedKills) * 10;
                    gamePrefs.edit().putInt("coin_balance", coinBalance).apply();
                    lastRewardedKills = currentKills;
                }
                hud.setText("ОСТАННІЙ РУБІЖ  •  GREYSTONE\nГРАВЕЦЬ: " + gamePrefs.getString("player_nickname", "Без імені") + "   •   " + getModeDisplayName() + "\nМОНЕТИ: " + coinBalance + "   РУБІНИ: " + rubyBalance + " ♦\n" + (game.renderer.isTrainingMode() ? game.renderer.getTrainingStats() : game.renderer.getHudStats()));
                if (inventoryPanel != null && inventoryPanel.getVisibility() == View.VISIBLE) inventoryPanel.setText(game.renderer.getInventoryText());
                if (mapPanel != null && mapPanel.getVisibility() == View.VISIBLE) mapPanel.setText(game.renderer.getMapText());
                if (fireLabel != null) fireLabel.setText("ВОГОНЬ  •  " + game.renderer.getCurrentAmmo() + " / " + game.renderer.getCurrentReserve());
                if (shopBalance != null) shopBalance.setText("ВАШ БАЛАНС: " + rubyBalance + " ♦");
                if (weeklyCountdown != null && weeklyPanel.getVisibility() == View.VISIBLE) weeklyCountdown.setText(getWeeklyDuelCountdown());
                handler.postDelayed(this, 700);
            }
        }
    };
    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        getWindow().setFlags(WindowManager.LayoutParams.FLAG_FULLSCREEN, WindowManager.LayoutParams.FLAG_FULLSCREEN);
        getWindow().getDecorView().setSystemUiVisibility(5894 | 1024 | 512);
        gamePrefs = getSharedPreferences("last_frontier_data", MODE_PRIVATE);
        rubyBalance = gamePrefs.getInt("ruby_balance", 0);
        coinBalance = gamePrefs.getInt("coin_balance", 0);
        FrameLayout root = new FrameLayout(this);
        game = new GameSurface();
        root.addView(game, new FrameLayout.LayoutParams(-1, -1));

        crosshairOverlay = new TextView(this);
        crosshairOverlay.setTextColor(Color.WHITE);
        crosshairOverlay.setTextSize(25);
        crosshairOverlay.setTypeface(Typeface.MONOSPACE, Typeface.BOLD);
        crosshairOverlay.setGravity(Gravity.CENTER);
        crosshairOverlay.setShadowLayer(3, 1, 1, Color.BLACK);
        crosshairOverlay.setClickable(false);
        crosshairOverlay.setFocusable(false);
        updateCrosshair();
        FrameLayout.LayoutParams crosshairParams = new FrameLayout.LayoutParams(-2, -2, Gravity.CENTER);
        root.addView(crosshairOverlay, crosshairParams);

        hud = new TextView(this);
        hud.setTextColor(Color.WHITE);
        hud.setTextSize(13);
        hud.setTypeface(Typeface.DEFAULT_BOLD);
        hud.setGravity(Gravity.TOP | Gravity.LEFT);
        hud.setPadding(22, 16, 22, 12);
        hud.setShadowLayer(5, 1, 2, Color.BLACK);
        root.addView(hud, new FrameLayout.LayoutParams(-2, -2, Gravity.TOP | Gravity.LEFT));

        LinearLayout controls = new LinearLayout(this);
        controls.setOrientation(LinearLayout.VERTICAL);
        controls.setGravity(Gravity.RIGHT);
        controls.setPadding(8, 12, 16, 8);
        outfitLabel = makeButton("ОДЯГ: РОЗВІДНИК");
        weatherLabel = makeButton("ПОГОДА: ЯСНО");
        outfitLabel.setOnClickListener(v -> onGameThread(() -> { game.renderer.nextOutfit(); runOnUiThread(this::updateLabels); }));
        weatherLabel.setOnClickListener(v -> onGameThread(() -> { game.renderer.nextWeather(); runOnUiThread(this::updateLabels); }));
        controls.addView(outfitLabel);
        controls.addView(weatherLabel);
        TextView profileButton = makeButton("ПРОФІЛЬ ГРАВЦЯ");
        profileButton.setOnClickListener(v -> {
            profilePanel.setVisibility(profilePanel.getVisibility() == View.VISIBLE ? View.GONE : View.VISIBLE);
            trainingPanel.setVisibility(View.GONE);
            weeklyPanel.setVisibility(View.GONE);
            reportPanel.setVisibility(View.GONE);
            committeePanel.setVisibility(View.GONE);
            ownerPanel.setVisibility(View.GONE);
            shopPanel.setVisibility(View.GONE);
        });
        controls.addView(profileButton);
        TextView modeButton = makeButton("РЕЖИМ ГРИ: " + getModeDisplayName());
        modeButton.setOnClickListener(v -> {
            boolean open = modePanel.getVisibility() != View.VISIBLE;
            modePanel.setVisibility(open ? View.VISIBLE : View.GONE);
            profilePanel.setVisibility(View.GONE);
            trainingPanel.setVisibility(View.GONE);
            weeklyPanel.setVisibility(View.GONE);
            reportPanel.setVisibility(View.GONE);
            committeePanel.setVisibility(View.GONE);
            ownerPanel.setVisibility(View.GONE);
            shopPanel.setVisibility(View.GONE);
        });
        controls.addView(modeButton);
        TextView friendsButton = makeButton("ДРУЗІ / ЗАПРОСИТИ");
        friendsButton.setOnClickListener(v -> {
            boolean open = friendsPanel.getVisibility() != View.VISIBLE;
            friendsPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            modePanel.setVisibility(View.GONE);
            profilePanel.setVisibility(View.GONE);
            trainingPanel.setVisibility(View.GONE);
            weeklyPanel.setVisibility(View.GONE);
            reportPanel.setVisibility(View.GONE);
            committeePanel.setVisibility(View.GONE);
            ownerPanel.setVisibility(View.GONE);
            shopPanel.setVisibility(View.GONE);
        });
        controls.addView(friendsButton);
        TextView demoFeedbackButton = makeButton("ВІДГУК ПРО ДЕМО");
        demoFeedbackButton.setOnClickListener(v -> {
            boolean open = demoFeedbackPanel.getVisibility() != View.VISIBLE;
            demoFeedbackPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            friendsPanel.setVisibility(View.GONE);
            modePanel.setVisibility(View.GONE);
            profilePanel.setVisibility(View.GONE);
            trainingPanel.setVisibility(View.GONE);
            weeklyPanel.setVisibility(View.GONE);
            reportPanel.setVisibility(View.GONE);
            committeePanel.setVisibility(View.GONE);
            ownerPanel.setVisibility(View.GONE);
            shopPanel.setVisibility(View.GONE);
        });
        controls.addView(demoFeedbackButton);
        TextView helpButton = makeButton("ЯК ГРАТИ • ДОПОМОГА");
        helpButton.setOnClickListener(v -> new android.app.AlertDialog.Builder(this)
            .setTitle("ОСТАННІЙ РУБІЖ • ПАМ’ЯТКА ДЕМО")
            .setMessage("КЕРУВАННЯ\\nЛіва половина екрана — рух персонажа. Проведи пальцем у потрібний бік.\\nПрава половина — поворот камери.\\n\\nБІЙ\\n«ВОГОНЬ» — постріл. «ПЕРЕЗАРЯДКА» — поповнити магазин. «ЗМІНИТИ ЗБРОЮ» — перемкнути автомат і пістолет.\\n\\nВИЖИВАННЯ\\nЗбирай ящик Greystone та здобич після перемоги над ботами. Аптечка відновлює здоров’я. Слідкуй за здоров’ям і бронею.\\n\\nРЕЖИМИ\\nСОЛО, ДУО та СКВАД поки лише локальний вибір у демо. Онлайн-команди, друзі та матчі ще не підключені.\\n\\nЦЕ ДЕМО\\nУ грі є тренувальні боти, острів Greystone та базові механіки. Для онлайн-гри на 50 гравців потрібен окремий сервер.")
            .setPositiveButton("ЗРОЗУМІЛО", null)
            .show());
        controls.addView(helpButton);
        TextView trainingButton = makeButton("НАВЧАЛЬНИЙ ДВІР");
        trainingButton.setOnClickListener(v -> {
            boolean open = trainingPanel.getVisibility() != View.VISIBLE;
            trainingPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            reportPanel.setVisibility(View.GONE);
            committeePanel.setVisibility(View.GONE);
            ownerPanel.setVisibility(View.GONE);
            shopPanel.setVisibility(View.GONE);
        });
        controls.addView(trainingButton);
        TextView weeklyButton = makeButton("ЩОТИЖНЕВА ГРА • 1 ♦");
        weeklyButton.setOnClickListener(v -> {
            boolean open = weeklyPanel.getVisibility() != View.VISIBLE;
            weeklyPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            trainingPanel.setVisibility(View.GONE);
            reportPanel.setVisibility(View.GONE);
            committeePanel.setVisibility(View.GONE);
            ownerPanel.setVisibility(View.GONE);
            shopPanel.setVisibility(View.GONE);
        });
        controls.addView(weeklyButton);
        TextView reportButton = makeButton("СКАРГА / МОДЕРАТОРИ");
        reportButton.setOnClickListener(v -> {
            boolean open = reportPanel.getVisibility() != View.VISIBLE;
            reportPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            committeePanel.setVisibility(View.GONE);
        });
        controls.addView(reportButton);
        TextView committeeButton = makeButton("КОМІСІЯ ЧЕСНОЇ ГРИ");
        committeeButton.setOnClickListener(v -> {
            boolean open = committeePanel.getVisibility() != View.VISIBLE;
            committeePanel.setVisibility(open ? View.VISIBLE : View.GONE);
            reportPanel.setVisibility(View.GONE);
        });
        controls.addView(committeeButton);
        TextView ownerButton = makeButton("ПРИВІЛЕЇ ВЛАСНИКА");
        ownerButton.setOnClickListener(v -> {
            boolean open = ownerPanel.getVisibility() != View.VISIBLE;
            ownerPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            reportPanel.setVisibility(View.GONE);
            committeePanel.setVisibility(View.GONE);
            shopPanel.setVisibility(View.GONE);
        });
        controls.addView(ownerButton);
        shopLabel = makeButton("МАГАЗИН РУБІНІВ");
        shopLabel.setOnClickListener(v -> {
            boolean open = shopPanel.getVisibility() != View.VISIBLE;
            shopPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            shopLabel.setText(open ? "ЗАКРИТИ МАГАЗИН" : "МАГАЗИН РУБІНІВ");
        });
        controls.addView(shopLabel);
        TextView weaponLabel = makeButton("ЗМІНИТИ ЗБРОЮ");
        weaponLabel.setOnClickListener(v -> onGameThread(() -> { game.renderer.switchWeapon(); runOnUiThread(() -> weaponLabel.setText("ЗБРОЯ: " + game.renderer.getWeaponName())); }));
        controls.addView(weaponLabel);
        fireLabel = makeButton("ВОГОНЬ  •  12");
        fireLabel.setOnClickListener(v -> onGameThread(() -> game.renderer.fire()));
        controls.addView(fireLabel);
        reloadLabel = makeButton("ПЕРЕЗАРЯДКА");
        reloadLabel.setOnClickListener(v -> onGameThread(() -> game.renderer.reload()));
        controls.addView(reloadLabel);
        medkitLabel = makeButton("АПТЕЧКА  •  +40");
        medkitLabel.setOnClickListener(v -> onGameThread(() -> { game.renderer.useMedkit(); runOnUiThread(() -> medkitLabel.setText("АПТЕЧКА  •  " + game.renderer.getMedkits())); }));
        controls.addView(medkitLabel);
        lootLabel = makeButton("ОБШУКАТИ ЯЩИК");
        lootLabel.setOnClickListener(v -> onGameThread(() -> { game.renderer.collectSupply(); runOnUiThread(() -> lootLabel.setText(game.renderer.getLootMessage())); }));
        controls.addView(lootLabel);
        inventoryLabel = makeButton("ІНВЕНТАР");
        inventoryLabel.setOnClickListener(v -> {
            boolean open = inventoryPanel.getVisibility() != View.VISIBLE;
            inventoryPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            inventoryLabel.setText(open ? "ЗАКРИТИ ІНВЕНТАР" : "ІНВЕНТАР");
            if (open) inventoryPanel.setText(game.renderer.getInventoryText());
        });
        controls.addView(inventoryLabel);
        mapLabel = makeButton("КАРТА МІСЦЕВОСТІ");
        mapLabel.setOnClickListener(v -> {
            boolean open = mapPanel.getVisibility() != View.VISIBLE;
            mapPanel.setVisibility(open ? View.VISIBLE : View.GONE);
            mapLabel.setText(open ? "ЗАКРИТИ КАРТУ" : "КАРТА МІСЦЕВОСТІ");
            if (open) mapPanel.setText(game.renderer.getMapText());
        });
        controls.addView(mapLabel);
        TextView restartLabel = makeButton("ПОЧАТИ ЗАНОВО");
        restartLabel.setOnClickListener(v -> {
            onGameThread(() -> { game.renderer.restart(); runOnUiThread(() -> {
                lootLabel.setText("ОБШУКАТИ ЯЩИК");
                medkitLabel.setText("АПТЕЧКА  •  +40");
                inventoryPanel.setVisibility(View.GONE);
                inventoryLabel.setText("ІНВЕНТАР");
            }); });
        });
        controls.addView(restartLabel);
        inventoryPanel = new TextView(this);
        inventoryPanel.setTextColor(Color.WHITE);
        inventoryPanel.setTextSize(15);
        inventoryPanel.setTypeface(Typeface.MONOSPACE, Typeface.BOLD);
        inventoryPanel.setPadding(26, 22, 26, 22);
        inventoryPanel.setBackgroundColor(0xE6192822);
        inventoryPanel.setText(game.renderer.getInventoryText());
        inventoryPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams inventoryParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        inventoryParams.setMargins(30, 30, 30, 30);
        root.addView(inventoryPanel, inventoryParams);
        mapPanel = new TextView(this);
        mapPanel.setTextColor(Color.WHITE);
        mapPanel.setTextSize(13);
        mapPanel.setTypeface(Typeface.MONOSPACE, Typeface.BOLD);
        mapPanel.setPadding(20, 18, 20, 18);
        mapPanel.setBackgroundColor(0xE6192822);
        mapPanel.setText(game.renderer.getMapText());
        mapPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams mapParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        mapParams.setMargins(18, 18, 18, 18);
        root.addView(mapPanel, mapParams);
        shopPanel = new LinearLayout(this);
        shopPanel.setOrientation(LinearLayout.VERTICAL);
        shopPanel.setPadding(28, 24, 28, 24);
        shopPanel.setBackgroundColor(0xF01B2923);
        shopPanel.setGravity(Gravity.CENTER_HORIZONTAL);
        TextView shopTitle = new TextView(this);
        shopTitle.setText("МАГАЗИН РУБІНІВ");
        shopTitle.setTextColor(0xFFFFD76A);
        shopTitle.setTextSize(22);
        shopTitle.setTypeface(Typeface.DEFAULT_BOLD);
        shopPanel.addView(shopTitle);
        shopBalance = new TextView(this);
        shopBalance.setText("ВАШ БАЛАНС: " + rubyBalance + " ♦");
        shopBalance.setTextColor(Color.WHITE);
        shopBalance.setTextSize(17);
        shopBalance.setPadding(0, 14, 0, 18);
        shopPanel.addView(shopBalance);
        addRubyOffer(shopPanel, "СТАРТОВИЙ НАБІР", "100 ♦", "rubies_100");
        addRubyOffer(shopPanel, "ПОПУЛЯРНИЙ НАБІР", "550 ♦", "rubies_550");
        addRubyOffer(shopPanel, "ВЕЛИКИЙ НАБІР", "1 200 ♦", "rubies_1200");
        TextView shopNote = new TextView(this);
        shopNote.setText("Ціни завантажуються з Google Play. Купівля стане доступною після налаштування товарів у Play Console та захищеної серверної перевірки платежів.");
        shopNote.setTextColor(0xFFD6DED8);
        shopNote.setTextSize(12);
        shopNote.setPadding(0, 14, 0, 0);
        shopPanel.addView(shopNote);
        shopPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams shopParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        shopParams.setMargins(28, 24, 28, 24);
        root.addView(shopPanel, shopParams);

        reportPanel = new LinearLayout(this);
        reportPanel.setOrientation(LinearLayout.VERTICAL);
        reportPanel.setPadding(22, 18, 22, 18);
        reportPanel.setBackgroundColor(0xF01B2923);
        TextView reportTitle = new TextView(this);
        reportTitle.setText("СКАРГА НА ГРАВЦЯ СВОЄЇ КОМАНДИ");
        reportTitle.setTextColor(0xFFFFD76A);
        reportTitle.setTextSize(18);
        reportTitle.setTypeface(Typeface.DEFAULT_BOLD);
        reportPanel.addView(reportTitle);
        TextView reportHint = new TextView(this);
        reportHint.setText("Вкажи нік, причину та конкретні факти. Слабка гра сама по собі не є порушенням.");
        reportHint.setTextColor(Color.WHITE);
        reportHint.setTextSize(12);
        reportHint.setPadding(0, 8, 0, 10);
        reportPanel.addView(reportHint);
        reportPlayerInput = new EditText(this);
        reportPlayerInput.setSingleLine(true);
        reportPlayerInput.setHint("Нік гравця зі своєї команди");
        reportPlayerInput.setTextColor(Color.WHITE);
        reportPlayerInput.setHintTextColor(0xFFB8C5BC);
        reportPlayerInput.setBackgroundColor(0xFF304238);
        reportPanel.addView(reportPlayerInput, new LinearLayout.LayoutParams(-1, -2));
        reportReasonSpinner = new Spinner(this);
        String[] reasons = {"Чіти / сторонні програми", "Навмисно шкодить команді", "Образи або погрози", "Видає позицію команди", "Інше порушення"};
        ArrayAdapter<String> reasonAdapter = new ArrayAdapter<>(this, android.R.layout.simple_spinner_item, reasons);
        reasonAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        reportReasonSpinner.setAdapter(reasonAdapter);
        reportPanel.addView(reportReasonSpinner);
        reportDetailsInput = new EditText(this);
        reportDetailsInput.setHint("Опиши, що сталося (матч, час, докази)");
        reportDetailsInput.setTextColor(Color.WHITE);
        reportDetailsInput.setHintTextColor(0xFFB8C5BC);
        reportDetailsInput.setMinLines(2);
        reportDetailsInput.setGravity(Gravity.TOP);
        reportDetailsInput.setBackgroundColor(0xFF304238);
        reportPanel.addView(reportDetailsInput, new LinearLayout.LayoutParams(-1, -2));
        TextView submitReport = makeButton("НАДІСЛАТИ СКАРГУ");
        submitReport.setOnClickListener(v -> submitPlayerReport());
        reportPanel.addView(submitReport);
        reportCountLabel = new TextView(this);
        reportCountLabel.setTextColor(0xFFD6DED8);
        reportCountLabel.setTextSize(11);
        reportCountLabel.setText("Скарги зберігаються на цьому пристрої; онлайн-передавання ще потребує серверу.");
        reportPanel.addView(reportCountLabel);
        reportPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams reportParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        reportParams.setMargins(24, 24, 24, 24);
        root.addView(reportPanel, reportParams);

        committeePanel = new LinearLayout(this);
        committeePanel.setOrientation(LinearLayout.VERTICAL);
        committeePanel.setPadding(24, 20, 24, 20);
        committeePanel.setBackgroundColor(0xF01B2923);
        TextView committeeTitle = new TextView(this);
        committeeTitle.setText("КОМІСІЯ ЧЕСНОЇ ГРИ • 7 ОСІБ");
        committeeTitle.setTextColor(0xFFFFD76A);
        committeeTitle.setTextSize(18);
        committeeTitle.setTypeface(Typeface.DEFAULT_BOLD);
        committeePanel.addView(committeeTitle);
        TextView committeeRoster = new TextView(this);
        committeeRoster.setTextColor(Color.WHITE);
        committeeRoster.setTextSize(14);
        committeeRoster.setPadding(0, 12, 0, 12);
        committeeRoster.setText("1. Ти — засновник комісії\\n2. ChatGPT — помічник з аналізу матеріалів\\n3–7. П’ять відібраних гравців\\n\\nВідбір п’ятьох: тест на знання правил, перевірка чесної гри та відбіркове змагання. До складу потрапляють п’ять переможців, які пройшли всі перевірки. Остаточне рішення щодо покарання має ухвалюватися за доказами та голосуванням.");
        committeePanel.addView(committeeRoster);
        TextView committeeNote = new TextView(this);
        committeeNote.setText("Поки що це правила та макет комісії. Реальний відбір, голосування й передавання скарг усім членам комісії запрацюють після підключення онлайн-серверу.");
        committeeNote.setTextColor(0xFFD6DED8);
        committeeNote.setTextSize(11);
        committeePanel.addView(committeeNote);
        committeePanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams committeeParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        committeeParams.setMargins(24, 24, 24, 24);
        root.addView(committeePanel, committeeParams);

        ownerPanel = new LinearLayout(this);
        ownerPanel.setOrientation(LinearLayout.VERTICAL);
        ownerPanel.setPadding(24, 20, 24, 20);
        ownerPanel.setBackgroundColor(0xF01B2923);
        TextView ownerTitle = new TextView(this);
        ownerTitle.setText("АКАУНТ ВЛАСНИКА");
        ownerTitle.setTextColor(0xFFFFD76A);
        ownerTitle.setTextSize(20);
        ownerTitle.setTypeface(Typeface.DEFAULT_BOLD);
        ownerPanel.addView(ownerTitle);
        TextView ownerInfo = new TextView(this);
        ownerInfo.setTextColor(Color.WHITE);
        ownerInfo.setTextSize(14);
        ownerInfo.setPadding(0, 12, 0, 12);
        ownerInfo.setText("Для власника передбачено безкоштовні рубіни, усі скіни, костюми, оформлення зброї та ексклюзивні предмети.\\n\\nСТАТУС: очікує захищеної авторизації сервера.\\n\\nУ цій тестовій версії ще немає облікових записів і сервера, тому гра поки не може безпечно відрізнити твій акаунт від акаунтів інших гравців. Переваги не активуються локально, щоб інші не могли підробити права власника.");
        ownerPanel.addView(ownerInfo);
        TextView ownerClose = makeButton("ЗАКРИТИ");
        ownerClose.setOnClickListener(v -> ownerPanel.setVisibility(View.GONE));
        ownerPanel.addView(ownerClose);
        ownerPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams ownerParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        ownerParams.setMargins(24, 24, 24, 24);
        root.addView(ownerPanel, ownerParams);

        profilePanel = new LinearLayout(this);
        profilePanel.setOrientation(LinearLayout.VERTICAL);
        profilePanel.setPadding(24, 20, 24, 20);
        profilePanel.setBackgroundColor(0xF01B2923);
        TextView profileTitle = new TextView(this);
        profileTitle.setText("СТВОРЕННЯ ПЕРСОНАЖА");
        profileTitle.setTextColor(0xFFFFD76A);
        profileTitle.setTextSize(20);
        profileTitle.setTypeface(Typeface.DEFAULT_BOLD);
        profilePanel.addView(profileTitle);
        TextView profileHint = new TextView(this);
        profileHint.setText("Придумай ім’я, яке бачитимуть інші гравці. Воно має бути унікальним після підключення онлайн-сервера.");
        profileHint.setTextColor(Color.WHITE);
        profileHint.setTextSize(14);
        profileHint.setPadding(0, 12, 0, 12);
        profilePanel.addView(profileHint);
        nicknameInput = new EditText(this);
        nicknameInput.setSingleLine(true);
        nicknameInput.setHint("Ім’я персонажа");
        nicknameInput.setTextColor(Color.WHITE);
        nicknameInput.setHintTextColor(0xFFB9C6BE);
        nicknameInput.setText(gamePrefs.getString("player_nickname", ""));
        nicknameInput.setPadding(14, 12, 14, 12);
        nicknameInput.setBackgroundColor(0xFF35463D);
        profilePanel.addView(nicknameInput);
        TextView saveProfile = makeButton("ЗБЕРЕГТИ ІМ’Я");
        saveProfile.setOnClickListener(v -> {
            String nickname = nicknameInput.getText().toString().trim();
            if (nickname.length() < 3 || nickname.length() > 16) {
                Toast.makeText(this, "Ім’я має містити від 3 до 16 символів.", Toast.LENGTH_LONG).show();
                return;
            }
            if (!nickname.matches("[\\p{L}0-9_ ]+")) {
                Toast.makeText(this, "Дозволені літери, цифри, пробіл і нижнє підкреслення.", Toast.LENGTH_LONG).show();
                return;
            }
            gamePrefs.edit().putString("player_nickname", nickname).apply();
            if (profileNameLabel != null) profileNameLabel.setText("ГРАВЕЦЬ: " + nickname);
            Toast.makeText(this, "Ім’я персонажа збережено на цьому пристрої.", Toast.LENGTH_LONG).show();
            profilePanel.setVisibility(View.GONE);
        });
        profilePanel.addView(saveProfile);
        profileNameLabel = new TextView(this);
        profileNameLabel.setTextColor(0xFFFFD76A);
        profileNameLabel.setTextSize(13);
        profileNameLabel.setPadding(0, 10, 0, 0);
        profileNameLabel.setText(gamePrefs.getString("player_nickname", "").isEmpty() ? "ПЕРСОНАЖ ЩЕ НЕ СТВОРЕНИЙ" : "ГРАВЕЦЬ: " + gamePrefs.getString("player_nickname", ""));
        profilePanel.addView(profileNameLabel);
        TextView authNote = new TextView(this);
        authNote.setText("Це поки локальний профіль. Реєстрація через пошту, пароль, підтвердження адреси, унікальні ніки між усіма гравцями та відновлення пароля запрацюють після створення захищеного сервера. Не вводь тут пароль від пошти.");
        authNote.setTextColor(0xFFD6DED8);
        authNote.setTextSize(11);
        authNote.setPadding(0, 12, 0, 8);
        profilePanel.addView(authNote);
        TextView closeProfile = makeButton("ЗАКРИТИ");
        closeProfile.setOnClickListener(v -> profilePanel.setVisibility(View.GONE));
        profilePanel.addView(closeProfile);
        profilePanel.setVisibility(gamePrefs.getString("player_nickname", "").isEmpty() ? View.VISIBLE : View.GONE);
        FrameLayout.LayoutParams profileParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        profileParams.setMargins(24, 24, 24, 24);
        root.addView(profilePanel, profileParams);

        modePanel = new LinearLayout(this);
        modePanel.setOrientation(LinearLayout.VERTICAL);
        modePanel.setPadding(24, 22, 24, 22);
        modePanel.setBackgroundColor(0xF01B2923);
        TextView modeTitle = new TextView(this);
        modeTitle.setText("ОБЕРИ РЕЖИМ ГРИ");
        modeTitle.setTextColor(0xFFFFD76A);
        modeTitle.setTextSize(20);
        modeTitle.setTypeface(Typeface.DEFAULT_BOLD);
        modePanel.addView(modeTitle);
        TextView modeHint = new TextView(this);
        modeHint.setText("СОЛО — кожен сам за себе. ДУО — гра удвох із другом. СКВАД — команда з п’яти гравців.");
        modeHint.setTextColor(Color.WHITE);
        modeHint.setTextSize(14);
        modeHint.setPadding(0, 12, 0, 14);
        modePanel.addView(modeHint);
        String[] modeKeys = {"solo", "duo", "squad"};
        String[] modeNames = {"СОЛО", "ДУО", "СКВАД • 5 ГРАВЦІВ"};
        for (int i = 0; i < modeKeys.length; i++) {
            final String key = modeKeys[i];
            final String name = modeNames[i];
            TextView choice = makeButton(name);
            choice.setOnClickListener(v -> {
                gamePrefs.edit().putString("game_mode", key).apply();
                modeButton.setText("РЕЖИМ ГРИ: " + getModeDisplayName());
                modePanel.setVisibility(View.GONE);
                Toast.makeText(this, "Обрано режим: " + getModeDisplayName(), Toast.LENGTH_SHORT).show();
            });
            modePanel.addView(choice);
        }
        TextView modeServerNote = new TextView(this);
        modeServerNote.setText("Вибір режиму збережено на пристрої. Онлайн-підбір суперників, запрошення друга та команди запрацюють після підключення сервера. Сам вибір поки не змінює склад ботів або матч.");
        modeServerNote.setTextColor(0xFFD6DED8);
        modeServerNote.setTextSize(11);
        modeServerNote.setPadding(0, 12, 0, 10);
        modePanel.addView(modeServerNote);
        TextView modeClose = makeButton("ЗАКРИТИ");
        modeClose.setOnClickListener(v -> modePanel.setVisibility(View.GONE));
        modePanel.addView(modeClose);
        modePanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams modeParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        modeParams.setMargins(24, 24, 24, 24);
        root.addView(modePanel, modeParams);

        friendsPanel = new LinearLayout(this);
        friendsPanel.setOrientation(LinearLayout.VERTICAL);
        friendsPanel.setPadding(24, 22, 24, 22);
        friendsPanel.setBackgroundColor(0xF01B2923);
        TextView friendsTitle = new TextView(this);
        friendsTitle.setText("ДРУЗІ • ЗАПРОШЕННЯ В ДУО");
        friendsTitle.setTextColor(0xFFFFD76A);
        friendsTitle.setTextSize(19);
        friendsTitle.setTypeface(Typeface.DEFAULT_BOLD);
        friendsPanel.addView(friendsTitle);
        TextView friendsHint = new TextView(this);
        friendsHint.setText("Введи точний ігровий нік друга. Запит поки збережеться на цьому пристрої — доставлення запрошення та прийняття другом запрацюють після підключення онлайн-сервера.");
        friendsHint.setTextColor(Color.WHITE);
        friendsHint.setTextSize(13);
        friendsHint.setPadding(0, 10, 0, 12);
        friendsPanel.addView(friendsHint);
        EditText friendNicknameInput = new EditText(this);
        friendNicknameInput.setSingleLine(true);
        friendNicknameInput.setHint("Нік твого друга");
        friendNicknameInput.setTextColor(Color.WHITE);
        friendNicknameInput.setHintTextColor(0xFFB9C6BE);
        friendNicknameInput.setBackgroundColor(0xFF35463D);
        friendsPanel.addView(friendNicknameInput);
        TextView friendRequestStatus = new TextView(this);
        friendRequestStatus.setTextColor(0xFFFFD76A);
        friendRequestStatus.setTextSize(12);
        friendRequestStatus.setPadding(0, 10, 0, 8);
        friendsPanel.addView(friendRequestStatus);
        TextView sendFriendRequest = makeButton("ЗБЕРЕГТИ ЗАПИТ НА ДУО");
        sendFriendRequest.setOnClickListener(v -> {
            String friendNick = friendNicknameInput.getText().toString().trim();
            if (friendNick.length() < 3 || friendNick.length() > 16 || !friendNick.matches("[\\\\p{L}0-9_ ]+")) {
                Toast.makeText(this, "Перевір нік: 3–16 символів, літери, цифри, пробіл або _. ", Toast.LENGTH_LONG).show();
                return;
            }
            String ownNick = gamePrefs.getString("player_nickname", "").trim();
            if (!ownNick.isEmpty() && ownNick.equalsIgnoreCase(friendNick)) {
                Toast.makeText(this, "Не можна запросити самого себе.", Toast.LENGTH_LONG).show();
                return;
            }
            String pending = gamePrefs.getString("local_duo_requests", "");
            boolean exists = false;
            for (String saved : pending.split("\\n")) if (saved.equalsIgnoreCase(friendNick)) exists = true;
            if (!exists) {
                pending = pending.isEmpty() ? friendNick : pending + "\\n" + friendNick;
                gamePrefs.edit().putString("local_duo_requests", pending).apply();
            }
            friendRequestStatus.setText("Локально збережені запити: " + pending.replace("\\n", ", "));
            friendNicknameInput.setText("");
            Toast.makeText(this, "Запит збережено локально. Друг його ще не отримав — потрібен сервер.", Toast.LENGTH_LONG).show();
        });
        friendsPanel.addView(sendFriendRequest);
        String savedRequests = gamePrefs.getString("local_duo_requests", "");
        friendRequestStatus.setText(savedRequests.isEmpty() ? "Запитів ще немає." : "Локально збережені запити: " + savedRequests.replace("\\n", ", "));
        TextView clearFriendRequests = makeButton("ОЧИСТИТИ СПИСОК ЗАПИТІВ");
        clearFriendRequests.setOnClickListener(v -> {
            gamePrefs.edit().remove("local_duo_requests").apply();
            friendRequestStatus.setText("Список локальних запитів очищено.");
            Toast.makeText(this, "Локальний список очищено. Онлайн-запрошень ще немає — сервер не підключено.", Toast.LENGTH_LONG).show();
        });
        friendsPanel.addView(clearFriendRequests);
        TextView friendsClose = makeButton("ЗАКРИТИ");
        friendsClose.setOnClickListener(v -> friendsPanel.setVisibility(View.GONE));
        friendsPanel.addView(friendsClose);
        friendsPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams friendsParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        friendsParams.setMargins(24, 24, 24, 24);
        root.addView(friendsPanel, friendsParams);

        demoFeedbackPanel = new LinearLayout(this);
        demoFeedbackPanel.setOrientation(LinearLayout.VERTICAL);
        demoFeedbackPanel.setPadding(24, 22, 24, 22);
        demoFeedbackPanel.setBackgroundColor(0xF01B2923);
        TextView demoFeedbackTitle = new TextView(this);
        demoFeedbackTitle.setText("ТЕСТУВАННЯ ДЕМО • ВІДГУК");
        demoFeedbackTitle.setTextColor(0xFFFFD76A);
        demoFeedbackTitle.setTextSize(19);
        demoFeedbackTitle.setTypeface(Typeface.DEFAULT_BOLD);
        demoFeedbackPanel.addView(demoFeedbackTitle);
        TextView demoFeedbackHint = new TextView(this);
        demoFeedbackHint.setText("Занотовуй, що зламалося або що хочеш змінити. Відгук збережеться на цьому пристрої, щоб ти міг передати його мені після тестування.");
        demoFeedbackHint.setTextColor(Color.WHITE);
        demoFeedbackHint.setTextSize(13);
        demoFeedbackHint.setPadding(0, 10, 0, 12);
        demoFeedbackPanel.addView(demoFeedbackHint);
        Spinner demoFeedbackType = new Spinner(this);
        String[] demoFeedbackTypes = {"Помилка / не працює", "Керування незручне", "Графіка / персонаж", "Зброя / бій", "Ідея або побажання"};
        ArrayAdapter<String> demoFeedbackAdapter = new ArrayAdapter<>(this, android.R.layout.simple_spinner_item, demoFeedbackTypes);
        demoFeedbackAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        demoFeedbackType.setAdapter(demoFeedbackAdapter);
        demoFeedbackPanel.addView(demoFeedbackType);
        Spinner demoFeedbackPriority = new Spinner(this);
        String[] demoFeedbackPriorities = {"Звичайна важливість", "Важливо — заважає грати", "Критично — гра вилітає / не запускається"};
        ArrayAdapter<String> demoFeedbackPriorityAdapter = new ArrayAdapter<>(this, android.R.layout.simple_spinner_item, demoFeedbackPriorities);
        demoFeedbackPriorityAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        demoFeedbackPriority.setAdapter(demoFeedbackPriorityAdapter);
        demoFeedbackPanel.addView(demoFeedbackPriority);
        EditText demoFeedbackDetails = new EditText(this);
        demoFeedbackDetails.setHint("Опиши, що сталося або що змінити…");
        demoFeedbackDetails.setTextColor(Color.WHITE);
        demoFeedbackDetails.setHintTextColor(0xFFB9C6BE);
        demoFeedbackDetails.setBackgroundColor(0xFF35463D);
        demoFeedbackDetails.setMinLines(3);
        demoFeedbackDetails.setGravity(Gravity.TOP | Gravity.LEFT);
        demoFeedbackPanel.addView(demoFeedbackDetails, new LinearLayout.LayoutParams(-1, -2));
        TextView demoFeedbackStatus = new TextView(this);
        demoFeedbackStatus.setTextColor(0xFFFFD76A);
        demoFeedbackStatus.setTextSize(12);
        demoFeedbackStatus.setPadding(0, 10, 0, 8);
        int savedDemoFeedbackCount = gamePrefs.getInt("demo_feedback_count", 0);
        demoFeedbackStatus.setText("Збережено відгуків на пристрої: " + savedDemoFeedbackCount);
        demoFeedbackPanel.addView(demoFeedbackStatus);
        TextView saveDemoFeedback = makeButton("ЗБЕРЕГТИ ВІДГУК");
        saveDemoFeedback.setOnClickListener(v -> {
            String details = demoFeedbackDetails.getText().toString().trim();
            if (details.length() < 5) {
                Toast.makeText(this, "Опиши детальніше — хоча б 5 символів.", Toast.LENGTH_LONG).show();
                return;
            }
            int count = gamePrefs.getInt("demo_feedback_count", 0) + 1;
            String savedAt = new java.text.SimpleDateFormat("dd.MM.yyyy HH:mm", java.util.Locale.getDefault()).format(new java.util.Date());
            String appVersion = "невідома";
            try {
                android.content.pm.PackageInfo packageInfo = getPackageManager().getPackageInfo(getPackageName(), 0);
                long versionCode = android.os.Build.VERSION.SDK_INT >= 28
                    ? packageInfo.getLongVersionCode() : packageInfo.versionCode;
                appVersion = packageInfo.versionName + " (" + versionCode + ")";
            } catch (Exception ignored) { }
            String playerNickname = gamePrefs.getString("player_nickname", "Без імені");
            String currentMode = getModeDisplayName();
            String deviceInfo = android.os.Build.MANUFACTURER + " " + android.os.Build.MODEL;
            String androidVersion = android.os.Build.VERSION.RELEASE + " (API " + android.os.Build.VERSION.SDK_INT + ")";
            String entry = "Версія гри: " + appVersion
                + "\\nГравець: " + playerNickname
                + "\\nРежим: " + currentMode
                + "\\nПристрій: " + deviceInfo
                + "\\nAndroid: " + androidVersion
                + "\\nДата: " + savedAt
                + "\\nКатегорія: " + demoFeedbackType.getSelectedItem().toString()
                + "\\nВажливість: " + demoFeedbackPriority.getSelectedItem().toString()
                + "\\nОпис: " + details;
            gamePrefs.edit().putInt("demo_feedback_count", count)
                .putString("demo_feedback_" + count, entry).apply();
            demoFeedbackStatus.setText("Збережено відгуків на пристрої: " + count);
            demoFeedbackDetails.setText("");
            Toast.makeText(this, "Відгук збережено на пристрої. Він ще не надісланий розробнику.", Toast.LENGTH_LONG).show();
        });
        demoFeedbackPanel.addView(saveDemoFeedback);
        TextView copyDemoFeedback = makeButton("СКОПІЮВАТИ ВСІ ВІДГУКИ");
        copyDemoFeedback.setOnClickListener(v -> {
            int count = gamePrefs.getInt("demo_feedback_count", 0);
            if (count == 0) {
                Toast.makeText(this, "Поки що відгуків немає.", Toast.LENGTH_SHORT).show();
                return;
            }
            StringBuilder allFeedback = new StringBuilder("ОСТАННІЙ РУБІЖ • ВІДГУКИ ТЕСТУВАЛЬНИКА\\n\\n");
            for (int index = 1; index <= count; index++) {
                String saved = gamePrefs.getString("demo_feedback_" + index, "");
                if (saved != null && !saved.isEmpty()) {
                    allFeedback.append(index).append(". ").append(saved).append("\\n\\n");
                }
            }
            ClipboardManager clipboard = (ClipboardManager) getSystemService(CLIPBOARD_SERVICE);
            if (clipboard != null) {
                clipboard.setPrimaryClip(ClipData.newPlainText("Відгуки демоверсії", allFeedback.toString()));
                Toast.makeText(this, "Усі відгуки скопійовано. Можеш вставити їх у повідомлення.", Toast.LENGTH_LONG).show();
            }
        });
        demoFeedbackPanel.addView(copyDemoFeedback);
        TextView viewDemoFeedback = makeButton("ПЕРЕГЛЯНУТИ ЗБЕРЕЖЕНІ ВІДГУКИ");
        viewDemoFeedback.setOnClickListener(v -> {
            int count = gamePrefs.getInt("demo_feedback_count", 0);
            if (count == 0) {
                Toast.makeText(this, "Поки що відгуків немає.", Toast.LENGTH_SHORT).show();
                return;
            }
            StringBuilder allFeedback = new StringBuilder();
            for (int index = 1; index <= count; index++) {
                String saved = gamePrefs.getString("demo_feedback_" + index, "");
                if (saved != null && !saved.isEmpty()) {
                    allFeedback.append(index).append(". ").append(saved).append("\\n\\n");
                }
            }
            TextView feedbackText = new TextView(this);
            feedbackText.setText(allFeedback.toString());
            feedbackText.setTextColor(Color.WHITE);
            feedbackText.setTextSize(15);
            feedbackText.setPadding(28, 20, 28, 20);
            android.widget.ScrollView feedbackScroll = new android.widget.ScrollView(this);
            feedbackScroll.addView(feedbackText);
            new android.app.AlertDialog.Builder(this)
                .setTitle("ЗБЕРЕЖЕНІ ВІДГУКИ (" + count + ")")
                .setView(feedbackScroll)
                .setPositiveButton("ЗАКРИТИ", null)
                .show();
        });
        demoFeedbackPanel.addView(viewDemoFeedback);
        TextView clearDemoFeedback = makeButton("ОЧИСТИТИ ВСІ ВІДГУКИ");
        clearDemoFeedback.setOnClickListener(v -> {
            int count = gamePrefs.getInt("demo_feedback_count", 0);
            if (count == 0) {
                Toast.makeText(this, "Немає відгуків для очищення.", Toast.LENGTH_SHORT).show();
                return;
            }
            new android.app.AlertDialog.Builder(this)
                .setTitle("Очистити відгуки?")
                .setMessage("Буде видалено всі " + count + " збережених відгуків із цього пристрою. Дію не можна скасувати.")
                .setNegativeButton("СКАСУВАТИ", null)
                .setPositiveButton("ВИДАЛИТИ", (dialog, which) -> {
                    SharedPreferences.Editor editor = gamePrefs.edit().remove("demo_feedback_count");
                    for (int index = 1; index <= count; index++) {
                        editor.remove("demo_feedback_" + index);
                    }
                    editor.apply();
                    demoFeedbackStatus.setText("Збережено відгуків на пристрої: 0");
                    Toast.makeText(this, "Усі відгуки очищено.", Toast.LENGTH_SHORT).show();
                })
                .show();
        });
        demoFeedbackPanel.addView(clearDemoFeedback);
        TextView closeDemoFeedback = makeButton("ЗАКРИТИ");
        closeDemoFeedback.setOnClickListener(v -> demoFeedbackPanel.setVisibility(View.GONE));
        demoFeedbackPanel.addView(closeDemoFeedback);
        demoFeedbackPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams demoFeedbackParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        demoFeedbackParams.setMargins(24, 24, 24, 24);
        root.addView(demoFeedbackPanel, demoFeedbackParams);

        trainingPanel = new LinearLayout(this);
        trainingPanel.setOrientation(LinearLayout.VERTICAL);
        trainingPanel.setPadding(22, 18, 22, 18);
        trainingPanel.setBackgroundColor(0xF01B2923);
        TextView trainingTitle = new TextView(this);
        trainingTitle.setText("НАВЧАЛЬНИЙ ДВІР • НАЛАШТУВАННЯ");
        trainingTitle.setTextColor(0xFFFFD76A);
        trainingTitle.setTextSize(18);
        trainingTitle.setTypeface(Typeface.DEFAULT_BOLD);
        trainingPanel.addView(trainingTitle);
        TextView trainingStart = makeButton("УВІЙТИ / ВИЙТИ З ТРЕНУВАННЯ");
        trainingStart.setOnClickListener(v -> {
            onGameThread(() -> {
                boolean enable = !game.renderer.isTrainingMode();
                game.renderer.setTrainingMode(enable);
                runOnUiThread(() -> Toast.makeText(this, enable ? "Тренувальний двір: мішені активні. Стріляй!" : "Повернення до звичайного режиму.", Toast.LENGTH_SHORT).show());
            });
        });
        trainingPanel.addView(trainingStart);
        TextView aimTitle = new TextView(this);
        aimTitle.setText("ЧУТЛИВІСТЬ ПОВОРОТУ КАМЕРИ");
        aimTitle.setTextColor(Color.WHITE);
        trainingPanel.addView(aimTitle);
        SeekBar sensitivity = new SeekBar(this);
        sensitivity.setMax(100);
        int savedSensitivity = gamePrefs.getInt("aim_sensitivity", 50);
        sensitivity.setProgress(savedSensitivity);
        aimSensitivity = 0.001f + savedSensitivity * 0.0001f;
        sensitivity.setOnSeekBarChangeListener(new SeekBar.OnSeekBarChangeListener() {
            @Override public void onProgressChanged(SeekBar bar, int value, boolean fromUser) {
                aimSensitivity = 0.001f + value * 0.0001f;
                gamePrefs.edit().putInt("aim_sensitivity", value).apply();
            }
            @Override public void onStartTrackingTouch(SeekBar bar) {}
            @Override public void onStopTrackingTouch(SeekBar bar) {}
        });
        trainingPanel.addView(sensitivity);
        TextView crosshairTitle = new TextView(this);
        crosshairTitle.setText("ПРИЦІЛ");
        crosshairTitle.setTextColor(Color.WHITE);
        crosshairTitle.setPadding(0, 10, 0, 4);
        trainingPanel.addView(crosshairTitle);
        Spinner crosshair = new Spinner(this);
        String[] sights = {"Класичний +", "Точка", "Малий хрест"};
        ArrayAdapter<String> sightAdapter = new ArrayAdapter<>(this, android.R.layout.simple_spinner_item, sights);
        sightAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        crosshair.setAdapter(sightAdapter);
        crosshair.setSelection(gamePrefs.getInt("crosshair_style", 0));
        crosshair.setOnItemSelectedListener(new android.widget.AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(android.widget.AdapterView<?> parent, View view, int position, long id) {
                gamePrefs.edit().putInt("crosshair_style", position).apply();
                updateCrosshair();
            }
            @Override public void onNothingSelected(android.widget.AdapterView<?> parent) {}
        });
        trainingPanel.addView(crosshair);
        TextView layoutTitle = new TextView(this);
        layoutTitle.setText("РОЗКЛАДКА КНОПОК");
        layoutTitle.setTextColor(Color.WHITE);
        layoutTitle.setPadding(0, 10, 0, 4);
        trainingPanel.addView(layoutTitle);
        Spinner layoutChoice = new Spinner(this);
        String[] layouts = {"Кнопки праворуч", "Кнопки ліворуч"};
        ArrayAdapter<String> layoutAdapter = new ArrayAdapter<>(this, android.R.layout.simple_spinner_item, layouts);
        layoutAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        layoutChoice.setAdapter(layoutAdapter);
        layoutChoice.setSelection(gamePrefs.getInt("control_layout", 0));
        layoutChoice.setOnItemSelectedListener(new android.widget.AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(android.widget.AdapterView<?> parent, View view, int position, long id) {
                gamePrefs.edit().putInt("control_layout", position).apply();
                FrameLayout.LayoutParams params = (FrameLayout.LayoutParams) controls.getLayoutParams();
                params.gravity = position == 0 ? Gravity.TOP | Gravity.RIGHT : Gravity.TOP | Gravity.LEFT;
                controls.setLayoutParams(params);
            }
            @Override public void onNothingSelected(android.widget.AdapterView<?> parent) {}
        });
        trainingPanel.addView(layoutChoice);

        TextView sizeTitle = new TextView(this);
        sizeTitle.setText("РОЗМІР КНОПОК КЕРУВАННЯ");
        sizeTitle.setTextColor(Color.WHITE);
        sizeTitle.setPadding(0, 10, 0, 4);
        trainingPanel.addView(sizeTitle);
        SeekBar controlSize = new SeekBar(this);
        controlSize.setMax(100);
        int savedControlSize = gamePrefs.getInt("control_size", 50);
        controlSize.setProgress(savedControlSize);
        float initialScale = 0.75f + savedControlSize * 0.005f;
        for (int i = 0; i < controls.getChildCount(); i++) {
            View child = controls.getChildAt(i);
            child.setScaleX(initialScale);
            child.setScaleY(initialScale);
        }
        controlSize.setOnSeekBarChangeListener(new SeekBar.OnSeekBarChangeListener() {
            @Override public void onProgressChanged(SeekBar bar, int value, boolean fromUser) {
                float scale = 0.75f + value * 0.005f;
                for (int i = 0; i < controls.getChildCount(); i++) {
                    View child = controls.getChildAt(i);
                    child.setScaleX(scale);
                    child.setScaleY(scale);
                }
                gamePrefs.edit().putInt("control_size", value).apply();
            }
            @Override public void onStartTrackingTouch(SeekBar bar) {}
            @Override public void onStopTrackingTouch(SeekBar bar) {}
        });
        trainingPanel.addView(controlSize);

        TextView opacityTitle = new TextView(this);
        opacityTitle.setText("ПРОЗОРІСТЬ КНОПОК");
        opacityTitle.setTextColor(Color.WHITE);
        opacityTitle.setPadding(0, 10, 0, 4);
        trainingPanel.addView(opacityTitle);
        SeekBar controlOpacity = new SeekBar(this);
        controlOpacity.setMax(100);
        int savedOpacity = gamePrefs.getInt("control_opacity", 100);
        controlOpacity.setProgress(savedOpacity);
        float initialAlpha = 0.25f + savedOpacity * 0.0075f;
        for (int i = 0; i < controls.getChildCount(); i++) {
            controls.getChildAt(i).setAlpha(initialAlpha);
        }
        controlOpacity.setOnSeekBarChangeListener(new SeekBar.OnSeekBarChangeListener() {
            @Override public void onProgressChanged(SeekBar bar, int value, boolean fromUser) {
                float alpha = 0.25f + value * 0.0075f;
                for (int i = 0; i < controls.getChildCount(); i++) {
                    controls.getChildAt(i).setAlpha(alpha);
                }
                gamePrefs.edit().putInt("control_opacity", value).apply();
            }
            @Override public void onStartTrackingTouch(SeekBar bar) {}
            @Override public void onStopTrackingTouch(SeekBar bar) {}
        });
        trainingPanel.addView(controlOpacity);

        TextView trainingNote = new TextView(this);
        trainingNote.setText("У тренувальному режимі 8 нерухомих мішеней, вони не стріляють у відповідь. Влучання зменшують їхнє здоров’я. Тут можна підібрати чутливість, приціл і сторону кнопок. Вільне перетягування кнопок та їхній розмір додамо окремо.");
        trainingNote.setTextColor(0xFFD6DED8);
        trainingNote.setTextSize(11);
        trainingNote.setPadding(0, 12, 0, 8);
        trainingPanel.addView(trainingNote);
        TextView trainingClose = makeButton("ЗАКРИТИ");
        trainingClose.setOnClickListener(v -> trainingPanel.setVisibility(View.GONE));
        trainingPanel.addView(trainingClose);
        trainingPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams trainingParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        trainingParams.setMargins(24, 24, 24, 24);
        root.addView(trainingPanel, trainingParams);

        weeklyPanel = new LinearLayout(this);
        weeklyPanel.setOrientation(LinearLayout.VERTICAL);
        weeklyPanel.setPadding(24, 22, 24, 22);
        weeklyPanel.setBackgroundColor(0xF01B2923);
        TextView weeklyTitle = new TextView(this);
        weeklyTitle.setText("ЩОТИЖНЕВА ПОДІЯ • ДУЕЛЬ У БУДИНКУ");
        weeklyTitle.setTextColor(0xFFFFD76A);
        weeklyTitle.setTextSize(19);
        weeklyTitle.setTypeface(Typeface.DEFAULT_BOLD);
        weeklyPanel.addView(weeklyTitle);
        TextView weeklyRules = new TextView(this);
        weeklyRules.setText("Двоє гравців заходять в один будинок на Greystone. Перемагає той, хто першим перестріляє суперника.\n\nЗВИЧАЙНА ЩОТИЖНЕВА ПОДІЯ: переможець отримує 1 РУБІН ♦\n\nНА ВЕЛИКІ СВЯТА: окрема святкова додаткова гра — 3 РУБІНИ ♦ переможцю.\n\nОдна нагорода за відповідну подію на гравця. Повторні перемоги не дають додаткових рубінів.");
        weeklyRules.setTextColor(Color.WHITE);
        weeklyRules.setTextSize(14);
        weeklyRules.setPadding(0, 14, 0, 14);
        weeklyPanel.addView(weeklyRules);
        TextView goldenAward = new TextView(this);
        goldenAward.setText("ЗОЛОТИЙ ПОДАРУНОК • ОСОБЛИВІ ДНІ\n\nНа день народження засновниці (12 липня), день народження ChatGPT та день народження гри ми обираємо одного найактивнішого гравця. Він отримує золотий костюм на власний вибір.\n\nПереможця спільно обирають засновниця та ChatGPT. Один золотий костюм — на кожну з трьох подій.");
        goldenAward.setTextColor(0xFFFFD76A);
        goldenAward.setTextSize(14);
        goldenAward.setTypeface(Typeface.DEFAULT_BOLD);
        goldenAward.setPadding(14, 14, 14, 14);
        goldenAward.setBackgroundColor(0xCC304238);
        weeklyPanel.addView(goldenAward);
        weeklyCountdown = new TextView(this);
        weeklyCountdown.setTextColor(0xFFFFD76A);
        weeklyCountdown.setTextSize(16);
        weeklyCountdown.setTypeface(Typeface.DEFAULT_BOLD);
        weeklyPanel.addView(weeklyCountdown);
        TextView weeklyServerNote = new TextView(this);
        weeklyServerNote.setText("Розклад показує час наступної події. Онлайн-підбір суперника, сам бій і видача рубіна потребують серверу; локально рубіни за цю подію не нараховуються, щоб їх не можна було накрутити.");
        weeklyServerNote.setTextColor(0xFFD6DED8);
        weeklyServerNote.setTextSize(11);
        weeklyServerNote.setPadding(0, 12, 0, 10);
        weeklyPanel.addView(weeklyServerNote);
        TextView weeklyClose = makeButton("ЗАКРИТИ");
        weeklyClose.setOnClickListener(v -> weeklyPanel.setVisibility(View.GONE));
        weeklyPanel.addView(weeklyClose);
        weeklyPanel.setVisibility(View.GONE);
        FrameLayout.LayoutParams weeklyParams = new FrameLayout.LayoutParams(-1, -2, Gravity.CENTER);
        weeklyParams.setMargins(24, 24, 24, 24);
        root.addView(weeklyPanel, weeklyParams);

        root.addView(controls, new FrameLayout.LayoutParams(-2, -2, (gamePrefs.getInt("control_layout", 0) == 0 ? Gravity.TOP | Gravity.RIGHT : Gravity.TOP | Gravity.LEFT)));
        setContentView(root);
        initBilling();
        handler.post(refresh);
    }
    private String getModeDisplayName() {
        String mode = gamePrefs == null ? "solo" : gamePrefs.getString("game_mode", "solo");
        if ("duo".equals(mode)) return "ДУО";
        if ("squad".equals(mode)) return "СКВАД • 5";
        return "СОЛО";
    }
    private void updateCrosshair() {
        if (crosshairOverlay == null) return;
        int style = gamePrefs.getInt("crosshair_style", 0);
        if (style == 1) {
            crosshairOverlay.setText("•");
            crosshairOverlay.setTextSize(22);
        } else if (style == 2) {
            crosshairOverlay.setText("┼");
            crosshairOverlay.setTextSize(19);
        } else {
            crosshairOverlay.setText("+");
            crosshairOverlay.setTextSize(25);
        }
    }
    private String getWeeklyDuelCountdown() {
        java.util.Calendar next = java.util.Calendar.getInstance();
        next.set(java.util.Calendar.DAY_OF_WEEK, java.util.Calendar.SUNDAY);
        next.set(java.util.Calendar.HOUR_OF_DAY, 20);
        next.set(java.util.Calendar.MINUTE, 0);
        next.set(java.util.Calendar.SECOND, 0);
        next.set(java.util.Calendar.MILLISECOND, 0);
        if (next.getTimeInMillis() <= System.currentTimeMillis()) next.add(java.util.Calendar.WEEK_OF_YEAR, 1);
        long left = next.getTimeInMillis() - System.currentTimeMillis();
        long days = left / 86400000L;
        long hours = (left / 3600000L) % 24;
        long minutes = (left / 60000L) % 60;
        return "НАСТУПНА ПОДІЯ: НЕДІЛЯ, 20:00 • ЧЕРЕЗ " + days + " ДН. " + hours + " ГОД. " + minutes + " ХВ.";
    }
    private void submitPlayerReport() {
        String player = reportPlayerInput.getText().toString().trim();
        String details = reportDetailsInput.getText().toString().trim();
        if (player.isEmpty() || details.length() < 10) {
            Toast.makeText(this, "Вкажи нік гравця та детальніше опиши порушення.", Toast.LENGTH_LONG).show();
            return;
        }
        int count = gamePrefs.getInt("local_report_count", 0) + 1;
        String report = "Гравець: " + player + "\\nПричина: " + reportReasonSpinner.getSelectedItem().toString() + "\\nОпис: " + details;
        gamePrefs.edit().putInt("local_report_count", count).putString("local_report_" + count, report).apply();
        reportCountLabel.setText("Збережено скарг на цьому пристрої: " + count + ". Не надіслано модераторам — потрібен сервер.");
        reportPlayerInput.setText("");
        reportDetailsInput.setText("");
        Toast.makeText(this, "Скаргу збережено на пристрої. Онлайн-розгляд ще не підключено.", Toast.LENGTH_LONG).show();
    }
    private void addRubyOffer(LinearLayout panel, String name, String amount, String productId) {
        LinearLayout row = new LinearLayout(this);
        row.setOrientation(LinearLayout.VERTICAL);
        row.setPadding(14, 12, 14, 12);
        row.setBackgroundColor(0xCC304238);
        LinearLayout.LayoutParams rowParams = new LinearLayout.LayoutParams(-1, -2);
        rowParams.bottomMargin = 10;
        row.setLayoutParams(rowParams);
        TextView title = new TextView(this);
        title.setText(name + "  •  " + amount);
        title.setTextColor(Color.WHITE);
        title.setTextSize(16);
        title.setTypeface(Typeface.DEFAULT_BOLD);
        row.addView(title);
        TextView price = new TextView(this);
        price.setText("Завантаження ціни з Google Play…");
        price.setTextColor(0xFFD6DED8);
        price.setTextSize(12);
        row.addView(price);
        rubyPriceViews.put(productId, price);
        TextView buy = makeButton("ОЧІКУЄ НАЛАШТУВАННЯ");
        buy.setEnabled(false);
        buy.setAlpha(0.65f);
        buy.setOnClickListener(v -> Toast.makeText(this, "Продаж ще не відкрито: спочатку потрібно налаштувати товари та серверну перевірку платежів.", Toast.LENGTH_LONG).show());
        row.addView(buy);
        panel.addView(row);
    }
    private void initBilling() {
        billingClient = BillingClient.newBuilder(this)
            .setListener((billingResult, purchases) -> {
                if (billingResult.getResponseCode() == BillingClient.BillingResponseCode.USER_CANCELED) {
                    Toast.makeText(this, "Покупку скасовано.", Toast.LENGTH_SHORT).show();
                } else if (billingResult.getResponseCode() != BillingClient.BillingResponseCode.OK) {
                    Toast.makeText(this, "Google Play: " + billingResult.getDebugMessage(), Toast.LENGTH_LONG).show();
                }
            })
            .enablePendingPurchases(PendingPurchasesParams.newBuilder().enableOneTimeProducts().build())
            .enableAutoServiceReconnection()
            .build();
        billingClient.startConnection(new com.android.billingclient.api.BillingClientStateListener() {
            @Override public void onBillingSetupFinished(BillingResult result) {
                if (result.getResponseCode() == BillingClient.BillingResponseCode.OK) {
                    loadRubyProducts();
                } else {
                    runOnUiThread(() -> setRubyPrices("Google Play недоступний"));
                }
            }
            @Override public void onBillingServiceDisconnected() {
                runOnUiThread(() -> setRubyPrices("Немає з’єднання з Google Play"));
            }
        });
    }
    private void setRubyPrices(String message) {
        for (String id : RUBY_PRODUCT_IDS) {
            TextView price = rubyPriceViews.get(id);
            if (price != null) price.setText(message);
        }
    }
    private void loadRubyProducts() {
        java.util.ArrayList<QueryProductDetailsParams.Product> products = new java.util.ArrayList<>();
        for (String id : RUBY_PRODUCT_IDS) {
            products.add(QueryProductDetailsParams.Product.newBuilder().setProductId(id).setProductType(BillingClient.ProductType.INAPP).build());
        }
        QueryProductDetailsParams params = QueryProductDetailsParams.newBuilder().setProductList(products).build();
        billingClient.queryProductDetailsAsync(params, (result, queryResult) -> runOnUiThread(() -> {
            if (result.getResponseCode() != BillingClient.BillingResponseCode.OK) {
                setRubyPrices("Ціна поки недоступна");
                return;
            }
            for (ProductDetails details : queryResult.getProductDetailsList()) {
                rubyProducts.put(details.getProductId(), details);
                List<ProductDetails.OneTimePurchaseOfferDetails> offers = details.getOneTimePurchaseOfferDetailsList();
                TextView price = rubyPriceViews.get(details.getProductId());
                if (price != null && offers != null && !offers.isEmpty()) price.setText("Ціна: " + offers.get(0).getFormattedPrice());
            }
            for (String id : RUBY_PRODUCT_IDS) {
                if (!rubyProducts.containsKey(id)) {
                    TextView price = rubyPriceViews.get(id);
                    if (price != null) price.setText("Додайте товар " + id + " у Play Console");
                }
            }
        }));
    }
    private void onGameThread(Runnable action) { if (game != null) game.queueEvent(action); }
    private TextView makeButton(String label) {
        TextView t = new TextView(this);
        t.setText(label); t.setTextColor(Color.WHITE); t.setTextSize(11); t.setTypeface(Typeface.DEFAULT_BOLD);
        t.setPadding(14, 11, 14, 11); t.setGravity(Gravity.CENTER);
        GradientDrawable bg = new GradientDrawable(); bg.setColor(0xCC17251F); bg.setCornerRadius(18); bg.setStroke(1, 0xFF9BB59D);
        t.setBackground(bg);
        LinearLayout.LayoutParams lp = new LinearLayout.LayoutParams(-2, -2); lp.bottomMargin = 8; t.setLayoutParams(lp);
        return t;
    }
    private void updateLabels() {
        outfitLabel.setText("ОДЯГ: " + game.renderer.getOutfitName());
        weatherLabel.setText("ПОГОДА: " + game.renderer.getWeatherName());
    }
    @Override protected void onPause() { super.onPause(); if (game != null) game.onPause(); handler.removeCallbacks(refresh); }
    @Override protected void onResume() { super.onResume(); if (game != null) game.onResume(); handler.post(refresh); }
    @Override protected void onDestroy() { if (billingClient != null) billingClient.endConnection(); super.onDestroy(); }

    class GameSurface extends GLSurfaceView {
        final IslandRenderer renderer;
        private float downX, downY;
        private boolean look = false;
        GameSurface() {
            super(MainActivity.this);
            setEGLContextClientVersion(2);
            renderer = new IslandRenderer();
            setRenderer(renderer);
            setRenderMode(GLSurfaceView.RENDERMODE_CONTINUOUSLY);
        }
        @Override public boolean onTouchEvent(MotionEvent e) {
            float x=e.getX(), y=e.getY();
            if (e.getAction()==MotionEvent.ACTION_DOWN) {
                downX=x; downY=y; look=x>getWidth()*0.48f;
                if (!look) renderer.setJoystick(x,y);
                return true;
            }
            if (e.getAction()==MotionEvent.ACTION_MOVE) {
                if (look) renderer.turnCamera((x-downX)*aimSensitivity);
                else renderer.moveJoystick(x,y);
                downX=x; downY=y; return true;
            }
            if (e.getAction()==MotionEvent.ACTION_UP || e.getAction()==MotionEvent.ACTION_CANCEL) {
                renderer.releaseTouch(); return true;
            }
            return true;
        }
    }
}