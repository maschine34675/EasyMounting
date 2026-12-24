using System;
using System.Collections;
using BepInEx;
using Il2CppInterop.Runtime.Attributes;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EasyMountingClient
{
    // BepInEx 6 plugins are not MonoBehaviours, so the hotkey needs a component of its own
    public class SupportHotkey : MonoBehaviour
    {
        private Coroutine _captureRoutine;

        public SupportHotkey(IntPtr pointer) : base(pointer)
        {
        }

        private void Update()
        {
            var shortcut = Plugin.GenerateSupportPackage.Value;
            if (shortcut.MainKey == KeyCode.None || !UnityInput.Current.GetKeyDown(shortcut.MainKey))
            {
                return;
            }
            foreach (var modifier in shortcut.Modifiers)
            {
                if (!UnityInput.Current.GetKey(modifier))
                {
                    return;
                }
            }
            if (IsTypingIntoInputField())
            {
                return;
            }

            OnSupportHotkeyPressed();
        }

        [HideFromIl2Cpp]
        private static bool IsTypingIntoInputField()
        {
            var eventSystem = EventSystem.current;
            var selected = eventSystem != null ? eventSystem.currentSelectedGameObject : null;
            if (selected == null)
            {
                return false;
            }
            var tmpField = selected.GetComponentInChildren<TMP_InputField>();
            if (tmpField != null && tmpField.isFocused)
            {
                return true;
            }

            var legacyField = selected.GetComponentInChildren<InputField>();
            return legacyField != null && legacyField.isFocused;
        }

        [HideFromIl2Cpp]
        private void OnSupportHotkeyPressed()
        {
            if (_captureRoutine != null)
            {
                StopCoroutine(_captureRoutine);
                _captureRoutine = null;
                FinishArmedCapture();
                return;
            }

            if (Plugin.DebugMountLogging.Value)
            {
                SupportPackage.Generate();
                return;
            }

            Plugin.DebugMountLogging.Value = true;
            Plugin.Log.LogInfo(
                $"[EasyMounting] Debug logging armed for the support package - try to reproduce the mount issue " +
                $"now. Capturing automatically in {Plugin.CaptureWindowSeconds.Value:F0}s, or press " +
                $"{Plugin.GenerateSupportPackage.Value} again to capture immediately.");
            _captureRoutine = StartCoroutine(CaptureAfterDelay());
        }

        [HideFromIl2Cpp]
        private IEnumerator CaptureAfterDelay()
        {
            yield return new WaitForSeconds(Plugin.CaptureWindowSeconds.Value);
            _captureRoutine = null;
            FinishArmedCapture();
        }

        [HideFromIl2Cpp]
        private static void FinishArmedCapture()
        {
            SupportPackage.Generate();
            Plugin.DebugMountLogging.Value = false;
        }
    }
}
