package io.github.yeahitisrudra.novagpt;

import android.Manifest;
import android.annotation.SuppressLint;
import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.graphics.Color;
import android.net.ConnectivityManager;
import android.net.Network;
import android.net.NetworkCapabilities;
import android.net.NetworkInfo;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Message;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.view.WindowInsets;
import android.webkit.DownloadListener;
import android.webkit.PermissionRequest;
import android.webkit.WebChromeClient;
import android.webkit.WebResourceError;
import android.webkit.WebResourceRequest;
import android.webkit.WebResourceResponse;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.FrameLayout;
import android.widget.TextView;
import android.widget.Toast;

/**
 * NovaGPT Android App v1.1.0
 * Loads the live mobile website (always synced!) with automatic offline fallback
 * to the bundled index.html, smooth native scrolling, keyboard-safe insets, and
 * full support for external / target="_blank" links.
 *
 * Made by Rudra Pratap Singh via vibe coding with Gemini Helium (MIT License)
 */
public class MainActivity extends Activity {
    private static final String LIVE_URL = "https://yeahitisrudra.github.io/novagpt/";
    private static final String OFFLINE_URL = "file:///android_asset/index.html";
    private static final String SITE_PREFIX = "https://yeahitisrudra.github.io/novagpt/";

    private FrameLayout root;
    private WebView webView;
    private TextView offlineBanner;
    private PermissionRequest pendingPermission;
    private boolean usingOfflineFallback = false;

    @SuppressLint("SetJavaScriptEnabled")
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        Window w = getWindow();
        w.setStatusBarColor(Color.parseColor("#080a16"));
        w.setNavigationBarColor(Color.parseColor("#080a16"));

        root = new FrameLayout(this);
        root.setBackgroundColor(Color.parseColor("#080a16"));

