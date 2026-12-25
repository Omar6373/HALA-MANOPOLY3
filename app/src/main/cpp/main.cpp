#include <android_native_app_glue.h>
#include <android/log.h>
#include <EGL/egl.h>
#include <GLES3/gl3.h>
#include <algorithm>

#define LOGI(...) __android_log_print(ANDROID_LOG_INFO, "HALA", __VA_ARGS__)

namespace {
struct Renderer {
    EGLDisplay display = EGL_NO_DISPLAY;
    EGLSurface surface = EGL_NO_SURFACE;
    EGLContext context = EGL_NO_CONTEXT;
    int width = 0, height = 0;
    bool init(ANativeWindow* window) {
        display = eglGetDisplay(EGL_DEFAULT_DISPLAY);
        if (display == EGL_NO_DISPLAY || !eglInitialize(display, nullptr, nullptr)) return false;
        const EGLint attrs[] = {EGL_RENDERABLE_TYPE, EGL_OPENGL_ES3_BIT, EGL_SURFACE_TYPE, EGL_WINDOW_BIT,
            EGL_RED_SIZE,8,EGL_GREEN_SIZE,8,EGL_BLUE_SIZE,8,EGL_ALPHA_SIZE,8,EGL_NONE};
        EGLConfig config{}; EGLint count = 0;
        if (!eglChooseConfig(display, attrs, &config, 1, &count) || count == 0) return false;
        const EGLint ctxAttrs[] = {EGL_CONTEXT_CLIENT_VERSION,3,EGL_NONE};
        context = eglCreateContext(display, config, EGL_NO_CONTEXT, ctxAttrs);
        surface = eglCreateWindowSurface(display, config, window, nullptr);
        if (context == EGL_NO_CONTEXT || surface == EGL_NO_SURFACE || !eglMakeCurrent(display,surface,surface,context)) return false;
        eglQuerySurface(display,surface,EGL_WIDTH,&width); eglQuerySurface(display,surface,EGL_HEIGHT,&height);
        glViewport(0,0,width,height); return true;
    }
    void draw() {
        glViewport(0,0,width,height);
        // Brand foundation: deep charcoal canvas with a restrained warm-orange accent.
        glClearColor(0.035f,0.035f,0.04f,1.0f); glClear(GL_COLOR_BUFFER_BIT);
        eglSwapBuffers(display,surface);
    }
    void shutdown() {
        if(display!=EGL_NO_DISPLAY){ eglMakeCurrent(display,EGL_NO_SURFACE,EGL_NO_SURFACE,EGL_NO_CONTEXT);
            if(surface!=EGL_NO_SURFACE) eglDestroySurface(display,surface);
            if(context!=EGL_NO_CONTEXT) eglDestroyContext(display,context);
            eglTerminate(display); }
        display=EGL_NO_DISPLAY; surface=EGL_NO_SURFACE; context=EGL_NO_CONTEXT;
    }
};
void handle_cmd(android_app* app, int32_t cmd) {
    auto* r = static_cast<Renderer*>(app->userData);
    if(cmd==APP_CMD_INIT_WINDOW && app->window && r) r->init(app->window);
    else if(cmd==APP_CMD_TERM_WINDOW && r) r->shutdown();
}
}

void android_main(android_app* app) {
    app_dummy(); Renderer renderer; app->userData=&renderer; app->onAppCmd=handle_cmd;
    LOGI("HALA MANOPOLY native C++ shell started");
    while(!app->destroyRequested) {
        int events=0; android_poll_source* source=nullptr;
        while(ALooper_pollOnce(renderer.display==EGL_NO_DISPLAY ? -1 : 0,nullptr,&events,(void**)&source)>=0) {
            if(source) source->process(app,source);
            if(app->destroyRequested) break;
        }
        if(renderer.display!=EGL_NO_DISPLAY && renderer.surface!=EGL_NO_SURFACE) renderer.draw();
    }
    renderer.shutdown();
}
