using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    /// <summary>
    /// Creates the actual reusable local host and an editable inactive view.
    /// No demo screen, automatic messages or domain-specific actions.
    /// </summary>
    public static class GPUIToastTemplateUtility
    {
        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Toast Host", false, 32)]
        public static void AddToastHostToScene()
        {
            if (!GPUIObjectMenus.TryInstantiateTemplate("Toast Host.prefab"))
                GPUIPatternTemplateUtility.AddToScene(CreateToastHostObject);
        }

        public static GameObject CreateToastHostObject()
        {
            GameObject root = new GameObject("GPUI Toast Host", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                root.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 360f);
                UiAutoLayout hostLayout = root.GetComponent<UiAutoLayout>();
                hostLayout.LocalStyle.direction = UiAutoLayoutDirection.Vertical;
                hostLayout.LocalStyle.childAlignment = TextAnchor.UpperRight;
                hostLayout.LocalStyle.gap = UiFloatReference.Literal(8f);
                hostLayout.RefreshStyle();
                UiToastHost host = root.AddComponent<UiToastHost>();

                // Reuse explicitly named starter roles only when the project
                // already owns that kit. Never create it implicitly or select
                // arbitrary styles from the active theme.
                UiTheme starter = AssetDatabase.LoadAssetAtPath<UiTheme>($"{GPUIStarterKit.DefaultFolder}/Light.asset");
                PanelUiStyle panelStyle = ExistingStarterStyle<PanelUiStyle>(starter, UiStyleAssetType.Panel);
                TextUiStyle textStyle = ExistingStarterStyle<TextUiStyle>(starter, UiStyleAssetType.Text);
                ButtonUiStyle buttonStyle = ExistingStarterStyle<ButtonUiStyle>(starter, UiStyleAssetType.Button);
                AutoLayoutUiStyle gapStyle = ExistingStarterStyle<AutoLayoutUiStyle>(starter, UiStyleAssetType.AutoLayout);

                GameObject templateObject = GPUIPrefabTemplateUtility.CreateControlObject(UiStyleAssetType.Panel);
                templateObject.name = "Toast View Template";
                templateObject.transform.SetParent(root.transform, false);
                templateObject.GetComponent<UiRectShape>().raycastTarget = false;
                UiPanel panel = templateObject.GetComponent<UiPanel>();
                if (panelStyle != null)
                    GPUIPatternTemplateUtility.AssignStyle(panel, panelStyle);
                UiAutoLayout row = GPUIPatternTemplateUtility.AddLayout(templateObject, UiAutoLayoutDirection.Horizontal, TextAnchor.MiddleLeft);
                row.padding = new RectOffset(12, 12, 10, 10);
                templateObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                templateObject.AddComponent<CanvasGroup>();

                GameObject markerObject = new GameObject("Tone Marker", typeof(RectTransform), typeof(UiRectShape), typeof(LayoutElement));
                markerObject.transform.SetParent(templateObject.transform, false);
                UiRectShape marker = markerObject.GetComponent<UiRectShape>();
                marker.raycastTarget = false;
                marker.CornerRadius = Vector4.zero;
                LayoutElement markerSize = markerObject.GetComponent<LayoutElement>();
                markerSize.minWidth = markerSize.preferredWidth = 4f;
                markerSize.minHeight = markerSize.preferredHeight = 32f;
                markerSize.flexibleHeight = 1f;

                RectTransform content = GPUIPatternTemplateUtility.CreateRegion(templateObject.transform, "Content", UiAutoLayoutDirection.Vertical, true);
                UiColorReference textColor = textStyle != null ? textStyle.Data.color : UiColorReference.Literal(Color.white);
                UiText title = GPUIPatternTemplateUtility.AddText(content, "Notification", textColor, 18f, FontStyles.Bold, 24f);
                UiText description = GPUIPatternTemplateUtility.AddText(content, "Optional details", textColor, 16f, FontStyles.Normal, 24f);
                title.textWrappingMode = TextWrappingModes.Normal;
                description.textWrappingMode = TextWrappingModes.Normal;
                title.richText = description.richText = false;

                UiButton dismiss = GPUIPatternTemplateUtility.AddButton(templateObject.transform, "Dismiss", buttonStyle);
                LayoutElement dismissSize = dismiss.GetComponent<LayoutElement>();
                dismissSize.minWidth = dismissSize.preferredWidth = 108f;

                UiToastView view = templateObject.AddComponent<UiToastView>();
                if (!view.TryConfigure(title, description, marker, dismiss))
                    throw new System.InvalidOperationException("The generated toast view references are invalid.");
                if (buttonStyle != null)
                    view.InfoColor = buttonStyle.Data.normal.background.fillColor;

                if (gapStyle != null)
                {
                    foreach (UiAutoLayout layout in root.GetComponentsInChildren<UiAutoLayout>(true))
                    {
                        layout.LocalStyle.gap = gapStyle.Data.gap;
                        layout.RefreshThemeScope();
                        layout.RefreshStyle();
                    }
                }

                templateObject.SetActive(false);
                if (!host.TryConfigure(view, 3, 12, 5f))
                    throw new System.InvalidOperationException("The generated toast host is invalid.");
                return root;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(root);
                throw;
            }
        }

        private static T ExistingStarterStyle<T>(UiTheme theme, UiStyleAssetType kind) where T : UiBaseStyle
        {
            if (theme == null)
                return null;

            UiStyleRole role = AssetDatabase.LoadAssetAtPath<UiStyleRole>($"{GPUIStarterKit.DefaultFolder}/Shared/{kind} Role.asset");
            return role != null && theme.TryGetStyle(role, out T style) ? style : null;
        }
    }
}