        // Respect system bars + IME keyboard cleanly across Android 7–15+ (no double padding)
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
            root.setOnApplyWindowInsetsListener((v, insets) -> {
                android.graphics.Insets sys = insets.getInsets(
                        WindowInsets.Type.systemBars() | WindowInsets.Type.ime() | WindowInsets.Type.displayCutout()
                );
                v.setPadding(sys.left, sys.top, sys.right, sys.bottom);
                return WindowInsets.CONSUMED;
            });
        } else {
            root.setFitsSystemWindows(true);
        }

        webView = new WebView(this);
        webView.setBackgroundColor(Color.parseColor("#080a16"));
        webView.setLayoutParams(new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT,
                ViewGroup.LayoutParams.MATCH_PARENT
        ));
        webView.setVerticalScrollBarEnabled(true);
        webView.setHorizontalScrollBarEnabled(false);
        webView.setScrollbarFadingEnabled(true);
        webView.setOverScrollMode(View.OVER_SCROLL_IF_CONTENT_SCROLLS);
        webView.setFocusable(true);
        webView.setFocusableInTouchMode(true);

        WebSettings s = webView.getSettings();
        s.setJavaScriptEnabled(true);
        s.setDomStorageEnabled(true);
        s.setDatabaseEnabled(true);
        s.setUseWideViewPort(true);
        s.setLoadWithOverviewMode(false);
        s.setSupportZoom(false);
        s.setBuiltInZoomControls(false);
        s.setDisplayZoomControls(false);
        s.setMediaPlaybackRequiresUserGesture(false);
        s.setCacheMode(WebSettings.LOAD_DEFAULT);
        s.setAllowFileAccess(true);
        s.setAllowFileAccessFromFileURLs(true);
        s.setAllowUniversalAccessFromFileURLs(true);
        s.setSupportMultipleWindows(true);
        s.setJavaScriptCanOpenWindowsAutomatically(true);
        s.setTextZoom(100);
        String ua = s.getUserAgentString();
        if (ua != null && !ua.contains("NovaGPT-Android")) {
            s.setUserAgentString(ua + " NovaGPT-Android/1.1");
        }

        webView.setWebViewClient(new WebViewClient() {
            @Override
            public boolean shouldOverrideUrlLoading(WebView view, WebResourceRequest request) {
                return handleUri(request.getUrl());
            }

            @SuppressWarnings("deprecation")
            @Override
            public boolean shouldOverrideUrlLoading(WebView view, String url) {
                return url != null && handleUri(Uri.parse(url));
            }

            @Override
            public void onPageFinished(WebView view, String url) {
                super.onPageFinished(view, url);
                if (url != null && url.startsWith(SITE_PREFIX)) {
                    usingOfflineFallback = false;
                    hideOfflineBanner();
                }
            }

            @Override
            public void onReceivedError(WebView view, WebResourceRequest request, WebResourceError error) {
                super.onReceivedError(view, request, error);
                if (request != null && request.isForMainFrame() && !usingOfflineFallback) {
                    loadOfflineFallback();
                }
            }

            @Override
            public void onReceivedHttpError(WebView view, WebResourceRequest request, WebResourceResponse errorResponse) {
                super.onReceivedHttpError(view, request, errorResponse);
                if (request != null && request.isForMainFrame() && !usingOfflineFallback &&
                        errorResponse != null && errorResponse.getStatusCode() >= 500) {
                    loadOfflineFallback();
                }
            }
        });

        webView.setWebChromeClient(new WebChromeClient() {
            @Override
            public boolean onCreateWindow(WebView view, boolean isDialog, boolean isUserGesture, Message resultMsg) {
                // Route target="_blank" and window.open() links cleanly to external browser
                WebView tempView = new WebView(view.getContext());
                tempView.setWebViewClient(new WebViewClient() {
                    @Override
                    public boolean shouldOverrideUrlLoading(WebView v, WebResourceRequest req) {
                        Uri u = req.getUrl();
                        if (u != null && u.toString().startsWith(SITE_PREFIX)) {
                            webView.loadUrl(u.toString());
                        } else if (u != null) {
                            openExternally(u);
                        }
                        v.destroy();
                        return true;
                    }

                    @SuppressWarnings("deprecation")
                    @Override
                    public boolean shouldOverrideUrlLoading(WebView v, String url) {
                        if (url != null && url.startsWith(SITE_PREFIX)) {
                            webView.loadUrl(url);
                        } else if (url != null) {
                            openExternally(Uri.parse(url));
                        }
                        v.destroy();
                        return true;
                    }
                });
                WebView.WebViewTransport transport = (WebView.WebViewTransport) resultMsg.obj;
                transport.setWebView(tempView);
                resultMsg.sendToTarget();
                return true;
            }

            @Override
            public void onPermissionRequest(final PermissionRequest request) {
                runOnUiThread(() -> {
                    for (String res : request.getResources()) {
                        if (PermissionRequest.RESOURCE_AUDIO_CAPTURE.equals(res)) {
                            if (Build.VERSION.SDK_INT >= 23 &&
                                    checkSelfPermission(Manifest.permission.RECORD_AUDIO) != PackageManager.PERMISSION_GRANTED) {
                                pendingPermission = request;
                                requestPermissions(new String[]{Manifest.permission.RECORD_AUDIO}, 101);
                                return;
                            }
                            request.grant(new String[]{PermissionRequest.RESOURCE_AUDIO_CAPTURE});
                            return;
                        }
                    }
                    request.deny();
                });
            }
        });

        webView.setDownloadListener(new DownloadListener() {
            @Override
            public void onDownloadStart(String url, String userAgent, String contentDisposition, String mimetype, long contentLength) {
                if (url != null && (url.startsWith("http://") || url.startsWith("https://"))) {
                    openExternally(Uri.parse(url));
                } else {
                    Toast.makeText(MainActivity.this, "Open in Chrome to export this file.", Toast.LENGTH_SHORT).show();
                }
            }
        });

        offlineBanner = new TextView(this);
        offlineBanner.setText("Offline mode · Tap to reconnect to live site");
        offlineBanner.setTextColor(Color.parseColor("#08141c"));
        offlineBanner.setBackgroundColor(Color.parseColor("#3fe0cc"));
        offlineBanner.setGravity(Gravity.CENTER);
        offlineBanner.setTextSize(12f);
        offlineBanner.setPadding(24, 14, 24, 14);
        offlineBanner.setVisibility(View.GONE);
        FrameLayout.LayoutParams bp = new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT,
                ViewGroup.LayoutParams.WRAP_CONTENT,
                Gravity.TOP
        );
        offlineBanner.setLayoutParams(bp);
        offlineBanner.setOnClickListener(v -> {
            if (isOnline()) {
                usingOfflineFallback = false;
                hideOfflineBanner();
                webView.loadUrl(LIVE_URL);
            } else {
                Toast.makeText(this, "Still offline — using built-in NovaGPT.", Toast.LENGTH_SHORT).show();
            }
        });

        root.addView(webView);
        root.addView(offlineBanner);
        setContentView(root);
        webView.requestFocus();

        if (savedInstanceState != null) {
            webView.restoreState(savedInstanceState);
        } else if (isOnline()) {
            usingOfflineFallback = false;
            webView.loadUrl(LIVE_URL);
        } else {
            loadOfflineFallback();
        }
    }

    private boolean handleUri(Uri uri) {
        if (uri == null) return false;
        String url = uri.toString();
        String scheme = uri.getScheme();
        if ("file".equalsIgnoreCase(scheme)) return false;
        if (url.startsWith(SITE_PREFIX) && !url.endsWith(".exe") && !url.endsWith(".apk")) {
            return false; // Keep NovaGPT mobile website inside the app!
        }
        if ("http".equalsIgnoreCase(scheme) || "https".equalsIgnoreCase(scheme)) {
            openExternally(uri);
            return true;
        }
        return false;
    }

    private void loadOfflineFallback() {
        usingOfflineFallback = true;
        offlineBanner.setVisibility(View.VISIBLE);
        webView.loadUrl(OFFLINE_URL);
    }

    private void hideOfflineBanner() {
        if (offlineBanner != null) offlineBanner.setVisibility(View.GONE);
    }

    @SuppressWarnings("deprecation")
    private boolean isOnline() {
        try {
            ConnectivityManager cm = (ConnectivityManager) getSystemService(Context.CONNECTIVITY_SERVICE);
            if (cm == null) return false;
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) {
                Network net = cm.getActiveNetwork();
                if (net == null) return false;
                NetworkCapabilities caps = cm.getNetworkCapabilities(net);
                return caps != null && caps.hasCapability(NetworkCapabilities.NET_CAPABILITY_INTERNET);
            } else {
                NetworkInfo ni = cm.getActiveNetworkInfo();
                return ni != null && ni.isConnected();
            }
        } catch (Exception e) {
            return false;
        }
    }

    private void openExternally(Uri uri) {
        try {
            Intent intent = new Intent(Intent.ACTION_VIEW, uri);
            startActivity(intent);
        } catch (Exception e) {
            Toast.makeText(this, "No app available to open link.", Toast.LENGTH_SHORT).show();
        }
    }

    @Override
    public void onRequestPermissionsResult(int requestCode, String[] permissions, int[] grantResults) {
        super.onRequestPermissionsResult(requestCode, permissions, grantResults);
        if (requestCode == 101 && pendingPermission != null) {
            if (grantResults.length > 0 && grantResults[0] == PackageManager.PERMISSION_GRANTED) {
                pendingPermission.grant(new String[]{PermissionRequest.RESOURCE_AUDIO_CAPTURE});
            } else {
                pendingPermission.deny();
            }
            pendingPermission = null;
        }
    }

    @Override
    protected void onSaveInstanceState(Bundle outState) {
        super.onSaveInstanceState(outState);
        webView.saveState(outState);
    }

    @Override
    public void onBackPressed() {
        if (webView != null && webView.canGoBack()) {
            webView.goBack();
        } else {
            super.onBackPressed();
        }
    }
}
