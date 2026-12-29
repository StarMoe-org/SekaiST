package com.resekai.story;

import android.app.Activity;
import android.app.Fragment;
import android.content.ClipData;
import android.content.ContentResolver;
import android.content.ContentUris;
import android.content.ContentValues;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Environment;
import android.provider.MediaStore;
import android.provider.OpenableColumns;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

/**
 * SekaiST files on Android: pick Story Studio scripts (.msk, or bundles .zip) with the system file picker into the
 * app's Studio folder, and put an exported script into the shared Documents folder where other apps see it.
 */
public final class STFiles {
    /** Implemented in C# (AndroidJavaProxy). */
    public interface Callback {
        void done(String result);
    }

    private static final int REQUEST = 4711;
    private static final long MAX_BYTES = 64L << 20;
    private static Callback pending;
    private static String pendingFolder;

    private STFiles() {
    }

    /**
     * Opens the picker; each picked .msk / .zip is copied into folder. The callback gets
     * "copied|skipped" and the names on the following lines, "cancel", or "error:...".
     */
    public static void pick(final Activity activity, final String folder, Callback callback) {
        pending = callback;
        pendingFolder = folder;
        activity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                try {
                    activity.getFragmentManager().beginTransaction().add(new PickFragment(), "st-pick").commitAllowingStateLoss();
                } catch (Exception e) {
                    finish("error:" + e.getMessage());
                }
            }
        });
    }

    static void finish(String result) {
        Callback callback = pending;
        pending = null;
        if (callback != null) callback.done(result);
    }

    /** A view-less fragment: the way to get the picker's answer without changing Unity's activity. */
    public static class PickFragment extends Fragment {
        private boolean asked;

        @Override
        public void onCreate(Bundle saved) {
            super.onCreate(saved);
            if (saved != null) asked = saved.getBoolean("asked");
            if (asked) return;
            asked = true;
            Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT);
            intent.addCategory(Intent.CATEGORY_OPENABLE);
            intent.setType("*/*");
            intent.putExtra(Intent.EXTRA_ALLOW_MULTIPLE, true);
            try {
                startActivityForResult(intent, REQUEST);
            } catch (Exception e) {
                finish("error:" + e.getMessage());
                remove();
            }
        }

        @Override
        public void onSaveInstanceState(Bundle out) {
            super.onSaveInstanceState(out);
            out.putBoolean("asked", asked);
        }

        @Override
        public void onActivityResult(int request, int result, Intent data) {
            if (request != REQUEST) return;
            final List<Uri> uris = new ArrayList<Uri>();
            if (result == Activity.RESULT_OK && data != null) {
                ClipData clip = data.getClipData();
                if (clip != null) {
                    for (int i = 0; i < clip.getItemCount(); i++) uris.add(clip.getItemAt(i).getUri());
                } else if (data.getData() != null) {
                    uris.add(data.getData());
                }
            }
            final ContentResolver resolver = getActivity().getContentResolver();
            final String folder = pendingFolder;
            remove();
            if (uris.isEmpty()) {
                finish("cancel");
                return;
            }
            new Thread(new Runnable() {
                @Override
                public void run() {
                    finish(copyAll(resolver, uris, folder));
                }
            }, "st-import").start();
        }

        private void remove() {
            try {
                getFragmentManager().beginTransaction().remove(this).commitAllowingStateLoss();
            } catch (Exception ignored) {
            }
        }
    }

    static String copyAll(ContentResolver resolver, List<Uri> uris, String folder) {
        new File(folder).mkdirs();
        int copied = 0, skipped = 0;
        StringBuilder names = new StringBuilder();
        for (Uri uri : uris) {
            String name = displayName(resolver, uri).replaceAll("[\\\\/:*?\"<>|]", "_");
            String lower = name.toLowerCase(Locale.ROOT);
            // A browser sometimes saves a script as x.msk.txt.
            if (lower.endsWith(".msk.txt")) name = name.substring(0, name.length() - 4);
            lower = name.toLowerCase(Locale.ROOT);
            if (!lower.endsWith(".msk") && !lower.endsWith(".zip")) {
                skipped++;
                continue;
            }
            File target = new File(folder, name);
            try (InputStream in = resolver.openInputStream(uri); OutputStream out = new FileOutputStream(target)) {
                if (in == null) throw new java.io.IOException("无法打开文件");
                byte[] buffer = new byte[65536];
                long total = 0;
                int n;
                while ((n = in.read(buffer)) > 0) {
                    total += n;
                    if (total > MAX_BYTES) throw new java.io.IOException("文件太大");
                    out.write(buffer, 0, n);
                }
            } catch (Exception e) {
                target.delete();
                return "error:" + name + "：" + e.getMessage();
            }
            copied++;
            names.append('\n').append(name);
        }
        return copied + "|" + skipped + names;
    }

    static String displayName(ContentResolver resolver, Uri uri) {
        try (Cursor c = resolver.query(uri, new String[]{OpenableColumns.DISPLAY_NAME}, null, null, null)) {
            if (c != null && c.moveToFirst() && !c.isNull(0)) return c.getString(0);
        } catch (Exception ignored) {
        }
        String last = uri.getLastPathSegment();
        return last != null ? last.substring(last.lastIndexOf('/') + 1) : "story.msk";
    }

    /**
     * Copies file to Documents/subfolder/ in shared storage (Android 10 and later), overwriting this app's own
     * earlier copy of the same name. Returns the shown path ("Documents/SekaiST/x.msk"), or "" when it cannot.
     */
    public static String publish(Activity activity, String file, String subfolder) {
        if (Build.VERSION.SDK_INT < 29) return "";
        ContentResolver resolver = activity.getContentResolver();
        File source = new File(file);
        String relative = Environment.DIRECTORY_DOCUMENTS + "/" + subfolder + "/";
        Uri collection = MediaStore.Files.getContentUri("external");
        Uri uri = null;
        try (Cursor c = resolver.query(collection, new String[]{MediaStore.MediaColumns._ID},
                MediaStore.MediaColumns.RELATIVE_PATH + "=? AND " + MediaStore.MediaColumns.DISPLAY_NAME + "=?",
                new String[]{relative, source.getName()}, null)) {
            if (c != null && c.moveToFirst()) uri = ContentUris.withAppendedId(collection, c.getLong(0));
        } catch (Exception ignored) {
        }
        try {
            if (uri == null) {
                ContentValues values = new ContentValues();
                values.put(MediaStore.MediaColumns.DISPLAY_NAME, source.getName());
                values.put(MediaStore.MediaColumns.MIME_TYPE, "application/octet-stream");
                values.put(MediaStore.MediaColumns.RELATIVE_PATH, relative);
                uri = resolver.insert(collection, values);
            }
            if (uri == null) return "";
            try (OutputStream out = resolver.openOutputStream(uri, "wt"); InputStream in = new FileInputStream(source)) {
                if (out == null) return "";
                byte[] buffer = new byte[65536];
                int n;
                while ((n = in.read(buffer)) > 0) out.write(buffer, 0, n);
            }
            String shown = displayName(resolver, uri);
            return relative + (shown.isEmpty() ? source.getName() : shown);
        } catch (Exception e) {
            return "";
        }
    }
}
