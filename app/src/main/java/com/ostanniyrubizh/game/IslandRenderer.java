package com.ostanniyrubizh.game;

import android.opengl.GLES20;
import android.opengl.GLSurfaceView;
import android.opengl.Matrix;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.nio.FloatBuffer;
import javax.microedition.khronos.egl.EGLConfig;
import javax.microedition.khronos.opengles.GL10;

public class IslandRenderer implements GLSurfaceView.Renderer {
    private final float[] projection=new float[16], view=new float[16], model=new float[16], mvp=new float[16];
    private int program, posHandle, colorHandle, mvpHandle;
    private FloatBuffer cube, sphere;
    private int sphereVertexCount;
    private volatile float moveX=0, moveY=0;
    private volatile float joyX, joyY;
    private volatile float playerX=0, playerZ=0, cameraAngle=0;
    private float time=0;
    private static final float[] SOLID_BUILDING_X={-12f,-3f,9f,15f,-15f};
    private static final float[] SOLID_BUILDING_Z={-13f,-15f,-12f,4f,12f};
    private static final float[] SOLID_BUILDING_W={7f,6f,8f,5f,6f};
    private static final float[] SOLID_BUILDING_D={6f,5f,7f,6f,5f};
    private static final float[][] DISTRICT_SITES={{0,-24},{9,-22},{18,-16},{24,-7},{24,5},{20,16},{10,23},{-3,24},{-14,20},{-23,12},{-25,0},{-22,-12},{-15,-20},{-7,-23},{5,13},{-8,7}};
    private static final float[][] BUNKER_SITES={{-24,-23},{23,22},{-24,23}};
    private final float[] enemyX={-8f,12f,18f,-19f,-24f,25f,3f,-5f};
    private final float[] enemyZ={8f,13f,-16f,-8f,-18f,16f,25f,-25f};
    private final boolean[] enemyAlive={true,true,true,true,true,true,true,true};
    private final int[] enemyHealth={100,100,100,100,100,100,100,100};
    private final float[] lootDropX=new float[8], lootDropZ=new float[8];
    private final boolean[] lootDropAvailable=new boolean[8];
    // 0 — боєприпаси гвинтівки, 1 — аптечка, 2 — боєприпаси пістолета
    private final int[] lootDropType=new int[8];
    private final float[] botFireClock=new float[8];
    // 0 — слабкий розвідник з пістолетом, 1 — новачок з дешевим автоматом, 2 — неточний стрілець
    private final int[] botType={0,1,2,1,0,2,1,0};
    private static final int MAX_BULLETS=8;
    private final float[] bulletX=new float[MAX_BULLETS],bulletZ=new float[MAX_BULLETS],bulletLife=new float[MAX_BULLETS],bulletAngle=new float[MAX_BULLETS];
    private final int[] bulletDamage=new int[MAX_BULLETS];
    private int ammo=12,reserveAmmo=60,pistolAmmo=8,pistolReserve=32,kills=0,health=100,armor=50,medkits=2,wave=1;
    private boolean pistolEquipped=false;
    private volatile boolean trainingMode=false;
    private float waveBreak=0;
    private boolean supplyAvailable=true;
    private String lootMessage="ЗНАЙДИ ЯЩИК У GREYSTONE";
    private float damageClock=0;
    private volatile int outfit=0, weather=0;
    private int appliedWeather=-1;
    private static final String[] OUTFITS={"РОЗВІДНИК","ШТУРМОВИК","ПІВНІЧ"};
    private static final String[] WEATHER={"ЯСНО","ТУМАН","ДОЩ"};
    private static final String VERT="attribute vec4 aPosition; uniform mat4 uMVP; void main(){ gl_Position=uMVP*aPosition; }";
    private static final String FRAG="precision mediump float; uniform vec4 uColor; void main(){ gl_FragColor=uColor; }";
    private static final float[] CUBE={
        -0.5f,-0.5f,0.5f, 0.5f,-0.5f,0.5f, 0.5f,0.5f,0.5f, -0.5f,-0.5f,0.5f, 0.5f,0.5f,0.5f, -0.5f,0.5f,0.5f,
        0.5f,-0.5f,-0.5f, -0.5f,-0.5f,-0.5f, -0.5f,0.5f,-0.5f, 0.5f,-0.5f,-0.5f, -0.5f,0.5f,-0.5f, 0.5f,0.5f,-0.5f,
        -0.5f,-0.5f,-0.5f, -0.5f,-0.5f,0.5f, -0.5f,0.5f,0.5f, -0.5f,-0.5f,-0.5f, -0.5f,0.5f,0.5f, -0.5f,0.5f,-0.5f,
        0.5f,-0.5f,0.5f, 0.5f,-0.5f,-0.5f, 0.5f,0.5f,-0.5f, 0.5f,-0.5f,0.5f, 0.5f,0.5f,-0.5f, 0.5f,0.5f,0.5f,
        -0.5f,0.5f,0.5f, 0.5f,0.5f,0.5f, 0.5f,0.5f,-0.5f, -0.5f,0.5f,0.5f, 0.5f,0.5f,-0.5f, -0.5f,0.5f,-0.5f,
        -0.5f,-0.5f,-0.5f, 0.5f,-0.5f,-0.5f, 0.5f,-0.5f,0.5f, -0.5f,-0.5f,-0.5f, 0.5f,-0.5f,0.5f, -0.5f,-0.5f,0.5f
    };
    public IslandRenderer() {
        ByteBuffer bb=ByteBuffer.allocateDirect(CUBE.length*4).order(ByteOrder.nativeOrder());
        cube=bb.asFloatBuffer(); cube.put(CUBE).position(0);
        sphere=buildSphere(14,18);
    }
    private FloatBuffer buildSphere(int rings,int sectors){
        float[] vertices=new float[rings*sectors*6*3]; int p=0;
        for(int r=0;r<rings;r++){
            float v0=(float)(Math.PI*r/rings),v1=(float)(Math.PI*(r+1)/rings);
            for(int c=0;c<sectors;c++){
                float u0=(float)(2*Math.PI*c/sectors),u1=(float)(2*Math.PI*(c+1)/sectors);
                float[] a={ (float)(Math.sin(v0)*Math.cos(u0)),(float)Math.cos(v0),(float)(Math.sin(v0)*Math.sin(u0)) };
                float[] b={ (float)(Math.sin(v1)*Math.cos(u0)),(float)Math.cos(v1),(float)(Math.sin(v1)*Math.sin(u0)) };
                float[] d={ (float)(Math.sin(v0)*Math.cos(u1)),(float)Math.cos(v0),(float)(Math.sin(v0)*Math.sin(u1)) };
                float[] e={ (float)(Math.sin(v1)*Math.cos(u1)),(float)Math.cos(v1),(float)(Math.sin(v1)*Math.sin(u1)) };
                float[][] tri={a,b,d,d,b,e};
                for(float[] q:tri){vertices[p++]=q[0];vertices[p++]=q[1];vertices[p++]=q[2];}
            }
        }
        sphereVertexCount=p/3;
        ByteBuffer data=ByteBuffer.allocateDirect(p*4).order(ByteOrder.nativeOrder());
        FloatBuffer out=data.asFloatBuffer();out.put(vertices).position(0);return out;
    }
    private void ellipsoid(float x,float y,float z,float sx,float sy,float sz,float r,float g,float b){
        Matrix.setIdentityM(model,0);Matrix.translateM(model,0,x,y,z);Matrix.scaleM(model,0,sx,sy,sz);
        Matrix.multiplyMM(mvp,0,view,0,model,0);float[] out=new float[16];Matrix.multiplyMM(out,0,projection,0,mvp,0);
        GLES20.glUniformMatrix4fv(mvpHandle,1,false,out,0);GLES20.glUniform4f(colorHandle,r,g,b,1f);
        sphere.position(0);GLES20.glVertexAttribPointer(posHandle,3,GLES20.GL_FLOAT,false,0,sphere);
        GLES20.glDrawArrays(GLES20.GL_TRIANGLES,0,sphereVertexCount);
    }
    private int shader(int type,String src){int s=GLES20.glCreateShader(type);GLES20.glShaderSource(s,src);GLES20.glCompileShader(s);return s;}
    @Override public void onSurfaceCreated(GL10 gl,EGLConfig config){
        program=GLES20.glCreateProgram();GLES20.glAttachShader(program,shader(GLES20.GL_VERTEX_SHADER,VERT));GLES20.glAttachShader(program,shader(GLES20.GL_FRAGMENT_SHADER,FRAG));GLES20.glLinkProgram(program);
        posHandle=GLES20.glGetAttribLocation(program,"aPosition");colorHandle=GLES20.glGetUniformLocation(program,"uColor");mvpHandle=GLES20.glGetUniformLocation(program,"uMVP");
        GLES20.glEnable(GLES20.GL_DEPTH_TEST);setSky();
    }
    private void setSky(){
        appliedWeather=weather;
        if(weather==0)GLES20.glClearColor(0.42f,0.68f,0.83f,1f);
        else if(weather==1)GLES20.glClearColor(0.48f,0.53f,0.53f,1f);
        else GLES20.glClearColor(0.22f,0.31f,0.39f,1f);
    }
    @Override public void onSurfaceChanged(GL10 gl,int w,int h){GLES20.glViewport(0,0,w,h);Matrix.perspectiveM(projection,0,58f,(float)w/Math.max(1,h),0.1f,180f);}
    @Override public void onDrawFrame(GL10 gl){
        if(appliedWeather!=weather)setSky();
        float dt=0.016f;time+=dt;
        if(health>0){
            float stepX=(-moveX*(float)Math.sin(cameraAngle)+moveY*(float)Math.cos(cameraAngle))*3.4f*dt;
            float stepZ=(-moveX*(float)Math.cos(cameraAngle)-moveY*(float)Math.sin(cameraAngle))*3.4f*dt;
            float nextX=Math.max(-29,Math.min(29,playerX+stepX));
            float nextZ=Math.max(-29,Math.min(29,playerZ+stepZ));
            // Solid building walls: allow sliding along a wall instead of walking through it.
            if(!blocked(nextX,playerZ))playerX=nextX;
            if(!blocked(playerX,nextZ))playerZ=nextZ;
        }else{moveX=0;moveY=0;}
        playerX=Math.max(-29,Math.min(29,playerX));playerZ=Math.max(-29,Math.min(29,playerZ));
        int activeEnemies=0;
        for(int i=0;i<enemyX.length;i++){if(enemyAlive[i]){activeEnemies++;int type=botType[i];float dx=playerX-enemyX[i],dz=playerZ-enemyZ[i];float dist=(float)Math.sqrt(dx*dx+dz*dz);float preferred=type==0?4.5f:(type==1?6.5f:8.0f);float speed=trainingMode?0f:(type==0?0.48f:(type==1?0.38f:0.30f));float dir=dist>preferred+1.5f?1f:(dist<preferred-1.5f?-0.45f:0f);if(dist>0.01f){enemyX[i]+=dx/dist*speed*dir*dt;enemyZ[i]+=dz/dist*speed*dir*dt;}float range=type==0?6f:(type==1?8f:10f);if(!trainingMode && dist<range && health>0){botFireClock[i]+=dt;float cooldown=type==0?4.2f:(type==1?3.6f:4.8f);if(botFireClock[i]>=cooldown){float aim=(float)Math.sin(time*1.7f+i*2.31f);if(aim>0.15f){int hit=(type==1?2:1);if(armor>0){int absorbed=Math.min(armor,hit);armor-=absorbed;hit-=absorbed;}health=Math.max(0,health-hit);}botFireClock[i]=0;}}}}
        if(!trainingMode && activeEnemies==0 && health>0){waveBreak+=dt;if(waveBreak>=5f){wave++;waveBreak=0;for(int i=0;i<enemyAlive.length;i++){enemyAlive[i]=true;enemyHealth[i]=100;botFireClock[i]=0;float angle=(float)(i*(Math.PI*2.0/enemyAlive.length)+wave*0.55);float spawnRadius=12+(wave%3)*2;enemyX[i]=Math.max(-27f,Math.min(27f,playerX+(float)Math.cos(angle)*spawnRadius));enemyZ[i]=Math.max(-27f,Math.min(27f,playerZ+(float)Math.sin(angle)*spawnRadius));}}}else waveBreak=0;
        for(int b=0;b<MAX_BULLETS;b++){if(bulletLife[b]>0){bulletX[b]-=(float)Math.sin(bulletAngle[b])*18f*dt;bulletZ[b]-=(float)Math.cos(bulletAngle[b])*18f*dt;bulletLife[b]-=dt;if(bulletX[b]<-34||bulletX[b]>34||bulletZ[b]<-34||bulletZ[b]>34)bulletLife[b]=0;for(int i=0;i<enemyX.length&&bulletLife[b]>0;i++){if(enemyAlive[i]){float dx=bulletX[b]-enemyX[i],dz=bulletZ[b]-enemyZ[i];if(dx*dx+dz*dz<1.8f){enemyHealth[i]=Math.max(0,enemyHealth[i]-bulletDamage[b]);if(enemyHealth[i]==0){enemyAlive[i]=false;kills++;lootDropX[i]=enemyX[i];lootDropZ[i]=enemyZ[i];lootDropType[i]=i%3;lootDropAvailable[i]=true;}bulletLife[b]=0;}}}}}
        float cx=playerX+(float)Math.sin(cameraAngle)*7f, cz=playerZ+(float)Math.cos(cameraAngle)*7f;
        Matrix.setLookAtM(view,0,cx,4.8f,cz,playerX,1.15f,playerZ,0,1,0);
        GLES20.glClear(GLES20.GL_COLOR_BUFFER_BIT|GLES20.GL_DEPTH_BUFFER_BIT);GLES20.glUseProgram(program);
        cube.position(0);GLES20.glVertexAttribPointer(posHandle,3,GLES20.GL_FLOAT,false,0,cube);GLES20.glEnableVertexAttribArray(posHandle);
        // island, shore and central grassland
        box(0,-1.0f,0,76,1.2f,76,0.20f,0.34f,0.36f);
        box(0,-0.25f,0,65,0.45f,65,0.29f,0.48f,0.25f);
        box(0,0.0f,0,59,0.12f,59,0.36f,0.55f,0.28f);
        // Greystone central settlement
        building(-12,0,-13,7,5,6,0.48f,0.48f,0.45f);
        building(-3,0,-15,6,4,5,0.66f,0.55f,0.39f);
        building(9,0,-12,8,6,7,0.38f,0.42f,0.46f);
        building(15,0,4,5,3,6,0.55f,0.40f,0.30f);
        building(-15,0,12,6,4,5,0.43f,0.48f,0.40f);
        // Sixteen districts around the island ring, each with a distinct landmark silhouette
        float[][] sites={{0,-24},{9,-22},{18,-16},{24,-7},{24,5},{20,16},{10,23},{-3,24},{-14,20},{-23,12},{-25,0},{-22,-12},{-15,-20},{-7,-23},{5,13},{-8,7}};
        for(int i=0;i<sites.length;i++){
            float x=sites[i][0],z=sites[i][1];
            float w=2.8f+(i%3)*0.8f,h=2.2f+(i%4)*0.75f,d=2.8f+(i%2)*1.0f;
            float shade=0.34f+(i%4)*0.07f;
            building(x,0,z,w,h,d,shade,0.39f+(i%3)*0.06f,0.30f+(i%2)*0.08f);
            if(i%4==0)box(x, h+0.35f,z,1.0f,0.7f,1.0f,0.20f,0.23f,0.24f);
        }
        // three hidden underground bunker entrances
        secret(-24,-23); secret(23,22); secret(-24,23);
        // roads and observation tower
        box(0,0.08f,-4,2.3f,0.08f,34,0.35f,0.34f,0.29f);
        box(-1,0.08f,5,30,0.08f,2.1f,0.35f,0.34f,0.29f);
        box(21,1.7f,-19,1.1f,3.4f,1.1f,0.42f,0.39f,0.32f);
        box(21,3.6f,-19,3.0f,0.35f,3.0f,0.25f,0.28f,0.29f);
        // forest and rocks
        for(int i=0;i<28;i++){float a=i*2.399f;float r=12+(i%5)*4;float x=(float)Math.cos(a)*r,z=(float)Math.sin(a)*r;if(Math.abs(x-playerX)>2||Math.abs(z-playerZ)>2)tree(x,z,0.8f+(i%3)*0.18f);}
        for(int i=0;i<10;i++){float x=-25+(i*11%49),z=18-(i*13%42);box(x,0.42f,z,1.3f,0.8f,1.1f,0.42f,0.43f,0.39f);}
        human(playerX,playerZ,(float)Math.sin(time*7)*0.035f);
        for(int i=0;i<enemyX.length;i++){if(enemyAlive[i]){enemy(enemyX[i],enemyZ[i],botType[i]);box(enemyX[i],2.58f,enemyZ[i],0.82f,0.09f,0.10f,0.18f,0.08f,0.07f);box(enemyX[i]-0.41f+(0.82f*enemyHealth[i]/100f)/2f,2.59f,enemyZ[i]-0.01f,0.82f*enemyHealth[i]/100f,0.07f,0.11f,0.24f,0.66f,0.28f);}if(lootDropAvailable[i]){float lr=lootDropType[i]==0?0.18f:(lootDropType[i]==1?0.62f:0.18f);float lg=lootDropType[i]==0?0.42f:(lootDropType[i]==1?0.18f:0.28f);float lb=lootDropType[i]==0?0.22f:(lootDropType[i]==1?0.16f:0.62f);box(lootDropX[i],0.35f,lootDropZ[i],0.65f,0.48f,0.65f,lr,lg,lb);box(lootDropX[i],0.61f,lootDropZ[i],0.42f,0.08f,0.42f,0.68f,0.72f,0.48f);}}
        for(int b=0;b<MAX_BULLETS;b++)if(bulletLife[b]>0)box(bulletX[b],1.35f,bulletZ[b],0.16f,0.16f,0.55f,1f,0.75f,0.18f);
        // visible supply crate with medical marking
        if(supplyAvailable){
            box(6,0.45f,8,1.3f,0.9f,1.3f,0.62f,0.34f,0.16f);
            box(6,0.94f,8,1.35f,0.12f,1.35f,0.82f,0.67f,0.28f);
            box(6,1.02f,7.31f,0.18f,0.04f,0.04f,0.80f,0.12f,0.10f);
            box(6,1.02f,7.31f,0.04f,0.04f,0.28f,0.80f,0.12f,0.10f);
        }
    }
    private boolean blocked(float x,float z){
        final float radius=0.58f;
        for(int i=0;i<SOLID_BUILDING_X.length;i++){
            if(Math.abs(x-SOLID_BUILDING_X[i])<SOLID_BUILDING_W[i]*0.5f+radius
                    && Math.abs(z-SOLID_BUILDING_Z[i])<SOLID_BUILDING_D[i]*0.5f+radius)return true;
        }
        for(int i=0;i<DISTRICT_SITES.length;i++){
            float w=2.8f+(i%3)*0.8f;
            float d=2.8f+(i%2)*1.0f;
            if(Math.abs(x-DISTRICT_SITES[i][0])<w*0.5f+radius
                    && Math.abs(z-DISTRICT_SITES[i][1])<d*0.5f+radius)return true;
        }
        for(float[] p:BUNKER_SITES){
            if(Math.abs(x-p[0])<2.15f+radius && Math.abs(z-p[1])<2.15f+radius)return true;
        }
        return false;
    }
    private void secret(float x,float z){
        box(x,0.45f,z,3.4f,0.9f,3.4f,0.18f,0.20f,0.19f);
        box(x,0.96f,z,2.2f,0.12f,2.2f,0.08f,0.10f,0.10f);
        box(x,1.2f,z+1.15f,1.2f,0.35f,0.18f,0.42f,0.35f,0.18f);
    }
    private void enemy(float x,float z,int type){
        float r=type==0?0.18f:(type==1?0.39f:0.22f),g=type==0?0.40f:(type==1?0.19f:0.28f),b=type==2?0.43f:0.19f;
        float bob=(float)Math.sin(time*5f+x)*0.025f;
        // Rounded low-poly human silhouette, tactical clothing and visible face.
        ellipsoid(x,1.23f+bob,z,0.36f,0.48f,0.23f,r,g,b);
        ellipsoid(x,1.72f+bob,z,0.25f,0.29f,0.23f,0.67f,0.49f,0.36f);
        ellipsoid(x,1.96f+bob,z,0.29f,0.13f,0.26f,0.12f,0.14f,0.12f);
        ellipsoid(x-0.30f,1.39f+bob,z,0.14f,0.38f,0.15f,r*0.8f,g*0.8f,b*0.8f);
        ellipsoid(x+0.30f,1.39f+bob,z,0.14f,0.38f,0.15f,r*0.8f,g*0.8f,b*0.8f);
        ellipsoid(x-0.33f,1.08f+bob,z-0.03f,0.105f,0.22f,0.11f,0.64f,0.47f,0.34f);
        ellipsoid(x+0.33f,1.08f+bob,z-0.03f,0.105f,0.22f,0.11f,0.64f,0.47f,0.34f);
        ellipsoid(x-0.14f,0.59f+bob,z,0.14f,0.39f,0.15f,0.18f,0.20f,0.18f);
        ellipsoid(x+0.14f,0.59f+bob,z,0.14f,0.39f,0.15f,0.18f,0.20f,0.18f);
        ellipsoid(x-0.14f,0.17f+bob,z-0.07f,0.16f,0.11f,0.24f,0.07f,0.07f,0.07f);
        ellipsoid(x+0.14f,0.17f+bob,z-0.07f,0.16f,0.11f,0.24f,0.07f,0.07f,0.07f);
        ellipsoid(x,1.26f+bob,z-0.205f,0.27f,0.29f,0.045f,0.20f,0.23f,0.20f);
        box(x+0.23f,1.16f+bob,z-0.30f,0.09f,0.08f,0.62f,0.06f,0.07f,0.06f);
        box(x+0.23f,1.16f+bob,z-0.62f,0.05f,0.05f,0.24f,0.04f,0.05f,0.04f);
    }
    private void human(float x,float z,float bob){
        float jr=outfit==0?0.20f:(outfit==1?0.34f:0.20f),jg=outfit==1?0.24f:0.31f,jb=outfit==2?0.40f:0.23f;
        // Player model: rounded anatomical silhouette; clothing layers remain separate for future skins.
        ellipsoid(x,1.27f+bob,z,0.37f,0.49f,0.24f,jr,jg,jb);
        ellipsoid(x,1.38f+bob,z-0.205f,0.30f,0.31f,0.075f,0.19f,0.22f,0.19f);
        ellipsoid(x,1.73f+bob,z,0.25f,0.29f,0.23f,0.68f,0.50f,0.37f);
        ellipsoid(x,1.98f+bob,z,0.30f,0.14f,0.27f,0.13f,0.17f,0.13f);
        ellipsoid(x-0.31f,1.40f+bob,z,0.15f,0.39f,0.16f,jr*0.9f,jg*0.9f,jb*0.9f);
        ellipsoid(x+0.31f,1.40f+bob,z,0.15f,0.39f,0.16f,jr*0.9f,jg*0.9f,jb*0.9f);
        ellipsoid(x-0.34f,1.08f+bob,z-0.03f,0.11f,0.23f,0.12f,0.09f,0.10f,0.09f);
        ellipsoid(x+0.34f,1.08f+bob,z-0.03f,0.11f,0.23f,0.12f,0.09f,0.10f,0.09f);
        ellipsoid(x-0.15f,0.61f+bob,z,0.15f,0.40f,0.16f,outfit==2?0.30f:0.20f,0.23f,0.20f);
        ellipsoid(x+0.15f,0.61f+bob,z,0.15f,0.40f,0.16f,outfit==2?0.30f:0.20f,0.23f,0.20f);
        ellipsoid(x-0.15f,0.17f+bob,z-0.07f,0.17f,0.12f,0.25f,0.07f,0.08f,0.08f);
        ellipsoid(x+0.15f,0.17f+bob,z-0.07f,0.17f,0.12f,0.25f,0.07f,0.08f,0.08f);
        ellipsoid(x,1.38f+bob,z+0.22f,0.25f,0.34f,0.14f,0.12f,0.15f,0.12f);
        ellipsoid(x,1.34f+bob,z-0.245f,0.30f,0.29f,0.055f,0.25f,0.28f,0.24f);
        box(x-0.20f,1.33f+bob,z-0.30f,0.10f,0.24f,0.05f,0.36f,0.34f,0.24f);
        box(x+0.20f,1.33f+bob,z-0.30f,0.10f,0.24f,0.05f,0.36f,0.34f,0.24f);
        if(pistolEquipped){
            box(x+0.23f,1.17f+bob,z-0.34f,0.10f,0.10f,0.28f,0.08f,0.09f,0.08f);
            box(x+0.23f,1.08f+bob,z-0.30f,0.09f,0.18f,0.10f,0.25f,0.23f,0.18f);
        }else{
            box(x+0.23f,1.18f+bob,z-0.38f,0.10f,0.10f,0.68f,0.07f,0.08f,0.07f);
            box(x+0.23f,1.18f+bob,z-0.75f,0.055f,0.055f,0.30f,0.04f,0.05f,0.04f);
        }
    }
    private void tree(float x,float z,float s){
        box(x,0.75f*s,z,0.28f*s,1.5f*s,0.28f*s,0.30f,0.21f,0.12f);
        box(x,1.75f*s,z,1.35f*s,1.5f*s,1.35f*s,0.10f,0.29f,0.15f);
        box(x,2.55f*s,z,0.95f*s,1.15f*s,0.95f*s,0.12f,0.36f,0.17f);
    }
    private void building(float x,float y,float z,float w,float h,float d,float r,float g,float b){
        box(x,y+h/2,z,w,h,d,r,g,b);
        box(x,y+h+0.28f,z,w+0.5f,0.55f,d+0.5f,0.22f,0.20f,0.19f);
        box(x,y+1.25f,z+d/2+0.03f,0.9f,1.7f,0.08f,0.18f,0.22f,0.25f);
    }
    private void box(float x,float y,float z,float sx,float sy,float sz,float r,float g,float b){
        cube.position(0);GLES20.glVertexAttribPointer(posHandle,3,GLES20.GL_FLOAT,false,0,cube);
        Matrix.setIdentityM(model,0);Matrix.translateM(model,0,x,y,z);Matrix.scaleM(model,0,sx,sy,sz);
        Matrix.multiplyMM(mvp,0,view,0,model,0);float[] out=new float[16];Matrix.multiplyMM(out,0,projection,0,mvp,0);
        GLES20.glUniformMatrix4fv(mvpHandle,1,false,out,0);GLES20.glUniform4f(colorHandle,r,g,b,1f);
        GLES20.glDrawArrays(GLES20.GL_TRIANGLES,0,36);
    }
    public void setTrainingMode(boolean enabled){
        trainingMode=enabled;
        if(enabled){
            playerX=0;playerZ=0;cameraAngle=0;
            float[] tx={-6f,-3f,0f,3f,6f,-4.5f,0f,4.5f};
            float[] tz={-13f,-15f,-17f,-15f,-13f,-23f,-25f,-23f};
            for(int i=0;i<enemyAlive.length;i++){
                enemyX[i]=tx[i];enemyZ[i]=tz[i];enemyAlive[i]=true;enemyHealth[i]=100;botFireClock[i]=0;lootDropAvailable[i]=false;
            }
            health=100;armor=100;medkits=5;waveBreak=0;
            for(int b=0;b<MAX_BULLETS;b++)bulletLife[b]=0;
        }else{
            restart();
        }
    }
    public boolean isTrainingMode(){return trainingMode;}
    public String getTrainingStats(){
        int remaining=0;for(boolean alive:enemyAlive)if(alive)remaining++;
        return "НАВЧАННЯ • МІШЕНЕЙ ЗАЛИШИЛОСЯ: "+remaining+" / 8";
    }
    public void restart(){
        playerX=0;playerZ=0;cameraAngle=0;
        ammo=12;reserveAmmo=60;pistolAmmo=8;pistolReserve=32;pistolEquipped=false;kills=0;health=100;armor=50;medkits=2;wave=1;waveBreak=0;
        enemyX[0]=-8f;enemyX[1]=12f;enemyX[2]=18f;enemyX[3]=-19f;enemyX[4]=-24f;enemyX[5]=25f;enemyX[6]=3f;enemyX[7]=-5f;
        enemyZ[0]=8f;enemyZ[1]=13f;enemyZ[2]=-16f;enemyZ[3]=-8f;enemyZ[4]=-18f;enemyZ[5]=16f;enemyZ[6]=25f;enemyZ[7]=-25f;
        for(int i=0;i<enemyAlive.length;i++){enemyAlive[i]=true;enemyHealth[i]=100;botFireClock[i]=0;lootDropAvailable[i]=false;}
        for(int b=0;b<MAX_BULLETS;b++){bulletLife[b]=0;bulletDamage[b]=0;bulletAngle[b]=0;}damageClock=0;
        supplyAvailable=true;lootMessage="ЗНАЙДИ ЯЩИК У GREYSTONE";
        moveX=0;moveY=0;
    }
    public void fire(){if(health<=0)return;int slot=-1;for(int b=0;b<MAX_BULLETS;b++){if(bulletLife[b]<=0){slot=b;break;}}if(slot<0)return;int damage;if(pistolEquipped){if(pistolAmmo<=0)return;pistolAmmo--;damage=22;}else{if(ammo<=0)return;ammo--;damage=34;}bulletAngle[slot]=cameraAngle;bulletX[slot]=playerX-(float)Math.sin(cameraAngle)*0.8f;bulletZ[slot]=playerZ-(float)Math.cos(cameraAngle)*0.8f;bulletLife[slot]=1.2f;bulletDamage[slot]=damage;}
    public void switchWeapon(){pistolEquipped=!pistolEquipped;}
    public String getWeaponName(){return pistolEquipped?"ПІСТОЛЕТ":"ШТУРМОВА ГВИНТІВКА";}
    public int getCurrentAmmo(){return pistolEquipped?pistolAmmo:ammo;}
    public int getCurrentReserve(){return pistolEquipped?pistolReserve:reserveAmmo;}
    public void collectSupply(){
        for(int i=0;i<lootDropAvailable.length;i++){if(lootDropAvailable[i]){float lx=playerX-lootDropX[i],lz=playerZ-lootDropZ[i];if(lx*lx+lz*lz<=9f){if(lootDropType[i]==0){reserveAmmo+=12;armor=Math.min(100,armor+10);lootMessage="ЗДОБИЧ: +12 НАБОЇВ ГВИНТІВКИ, +10 БРОНІ";}else if(lootDropType[i]==1){medkits++;lootMessage="ЗДОБИЧ: +1 АПТЕЧКА";}else{pistolReserve+=8;lootMessage="ЗДОБИЧ: +8 НАБОЇВ ПІСТОЛЕТА";}lootDropAvailable[i]=false;return;}}}
        float dx=playerX-6f,dz=playerZ-8f;
        if(!supplyAvailable){lootMessage="ЯЩИК ВЖЕ ПОРОЖНІЙ";return;}
        if(dx*dx+dz*dz>16f){lootMessage="ПІДІЙДИ БЛИЖЧЕ ДО ЯЩИКА";return;}
        reserveAmmo+=30;pistolReserve+=8;medkits+=1;armor=Math.min(100,armor+25);
        supplyAvailable=false;lootMessage="ЗІБРАНО: +30 НАБОЇВ, +8 ДЛЯ ПІСТОЛЕТА, +1 АПТЕЧКА, +25 БРОНІ";
    }
    public String getInventoryText(){
        return "      РЮКЗАК / СПОРЯДЖЕННЯ\n"
            + "━━━━━━━━━━━━━━━━━━━━\n"
            + "[1] ЗБРОЯ\n"
            + "    Активна: "+getWeaponName()+"\n"
            + "    Гвинтівка: "+ammo+" / 30  |  запас: "+reserveAmmo+"\n"
            + "    Пістолет: "+pistolAmmo+" / 12  |  запас: "+pistolReserve+"\n\n"
            + "[2] МЕДИЦИНА\n"
            + "    Аптечки: "+medkits+"\n"
            + "    Здоров’я: "+health+"%\n\n"
            + "[3] ЗАХИСТ\n"
            + "    Бронежилет: "+armor+"%\n"
            + "    Комплект: "+OUTFITS[outfit]+"\n\n"
            + "[4] РЕСУРСИ\n"
            + "    Ящик Greystone: "+(supplyAvailable?"не обшукано":"порожній")+"\n"
            + "    Трофейні пакети: "+countLootDrops()+"\n"
            + "    Набої пістолета: "+pistolReserve+"\n"
            + "━━━━━━━━━━━━━━━━━━━━";
    }
    public String getMapText(){
        char[][] map=new char[11][21];
        for(int z=0;z<map.length;z++)for(int x=0;x<map[z].length;x++)map[z][x]='·';
        for(int i=0;i<map.length;i++){map[i][0]='#';map[i][20]='#';}
        for(int i=0;i<map[0].length;i++){map[0][i]='#';map[10][i]='#';}
        mapPoint(map,6,8,'C');
        for(int i=0;i<lootDropAvailable.length;i++)if(lootDropAvailable[i])mapWorldPoint(map,lootDropX[i],lootDropZ[i],'L');
        for(int i=0;i<enemyAlive.length;i++)if(enemyAlive[i])mapWorldPoint(map,enemyX[i],enemyZ[i],'E');
        mapWorldPoint(map,playerX,playerZ,'P');
        StringBuilder out=new StringBuilder("       КАРТА GREYSTONE\n");
        out.append("     Пн ↑\n");
        for(int z=0;z<map.length;z++){for(int x=0;x<map[z].length;x++)out.append(map[z][x]).append(' ');out.append('\n');}
        out.append("\nP — ТИ, E — ВОРОГ, C — ЯЩИК, L — ЗДОБИЧ");
        return out.toString();
    }
    private void mapWorldPoint(char[][] map,float x,float z,char marker){
        int col=Math.max(1,Math.min(19,Math.round((x+30f)/60f*18f)+1));
        int row=Math.max(1,Math.min(9,Math.round((z+30f)/60f*8f)+1));
        map[row][col]=marker;
    }
    private void mapPoint(char[][] map,float x,float z,char marker){mapWorldPoint(map,x,z,marker);}
    public String getLootMessage(){return lootMessage;}
    private int countLootDrops(){int count=0;for(boolean available:lootDropAvailable)if(available)count++;return count;}

