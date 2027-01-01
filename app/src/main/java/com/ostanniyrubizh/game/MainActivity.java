package com.ostanniyrubizh.game;

import android.app.Activity;
import android.os.Bundle;
import android.view.WindowManager;
import android.view.MotionEvent;
import android.opengl.GLSurfaceView;
import android.widget.FrameLayout;
import android.widget.TextView;
import android.graphics.Color;
import android.view.Gravity;
import android.view.View;
import android.os.Handler;
import android.os.Looper;

public class MainActivity extends Activity {
    private GameSurface game;
    private TextView hud;
    private final Handler handler = new Handler(Looper.getMainLooper());
    private final Runnable refresh = new Runnable() {
        @Override public void run() {
            if (game != null && hud != null) {
                hud.setText("ОСТАННІЙ РУБІЖ   •   GREYSTONE\nДослідження острова  |  Рух — ліворуч  |  Огляд — свайп праворуч");
                handler.postDelayed(this, 500);
            }
        }
    };
    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        getWindow().setFlags(WindowManager.LayoutParams.FLAG_FULLSCREEN, WindowManager.LayoutParams.FLAG_FULLSCREEN);
        getWindow().getDecorView().setSystemUiVisibility(5894 | 1024 | 512);
        FrameLayout root = new FrameLayout(this);
        game = new GameSurface();
        root.addView(game);
        hud = new TextView(this);
        hud.setTextColor(Color.WHITE);
        hud.setTextSize(13);
        hud.setGravity(Gravity.TOP | Gravity.LEFT);
        hud.setPadding(24, 18, 24, 12);
        hud.setShadowLayer(4, 1, 2, Color.BLACK);
        root.addView(hud);
        setContentView(root);
        handler.post(refresh);
    }
    @Override protected void onPause() { super.onPause(); if (game != null) game.onPause(); handler.removeCallbacks(refresh); }
    @Override protected void onResume() { super.onResume(); if (game != null) game.onResume(); handler.post(refresh); }

    class GameSurface extends GLSurfaceView {
        private final IslandRenderer renderer;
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
                downX=x; downY=y;
                return true;
            }
            if (e.getAction()==MotionEvent.ACTION_UP || e.getAction()==MotionEvent.ACTION_CANCEL) {
                renderer.releaseTouch(); return true;
            }
            return true;
        }
    }
}