// Copyright 2017 Google Inc. All rights reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// Modified: skip legacy GoogleVR native context access on Unity 6+.

using System;
using System.Runtime.InteropServices;
using UnityEngine;

#if UNITY_2017_2_OR_NEWER
using UnityEngine.XR;
#else
using XRDevice = UnityEngine.VR.VRDevice;
using XRSettings = UnityEngine.VR.VRSettings;
#endif

#if UNITY_EDITOR
using UnityEditor;
#endif

public static class GvrSettings
{
    public const string VR_SDK_NONE = "None";
    public const string VR_SDK_DAYDREAM = "daydream";
    public const string VR_SDK_CARDBOARD = "cardboard";

    private const string METHOD_GET_WINDOW = "getWindow";
    private const string METHOD_RUN_ON_UI_THREAD = "runOnUiThread";
    private const string METHOD_SET_SUSTAINED_PERFORMANCE_MODE =
        "setSustainedPerformanceMode";

    public enum ViewerPlatformType
    {
        Error = -1,
        Cardboard,
        Daydream
    }

#if UNITY_EDITOR
    private static ViewerPlatformType editorEmulatorOnlyViewerPlatformType =
        ViewerPlatformType.Daydream;

    private const string EMULATOR_HANDEDNESS_PREF_NAME =
        "GoogleVREditorEmulatorHandedness";
#endif

    public static ViewerPlatformType ViewerPlatform
    {
#if UNITY_EDITOR
        get
        {
            return editorEmulatorOnlyViewerPlatformType;
        }
        set
        {
            editorEmulatorOnlyViewerPlatformType = value;
        }
#elif !UNITY_ANDROID
        get
        {
            return ViewerPlatformType.Error;
        }
#else
        get
        {
            IntPtr context = GetValidGvrNativePtrOrLogError();

            if (context == IntPtr.Zero)
            {
                return ViewerPlatformType.Error;
            }

            return (ViewerPlatformType)gvr_get_viewer_type(context);
        }
#endif
    }

    public static bool SustainedPerformanceMode
    {
        set
        {
            SetSustainedPerformanceMode(value);
        }
    }

    public enum UserPrefsHandedness
    {
        Error = -1,
        Right,
        Left
    }

    public static UserPrefsHandedness Handedness
    {
#if UNITY_EDITOR
        get
        {
            return (UserPrefsHandedness)EditorPrefs.GetInt(
                EMULATOR_HANDEDNESS_PREF_NAME,
                (int)UserPrefsHandedness.Right
            );
        }
        set
        {
            EditorPrefs.SetInt(
                EMULATOR_HANDEDNESS_PREF_NAME,
                (int)value
            );
        }
#elif !UNITY_ANDROID
        get
        {
            return UserPrefsHandedness.Error;
        }
#else
        get
        {
            IntPtr context = GetValidGvrNativePtrOrLogError();

            if (context == IntPtr.Zero)
            {
                Debug.LogError(
                    "Unable to determine GVR user prefs' handedness"
                );

                return UserPrefsHandedness.Error;
            }

            IntPtr preferences = gvr_get_user_prefs(context);

            if (preferences == IntPtr.Zero)
            {
                Debug.Log(
                    "Zero GVR user prefs pointer, unable to determine " +
                    "GVR user prefs' handedness"
                );

                return UserPrefsHandedness.Error;
            }

            return (UserPrefsHandedness)
                gvr_user_prefs_get_controller_handedness(preferences);
        }
#endif
    }

    private static void SetSustainedPerformanceMode(bool enabled)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaObject activity;

        try
        {
            activity = GvrActivityHelper.GetActivity();
        }
        catch (AndroidJavaException exception)
        {
            Debug.LogError(
                "Exception while connecting to the Activity: " + exception
            );

            return;
        }

        AndroidJavaObject window =
            activity.Call<AndroidJavaObject>(METHOD_GET_WINDOW);

        if (window == null)
        {
            Debug.LogError("No window found on the current android activity");
            return;
        }

        activity.Call(
            METHOD_RUN_ON_UI_THREAD,
            new AndroidJavaRunnable(() =>
            {
                window.Call(
                    METHOD_SET_SUSTAINED_PERFORMANCE_MODE,
                    enabled
                );

                Debug.Log(
                    "Set sustained performance mode: " +
                    (enabled ? "ON" : "OFF")
                );
            })
        );
#endif
    }

    public static IntPtr GetValidGvrNativePtrOrLogError()
    {
#if UNITY_6000_0_OR_NEWER
        // Unity 6 does not support this legacy GoogleVR native context.
        return IntPtr.Zero;
#else
        if (!XRSettings.enabled)
        {
            Debug.LogError("VR is disabled");
            return IntPtr.Zero;
        }

        if (XRSettings.loadedDeviceName != VR_SDK_DAYDREAM &&
            XRSettings.loadedDeviceName != VR_SDK_CARDBOARD)
        {
            Debug.LogErrorFormat(
                "Loaded VR SDK '{0}' must be '{1}' or '{2}'",
                XRSettings.loadedDeviceName,
                VR_SDK_DAYDREAM,
                VR_SDK_CARDBOARD
            );

            return IntPtr.Zero;
        }

        IntPtr context = XRDevice.GetNativePtr();

        if (context == IntPtr.Zero)
        {
            Debug.LogError("Unexpected zero GVR native context pointer");
        }

        return context;
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    [DllImport(GvrActivityHelper.GVR_DLL_NAME)]
    private static extern IntPtr gvr_get_user_prefs(IntPtr context);

    [DllImport(GvrActivityHelper.GVR_DLL_NAME)]
    private static extern int gvr_get_viewer_type(IntPtr context);

    [DllImport(GvrActivityHelper.GVR_DLL_NAME)]
    private static extern int gvr_user_prefs_get_controller_handedness(
        IntPtr preferences
    );
#endif
}