    public void reload(){if(health<=0)return;if(pistolEquipped){if(pistolAmmo<12 && pistolReserve>0){int needed=12-pistolAmmo;int loaded=Math.min(needed,pistolReserve);pistolAmmo+=loaded;pistolReserve-=loaded;}}else if(ammo<30 && reserveAmmo>0){int needed=30-ammo;int loaded=Math.min(needed,reserveAmmo);ammo+=loaded;reserveAmmo-=loaded;}}
    public int getKills(){return kills;}
    public String getHudStats(){int alive=0;for(boolean a:enemyAlive)if(a)alive++;String state=health==0?"ПОРАЗКА • НАТИСНИ ПОЧАТИ ЗАНОВО":(alive==0?"РАЙОН ЗАЧИЩЕНО • НАСТУПНА ХВИЛЯ ЗА "+Math.max(0,(int)Math.ceil(5f-waveBreak))+" С":"");return "ЗБРОЯ "+getWeaponName()+"  |  ХВИЛЯ "+wave+"  |  ЗДОРОВ’Я "+health+"%  |  БРОНЯ "+armor+"  |  НАБОЇ "+getCurrentAmmo()+"/"+getCurrentReserve()+"  |  АПТЕЧКИ "+medkits+"  |  УСУНЕНО "+kills+"  |  ЦІЛІ "+alive+(state.isEmpty()?"":"  |  "+state);}
    public void useMedkit(){if(medkits>0 && health>0 && health<100){medkits--;health=Math.min(100,health+40);}}
    public int getMedkits(){return medkits;}
    public int getAmmo(){return ammo;}
    public void setJoystick(float x,float y){joyX=x;joyY=y;moveX=0;moveY=0;}
    public void moveJoystick(float x,float y){float dx=x-joyX,dy=y-joyY;float len=(float)Math.sqrt(dx*dx+dy*dy);float max=85f;if(len>max){dx*=max/len;dy*=max/len;}moveX=dx/max;moveY=dy/max;}
    public void turnCamera(float dx){cameraAngle+=dx;}
    public void releaseTouch(){moveX=0;moveY=0;}
    public void nextOutfit(){outfit=(outfit+1)%OUTFITS.length;}
    public void nextWeather(){weather=(weather+1)%WEATHER.length;}
    public String getOutfitName(){return OUTFITS[outfit];}
    public String getWeatherName(){return WEATHER[weather];}
}