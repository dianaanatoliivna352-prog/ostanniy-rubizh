package com.ostanniyrubizh.game;

import android.app.Activity;
import android.os.Bundle;
import android.view.View;
import android.view.MotionEvent;
import android.view.WindowManager;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Color;
import android.graphics.Typeface;
import android.graphics.RectF;
import java.util.ArrayList;
import java.util.Random;

public class MainActivity extends Activity {
    @Override public void onCreate(Bundle b) {
        super.onCreate(b);
        getWindow().setFlags(WindowManager.LayoutParams.FLAG_FULLSCREEN, WindowManager.LayoutParams.FLAG_FULLSCREEN);
        setContentView(new GameView());
    }

    static class Actor {
        float x,y,hp=100;
        Actor(float x,float y){this.x=x;this.y=y;}
    }
    static class Shot {
        float x,y,vx,vy;
        Shot(float x,float y,float vx,float vy){this.x=x;this.y=y;this.vx=vx;this.vy=vy;}
    }
    static class Loot {
        float x,y; boolean taken=false;
        Loot(float x,float y){this.x=x;this.y=y;}
    }

    class GameView extends View {
        Paint p=new Paint(3);
        Random random=new Random(7);
        ArrayList<Actor> bots=new ArrayList<>();
        ArrayList<Shot> shots=new ArrayList<>();
        ArrayList<Loot> loot=new ArrayList<>();
        float px,py,joyX,joyY,fireX,fireY,lastFire=0,worldW=1600,worldH=1000;
        float moveX=0,moveY=0,health=100;
        int ammo=60,kills=0;
        long last=0;
        boolean firing=false,over=false;
        float scale=1,offX=0,offY=0;
        GameView(){super(MainActivity.this);setFocusable(true);reset();}
        void reset(){
            px=800;py=500;health=100;ammo=60;kills=0;over=false;
            bots.clear();shots.clear();loot.clear();
            for(int i=0;i<6;i++){double a=i*Math.PI/3;bots.add(new Actor(800+(float)Math.cos(a)*420,500+(float)Math.sin(a)*330));}
            for(int i=0;i<10;i++)loot.add(new Loot(160+random.nextInt(1280),120+random.nextInt(760)));
            last=0;invalidate();
        }
        float clamp(float v,float a,float b){return Math.max(a,Math.min(b,v));}
        void text(Canvas c,String s,float x,float y,float size,int color){
            p.setColor(color);p.setTextSize(size);p.setTypeface(Typeface.create("sans-serif-condensed",Typeface.BOLD));c.drawText(s,x,y,p);
        }
        @Override protected void onDraw(Canvas canvas){
            super.onDraw(canvas);
            int w=getWidth(),h=getHeight();
            scale=Math.min(w/worldW,h/worldH);offX=(w-worldW*scale)/2;offY=(h-worldH*scale)/2;
            canvas.save();canvas.translate(offX,offY);canvas.scale(scale,scale);
            p.setColor(Color.rgb(53,82,53));canvas.drawRect(0,0,worldW,worldH,p);
            p.setColor(Color.rgb(65,94,58));for(int x=40;x<worldW;x+=115)for(int y=40;y<worldH;y+=105)canvas.drawCircle(x+(y%3)*8,y,18,p);
            p.setColor(Color.rgb(105,105,82));p.setStyle(Paint.Style.STROKE);p.setStrokeWidth(5);canvas.drawOval(90,65,1510,935,p);p.setStyle(Paint.Style.FILL);
            p.setColor(Color.rgb(120,112,80));for(int i=0;i<8;i++)canvas.drawCircle(190+i*170,180+(i%3)*240,28,p);
            for(Loot l:loot)if(!l.taken){p.setColor(Color.rgb(255,211,65));canvas.drawRect(l.x-10,l.y-10,l.x+10,l.y+10,p);p.setColor(Color.BLACK);canvas.drawCircle(l.x,l.y,3,p);}
            for(Shot s:shots){p.setColor(Color.YELLOW);canvas.drawCircle(s.x,s.y,6,p);}
            for(Actor b: bots){p.setColor(Color.rgb(175,65,55));canvas.drawCircle(b.x,b.y,19,p);p.setColor(Color.BLACK);canvas.drawRect(b.x-20,b.y-30,b.x+20,b.y-25,p);p.setColor(Color.GREEN);canvas.drawRect(b.x-20,b.y-30,b.x-20+40*b.hp/100f,b.y-25,p);}
            p.setColor(Color.rgb(60,160,240));canvas.drawCircle(px,py,22,p);p.setColor(Color.WHITE);canvas.drawCircle(px+6,py-5,5,p);
            canvas.restore();
            p.setColor(0xCC101820);canvas.drawRoundRect(20,16,330,90,18,18,p);
            text(canvas,"ОСТАННІЙ РУБІЖ",36,46,25,Color.WHITE);
            text(canvas,"❤ "+(int)health+"     ПАТРОНИ "+ammo+"     БОТИ "+bots.size()+"     "+kills+" ВИБУЛО",36,75,18,Color.WHITE);
            p.setColor(0x88505050);canvas.drawCircle(100,h-100,64,p);p.setColor(0xAAFFFFFF);canvas.drawCircle(100+moveX*38,h-100+moveY*38,23,p);
            p.setColor(firing?0xFFFF7A45:0xCCB83D35);canvas.drawCircle(w-105,h-105, sixty(),p);
            text(canvas,"ВОГОНЬ",w-151,h-98,19,Color.WHITE);
            if(over){p.setColor(0xCC000000);canvas.drawRect(0,0,w,h,p);text(canvas,"ГРУ ЗАВЕРШЕНО",w/2f-150,h/2f-10,38,Color.WHITE);text(canvas,"Натисни, щоб почати знову",w/2f-165,h/2f+35,22,Color.WHITE);}
            if(!over && bots.isEmpty()){p.setColor(0xCC000000);canvas.drawRect(0,0,w,h,p);text(canvas,"ПЕРЕМОГА!",w/2f-95,h/2f,42,Color.YELLOW);text(canvas,"Ти залишився останнім!",w/2f-145,h/2f+40,22,Color.WHITE);}
            long now=System.currentTimeMillis();float dt=last==0?0.016f:Math.min(0.04f,(now-last)/1000f);last=now;
            if(!over && !bots.isEmpty())update(dt);
            postInvalidateDelayed(16);
        }
        int sixty(){return 60;}
        void update(float dt){
            px=clamp(px+moveX*230*dt,35,worldW-35);py=clamp(py+moveY*230*dt,35,worldH-35);
            for(Actor b:bots){
                float dx=px-b.x,dy=py-b.y,d=(float)Math.sqrt(dx*dx+dy*dy);
                if(d>1){b.x+=dx/d*72*dt;b.y+=dy/d*72*dt;}
                if(d<34){health-=13*dt;if(health<=0){health=0;over=true;}}
            }
            if(firing && ammo>0 && System.currentTimeMillis()-lastFire>260){
                Actor target=null;float best=Float.MAX_VALUE;
                for(Actor b:bots){float d=(float)Math.hypot(b.x-px,b.y-py);if(d<best){best=d;target=b;}}
                if(target!=null){float dx=target.x-px,dy=target.y-py,d=(float)Math.max(1,Math.hypot(dx,dy));shots.add(new Shot(px,py,dx/d*520,dy/d*520));ammo--;lastFire=System.currentTimeMillis();}
            }
            for(int i=shots.size()-1;i>=0;i--){
                Shot s=shots.get(i);s.x+=s.vx*dt;s.y+=s.vy*dt;boolean hit=false;
                for(int j=bots.size()-1;j>=0;j--){Actor b=bots.get(j);if(Math.hypot(s.x-b.x,s.y-b.y)<24){b.hp-=50;hit=true;if(b.hp<=0){bots.remove(j);kills++;}break;}}
                if(hit||s.x<0||s.y<0||s.x>worldW||s.y>worldH)shots.remove(i);
            }
            for(Loot l:loot)if(!l.taken&&Math.hypot(px-l.x,py-l.y)<38){l.taken=true;ammo+=12;health=Math.min(100,health+15);}
        }
        @Override public boolean onTouchEvent(MotionEvent e){
            float x=(e.getX()-offX)/scale,y=(e.getY()-offY)/scale;
            if(over || bots.isEmpty()){if(e.getAction()==MotionEvent.ACTION_DOWN){reset();return true;}}
            if(e.getAction()==MotionEvent.ACTION_DOWN||e.getAction()==MotionEvent.ACTION_MOVE){
                if(x<worldW*0.48f){float dx=x-100,dy=y-(getHeight()/scale-100);float d=(float)Math.max(1,Math.hypot(dx,dy));moveX=clamp(dx/55,-1,1);moveY=clamp(dy/55,-1,1);}
                firing=x>worldW*0.70f && y>worldH*0.55f;
                return true;
            }
            if(e.getAction()==MotionEvent.ACTION_UP||e.getAction()==MotionEvent.ACTION_CANCEL){moveX=0;moveY=0;firing=false;return true;}
            return true;
        }
    }
}
