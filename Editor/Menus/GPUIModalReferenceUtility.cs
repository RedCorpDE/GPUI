using System;
using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    /// <summary>
    /// An editable native modal example; no business or gameplay logic.
    /// </summary>
    public static class GPUIModalReferenceUtility
    {
        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Patterns/Modal Reference", false, 46)]
        public static void AddModalToScene()
        {
            try
            {
                GPUIStarterKitAssets kit = GPUIStarterKit.GetOrCreate(GPUIStarterKit.DefaultFolder);
                GPUIPatternTemplateUtility.AddToScene(() => CreateModalReferenceObject(kit, GPUIStarterKit.DefaultFolder));
            }
            catch (Exception exception)
            {
                EditorUtility.DisplayDialog("GPUI Modal Reference", exception.Message, "OK");
            }
        }

        public static GameObject CreateModalReferenceObject(GPUIStarterKitAssets kit, string kitFolder)
        {
            if (kit == null || kit.Light == null)
                throw new ArgumentException("Create a complete GPUI Starter Kit first.", nameof(kit));

            GameObject root = new GameObject("GPUI Modal Reference", typeof(RectTransform), typeof(UiModal));
            try
            {
                root.GetComponent<RectTransform>().sizeDelta = new Vector2(640f, 420f);
                UiModal modal = root.GetComponent<UiModal>();
                UiThemeScope scope = root.AddComponent<UiThemeScope>();
                scope.SetTheme(kit.Light);
                PanelUiStyle panelStyle = GPUIPatternTemplateUtility.RequireStyle<PanelUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Panel);
                TextUiStyle textStyle = GPUIPatternTemplateUtility.RequireStyle<TextUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Text);
                AutoLayoutUiStyle layoutStyle = GPUIPatternTemplateUtility.RequireStyle<AutoLayoutUiStyle>(kit.Light, kitFolder, UiStyleAssetType.AutoLayout);
                ButtonUiStyle buttonStyle = GPUIPatternTemplateUtility.RequireStyle<ButtonUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Button);

                GameObject backgroundObject = GPUIPatternTemplateUtility.CreateCardObject();
                backgroundObject.name = "Background";
                backgroundObject.transform.SetParent(root.transform, false);
                Stretch(backgroundObject.GetComponent<RectTransform>());
                CanvasGroup background = backgroundObject.AddComponent<CanvasGroup>();
                UiCard backgroundCard = backgroundObject.GetComponent<UiCard>();
                GPUIPatternTemplateUtility.AssignStyle(backgroundObject.GetComponent<UiPanel>(), panelStyle);
                GPUIPatternTemplateUtility.AddText(backgroundCard.Header, "Modal reference", textStyle.Data.color, 24f, FontStyles.Bold, 32f);
                GPUIPatternTemplateUtility.AddText(backgroundCard.Content, "This surface is blocked while the dialog is open.", textStyle.Data.color, 18f, FontStyles.Normal, 30f);
                backgroundCard.Footer.gameObject.SetActive(true);
                UiButton opener = AddSingleAction(backgroundCard.Footer, "Open dialog", buttonStyle);

                GameObject overlayObject = new GameObject("Overlay", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
                overlayObject.transform.SetParent(root.transform, false);
                RectTransform overlay = overlayObject.GetComponent<RectTransform>();
                Stretch(overlay);
                Image backdrop = overlayObject.GetComponent<Image>();
                backdrop.color = new Color(0f, 0f, 0f, 0.6f);
                backdrop.raycastTarget = true;

                GameObject dialogObject = GPUIPatternTemplateUtility.CreateCardObject();
                dialogObject.name = "Dialog";
                dialogObject.transform.SetParent(overlay, false);
                RectTransform dialogRect = dialogObject.GetComponent<RectTransform>();
                dialogRect.anchorMin = dialogRect.anchorMax = new Vector2(0.5f, 0.5f);
                dialogRect.anchoredPosition = Vector2.zero;
                dialogRect.sizeDelta = new Vector2(400f, 240f);
                UiCard dialog = dialogObject.GetComponent<UiCard>();
                GPUIPatternTemplateUtility.AssignStyle(dialogObject.GetComponent<UiPanel>(), panelStyle);
                GPUIPatternTemplateUtility.AddText(dialog.Header, "Dialog", textStyle.Data.color, 24f, FontStyles.Bold, 32f);
                GPUIPatternTemplateUtility.AddText(dialog.Content, "Dismiss with Close or the native cancel action.", textStyle.Data.color, 18f, FontStyles.Normal, 30f);
                dialog.Footer.gameObject.SetActive(true);
                UiButton closer = AddSingleAction(dialog.Footer, "Close", buttonStyle);
                overlayObject.SetActive(false);

                if (!modal.TryConfigure(background, overlay, closer, opener))
                    throw new InvalidOperationException("The generated modal host is invalid.");
                UiModalCancel cancel = closer.gameObject.AddComponent<UiModalCancel>();
                if (!cancel.TryConfigure(modal))
                    throw new InvalidOperationException("Could not configure native cancel forwarding.");
                UnityEventTools.AddPersistentListener(opener.onClick, modal.Open);
                UnityEventTools.AddPersistentListener(closer.onClick, modal.Close);

                foreach (UiAutoLayout layout in root.GetComponentsInChildren<UiAutoLayout>(true))
                {
                    layout.LocalStyle.gap = layoutStyle.Data.gap;
                    layout.RefreshThemeScope();
                    layout.RefreshStyle();
                }

                LayoutRebuilder.ForceRebuildLayoutImmediate(root.GetComponent<RectTransform>());
                return root;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(root);
                throw;
            }
        }

        private static UiButton AddSingleAction(RectTransform footer, string label, ButtonUiStyle style)
        {
            GameObject toolbarObject = GPUIPatternTemplateUtility.CreateToolbarObject();
            toolbarObject.transform.SetParent(footer, false);
            toolbarObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            UiToolbar toolbar = toolbarObject.GetComponent<UiToolbar>();
            UiButton action = GPUIPatternTemplateUtility.AddButton(toolbar.Trailing, label, style);
            if (!toolbar.ConfigureNavigation(new[] { action }))
                throw new InvalidOperationException("Could not configure modal action navigation.");
            return action;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
