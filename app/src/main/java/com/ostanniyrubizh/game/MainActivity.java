package com.ostanniyrubizh.game;

import android.app.Activity;
import android.os.Bundle;
import android.view.WindowManager;
import android.view.MotionEvent;
import android.opengl.GLSurfaceView;
import android.widget.FrameLayout;
import android.widget.TextView;
import android.widget.LinearLayout;
import android.graphics.Color;
import android.graphics.Typeface;
import android.graphics.drawable.GradientDrawable;
import android.view.Gravity;
import android.view.View;
import android.os.Handler;
import android.os.Looper;

public class MainActivity extends Activity {
    private GameSurface game;
    private TextView hud, outfitLabel, weatherLabel, fireLabel, medkitLabel, reloadLabel, lootLabel, inventoryLabel, inventoryPanel, mapLabel, mapPanel, pauseLabel;
    private final Handler handler = new Handler(Looper.getMainLooper());
    private final Runnable refresh = new Runnable() {
        @Override public void run() {
            if (game != null && hud != null) {
                hud.setText("ОСТАННІЙ РУБІЖ  •  GREYSTONE\n" + game.renderer.getHudStats());
                if (inventoryPanel != null && inventoryPanel.getVisibility() == View.VISIBLE) inventoryPanel.setText(game.renderer.getInventoryText());
                if (mapPanel != null && mapPanel.getVisibility() == View.VISIBLE) mapPanel.setText(game.renderer.getMapText());
                if (fireLabel != null) fireLabel.setText("ВОГОНЬ  •  " + game.renderer.getCurrentAmmo() + " / " + game.renderer.getCurrentReserve());
                handler.postDelayed(this, 700);
            }
        }
    };
    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        getWindow().setFlags(WindowManager.LayoutParams.FLAG_FULLSCREEN, WindowManager.LayoutParams.FLAG_FULLSCREEN);
        getWindow().getDecorView().setSystemUiVisibility(5894 | 1024 | 512);
        FrameLayout root = new FrameLayout(this);
        game = new GameSurface();
        root.addView(game, new FrameLayout.LayoutParams(-1, -1));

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
        outfitLabel.setOnClickListener(v -> { game.renderer.nextOutfit(); updateLabels(); });
        weatherLabel.setOnClickListener(v -> { game.renderer.nextWeather(); updateLabels(); });
        controls.addView(outfitLabel);
        controls.addView(weatherLabel);
        pauseLabel = makeButton("ПАУЗА");
        pauseLabel.setOnClickListener(v -> {
            boolean paused = !game.renderer.isPaused();
            game.renderer.setPaused(paused);
            pauseLabel.setText(paused ? "ПРОДОВЖИТИ" : "ПАУЗА");
        });
        controls.addView(pauseLabel);
        TextView weaponLabel = makeButton("ЗМІНИТИ ЗБРОЮ");
        weaponLabel.setOnClickListener(v -> { game.renderer.switchWeapon(); weaponLabel.setText("ЗБРОЯ: " + game.renderer.getWeaponName()); });
        controls.addView(weaponLabel);
        fireLabel = makeButton("ВОГОНЬ  •  12");
        fireLabel.setOnClickListener(v -> game.renderer.fire());
        controls.addView(fireLabel);
        reloadLabel = makeButton("ПЕРЕЗАРЯДКА");
        reloadLabel.setOnClickListener(v -> game.renderer.reload());
        controls.addView(reloadLabel);
        medkitLabel = makeButton("АПТЕЧКА  •  +40");
        medkitLabel.setOnClickListener(v -> { game.renderer.useMedkit(); medkitLabel.setText("АПТЕЧКА  •  " + game.renderer.getMedkits()); });
        controls.addView(medkitLabel);
        lootLabel = makeButton("ОБШУКАТИ ЯЩИК");
        lootLabel.setOnClickListener(v -> { game.renderer.collectSupply(); lootLabel.setText(game.renderer.getLootMessage()); });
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
            game.renderer.restart();
            pauseLabel.setText("ПАУЗА");
            lootLabel.setText("ОБШУКАТИ ЯЩИК");
            medkitLabel.setText("АПТЕЧКА  •  +40");
            inventoryPanel.setVisibility(View.GONE);
            inventoryLabel.setText("ІНВЕНТАР");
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
        root.addView(controls, new FrameLayout.LayoutParams(-2, -2, Gravity.TOP | Gravity.RIGHT));
        setContentView(root);
        handler.post(refresh);
    }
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
                if (look) renderer.turnCamera((x-downX)*0.006f);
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