#include <android_native_app_glue.h>
#include <android/log.h>
#include <EGL/egl.h>
#include <GLES3/gl3.h>
#include <algorithm>
#include <cmath>
#include <cctype>
#include <cstring>
#include <string>

#define LOGI(...) __android_log_print(ANDROID_LOG_INFO, "HALA", __VA_ARGS__)

namespace {
struct R {
 EGLDisplay d=EGL_NO_DISPLAY; EGLSurface s=EGL_NO_SURFACE; EGLContext c=EGL_NO_CONTEXT;
 int w=0,h=0, selected=0, tab=0; bool ready=false;
 bool init(ANativeWindow* win){
  d=eglGetDisplay(EGL_DEFAULT_DISPLAY); if(d==EGL_NO_DISPLAY||!eglInitialize(d,nullptr,nullptr)) return false;
  const EGLint a[]={EGL_RENDERABLE_TYPE,EGL_OPENGL_ES3_BIT,EGL_SURFACE_TYPE,EGL_WINDOW_BIT,EGL_RED_SIZE,8,EGL_GREEN_SIZE,8,EGL_BLUE_SIZE,8,EGL_ALPHA_SIZE,8,EGL_NONE};
  EGLConfig cfg{}; EGLint n=0; if(!eglChooseConfig(d,a,&cfg,1,&n)||!n)return false;
  const EGLint ca[]={EGL_CONTEXT_CLIENT_VERSION,3,EGL_NONE}; c=eglCreateContext(d,cfg,EGL_NO_CONTEXT,ca); s=eglCreateWindowSurface(d,cfg,win,nullptr);
  if(c==EGL_NO_CONTEXT||s==EGL_NO_SURFACE||!eglMakeCurrent(d,s,s,c))return false;
  eglQuerySurface(d,s,EGL_WIDTH,&w); eglQuerySurface(d,s,EGL_HEIGHT,&h); ready=true; return true;
 }
 void rect(float x,float y,float ww,float hh,float r,float g,float b){
  // Coordinates are normalized from top-left, with clipped rectangles.
  x=std::clamp(x,0.f,1.f); y=std::clamp(y,0.f,1.f); ww=std::clamp(ww,0.f,1.f-x); hh=std::clamp(hh,0.f,1.f-y);
  glEnable(GL_SCISSOR_TEST); glScissor((int)(x*w),(int)((1-y-hh)*h),(int)(ww*w),(int)(hh*h)); glClearColor(r,g,b,1); glClear(GL_COLOR_BUFFER_BIT); glDisable(GL_SCISSOR_TEST);
 }
 void glyph(char ch,float x,float y,float scale,float cr,float cg,float cb){
  static const unsigned char font[37][7]={
   {14,17,17,31,17,17,17},{30,17,17,30,17,17,30},{14,17,16,16,16,17,14},{30,17,17,17,17,17,30},{31,16,16,30,16,16,31},{31,16,16,30,16,16,16},{14,17,16,23,17,17,15},{17,17,17,31,17,17,17},{14,4,4,4,4,4,14},{7,2,2,2,18,18,12},{17,18,20,24,20,18,17},{16,16,16,16,16,16,31},{17,27,21,21,17,17,17},{17,25,21,19,17,17,17},{14,17,17,17,17,17,14},{30,17,17,30,16,16,16},{14,17,17,17,21,18,13},{30,17,17,30,20,18,17},{15,16,16,14,1,1,30},{31,4,4,4,4,4,4},{17,17,17,17,17,17,14},{17,17,17,17,17,10,4},{17,17,17,21,21,21,10},{17,17,10,4,10,17,17},{17,17,10,4,4,4,4},{31,1,2,4,8,16,31},
  {14,17,19,21,25,17,14},{4,12,4,4,4,4,14},{14,17,1,2,4,8,31},{30,1,1,14,1,1,30},{2,6,10,18,31,2,2},{31,16,16,30,1,1,30},{14,16,16,30,17,17,14},{31,1,2,4,8,8,8},{14,17,17,14,17,17,14},{14,17,17,15,1,1,14},
   {0,0,0,0,0,0,0}
  };
  ch=(char)toupper((unsigned char)ch); int idx=-1;
  if(ch>='A'&&ch<='Z')idx=ch-'A'; else if(ch>='0'&&ch<='9')idx=26+ch-'0'; else if(ch==' ')return;
  if(idx<0)return;
  for(int row=0;row<7;row++)for(int col=0;col<5;col++)if(font[idx][row]&(1<<(4-col)))rect(x+col*scale,y+row*scale,scale*.78f,scale*.78f,cr,cg,cb);
 }
 void text(const char* t,float x,float y,float z,float r=.91f,float g=.87f,float b=.78f){
  for(;*t;t++){if(*t=='\n'){y+=z*10;x=0;}else{glyph(*t,x,y,z,r,g,b);x+=z*6;}}
 }
 void panel(float x,float y,float ww,float hh,float rr=.10f,float gg=.095f,float bb=.09f){
  rect(x,y,ww,hh,rr,gg,bb); rect(x,y,ww,.002f,.55f,.34f,.15f);
 }
 void draw(){
  if(!ready)return; glViewport(0,0,w,h); rect(0,0,1,1,.025f,.024f,.026f);
  // Header and brand mark
  panel(.045f,.035f,.91f,.105f,.065f,.061f,.057f);
  text("HM",.075f,.061f,.0068f,.91f,.68f,.38f); text("HALA MANOPOLY",.16f,.059f,.0033f);
  text("ASHURIAN STUDIO",.16f,.083f,.00165f,.65f,.59f,.49f);
  panel(.67f,.048f,.13f,.075f,.12f,.105f,.075f); text("GOLD",.69f,.059f,.0021f,.92f,.72f,.4f); text("0",.70f,.083f,.003f);
  panel(.815f,.048f,.13f,.075f,.12f,.105f,.075f); text("DIAMOND",.828f,.059f,.00165f,.92f,.72f,.4f); text("0",.85f,.083f,.003f);
  text(tab==0?"WELCOME BACK":"HALA MANOPOLY",.07f,.17f,.0045f);
  text("CHOOSE YOUR GAME",.07f,.202f,.0023f,.72f,.65f,.55f);
  const char* names[]={"MANOPOLY","DOMINO","CHESS","TABLE"};
  const char* subs[]={"2 OR 4 PLAYERS","2 OR 4 PLAYERS","2 PLAYERS","2 PLAYERS"};
  const float ys[]={.245f,.405f,.565f,.725f};
  for(int i=0;i<4;i++){
   float y=ys[i]; bool active=selected==i;
   panel(.055f,y,.89f,.135f,active?.18f:.085f,active?.105f:.078f,active?.045f:.065f);
   // Icon medallion and board motif
   rect(.078f,y+.027f,.16f,.082f,.13f,.105f,.075f);
   for(int k=0;k<3;k++)for(int q=0;q<3;q++)rect(.095f+k*.043f,y+.041f+q*.021f,.027f,.012f,(i==0?.72f:.52f),(i==0?.48f:.42f),.24f);
   text(names[i],.275f,y+.037f,.0041f,active?.98f:.88f,active?.76f:.69f,active?.46f:.38f);
   text(subs[i],.275f,y+.078f,.0021f,.67f,.61f,.54f);
   text(active?"SELECTED":"TAP TO SELECT",.72f,y+.058f,.00165f,active?.98f:.64f,active?.72f:.58f,.4f);
  }
  panel(.055f,.885f,.89f,.075f,.07f,.065f,.06f);
  const char* nav[]={"GAMES","ROOMS","FRIENDS","EVENTS"}; float nx[]={.10f,.32f,.55f,.79f};
  for(int i=0;i<4;i++)text(nav[i],nx[i],.914f,.0022f,i==tab?.98f:.62f,i==tab?.72f:.59f,i==tab?.4f:.53f);
  eglSwapBuffers(d,s);
 }
 void shutdown(){ready=false;if(d!=EGL_NO_DISPLAY){eglMakeCurrent(d,EGL_NO_SURFACE,EGL_NO_SURFACE,EGL_NO_CONTEXT);if(s!=EGL_NO_SURFACE)eglDestroySurface(d,s);if(c!=EGL_NO_CONTEXT)eglDestroyContext(d,c);eglTerminate(d);}d=EGL_NO_DISPLAY;s=EGL_NO_SURFACE;c=EGL_NO_CONTEXT;}
};
void cmd(android_app* a,int32_t c){auto*r=(R*)a->userData;if(c==APP_CMD_INIT_WINDOW&&a->window&&r)r->init(a->window);else if(c==APP_CMD_TERM_WINDOW&&r)r->shutdown();}
int32_t input(android_app* a,AInputEvent* e){if(AInputEvent_getType(e)!=AINPUT_EVENT_TYPE_MOTION||AMotionEvent_getAction(e)!=AMOTION_EVENT_ACTION_UP)return 0;auto*r=(R*)a->userData;if(!r||!r->ready)return 0;float x=AMotionEvent_getX(e,0)/r->w,y=AMotionEvent_getY(e,0)/r->h;const float ys[]={.245f,.405f,.565f,.725f};for(int i=0;i<4;i++)if(y>=ys[i]&&y<ys[i]+.135f){r->selected=i;return 1;}if(y>.88f){r->tab=std::clamp((int)(x*4),0,3);return 1;}return 1;}
}
void android_main(android_app* app){app_dummy();R r;app->userData=&r;app->onAppCmd=cmd;app->onInputEvent=input;LOGI("HALA MANOPOLY UI started");while(!app->destroyRequested){int events;android_poll_source*src=nullptr;while(ALooper_pollOnce(r.ready?0:-1,nullptr,&events,(void**)&src)>=0){if(src)src->process(app,src);if(app->destroyRequested)break;}r.draw();}r.shutdown();}
