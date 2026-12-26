using System;
using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    /// <summary>
    /// Single source for the native card/toolbar menu objects, templates and
    /// settings-panel reference. The reference owns only demo state.
    /// </summary>
    public static class GPUIPatternTemplateUtility
    {
        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Card", false, 30)]
        public static void AddCardToScene()
        {
            if (!GPUIObjectMenus.TryInstantiateTemplate("Card.prefab"))
                AddToScene(CreateCardObject);
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Toolbar", false, 31)]
        public static void AddToolbarToScene()
        {
            if (!GPUIObjectMenus.TryInstantiateTemplate("Toolbar.prefab"))
                AddToScene(CreateToolbarObject);
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Patterns/Settings Panel Reference", false, 45)]
        public static void AddSettingsPanelToScene()
        {
            try
            {
                GPUIStarterKitAssets kit = GPUIStarterKit.GetOrCreate(GPUIStarterKit.DefaultFolder);
                AddToScene(() => CreateSettingsPanelObject(kit, GPUIStarterKit.DefaultFolder));
            }
            catch (Exception exception)
            {
                EditorUtility.DisplayDialog("GPUI Settings Panel Reference", exception.Message, "OK");
            }
        }

        public static GameObject CreateCardObject() => CreateCardObject(default);

        internal static GameObject CreateCardObject(Scene scene)
        {
            GameObject root = GPUIPrefabTemplateUtility.CreateControlObject(UiStyleAssetType.Panel, scene);
            root.name = "GPUI Card";
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 280f);
            root.GetComponent<UiRectShape>().raycastTarget = false;
            UiAutoLayout layout = AddLayout(root, UiAutoLayoutDirection.Vertical, TextAnchor.UpperLeft);
            layout.padding = new RectOffset(16, 16, 16, 16);
            RectTransform header = CreateRegion(root.transform, "Header", UiAutoLayoutDirection.Vertical, true);
            RectTransform content = CreateRegion(root.transform, "Content", UiAutoLayoutDirection.Vertical, true);
            RectTransform footer = CreateRegion(root.transform, "Footer", UiAutoLayoutDirection.Horizontal, true);

            UiCard card = root.AddComponent<UiCard>();
            if (!card.TrySetRegions(header, content, footer) || !card.SetFooterBottom(true))
                throw new InvalidOperationException("The generated card regions are invalid.");

            // Empty slots are intentional. The Settings Panel reference below
            // demonstrates populated content using the same actual component.
            footer.gameObject.SetActive(false);
            return root;
        }

        public static GameObject CreateToolbarObject() => CreateToolbarObject(default);

        internal static GameObject CreateToolbarObject(Scene scene)
        {
            GameObject root = GPUIPrefabTemplateUtility.CreateRectObject("GPUI Toolbar", scene);
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 48f);
            AddLayout(root, UiAutoLayoutDirection.Horizontal, TextAnchor.MiddleLeft);
            RectTransform leading = CreateRegion(root.transform, "Leading", UiAutoLayoutDirection.Horizontal, false);
            RectTransform spacer = CreateRect(root.transform, "Spacer");
            var sizing = spacer.gameObject.AddComponent<LayoutElement>();
            sizing.minWidth = sizing.preferredWidth = 0f;
            sizing.minHeight = sizing.preferredHeight = 0f;
            sizing.flexibleWidth = 1f;
            RectTransform trailing = CreateRegion(root.transform, "Trailing", UiAutoLayoutDirection.Horizontal, false);
            UiToolbar toolbar = root.AddComponent<UiToolbar>();
            if (!toolbar.TrySetRegions(leading, spacer, trailing))
                throw new InvalidOperationException("The generated toolbar regions are invalid.");

            return root;
        }

        public static GameObject CreateSettingsPanelObject(GPUIStarterKitAssets kit, string kitFolder)
        {
            if (kit == null || kit.Light == null || kit.Dark == null)
                throw new ArgumentException("Create a complete GPUI Starter Kit first.", nameof(kit));

            GameObject root = CreateCardObject();
            try
            {
                root.name = "GPUI Settings Panel Reference";
                root.GetComponent<RectTransform>().sizeDelta = new Vector2(520f, 320f);
                UiCard card = root.GetComponent<UiCard>();
                UiThemeScope scope = root.AddComponent<UiThemeScope>();
                scope.SetTheme(kit.Light);

                PanelUiStyle panelStyle = RequireStyle<PanelUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Panel);
                TextUiStyle textStyle = RequireStyle<TextUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Text);
                AutoLayoutUiStyle layoutStyle = RequireStyle<AutoLayoutUiStyle>(kit.Light, kitFolder, UiStyleAssetType.AutoLayout);
                ButtonUiStyle buttonStyle = RequireStyle<ButtonUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Button);
                SliderUiStyle sliderStyle = RequireStyle<SliderUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Slider);
                ProgressBarUiStyle meterStyle = RequireStyle<ProgressBarUiStyle>(kit.Light, kitFolder, UiStyleAssetType.ProgressBar);

                AssignStyle(root.GetComponent<UiPanel>(), panelStyle);
                AddText(card.Header, "Settings preview", textStyle.Data.color, 24f, FontStyles.Bold, 32f);
                AddText(card.Content, "Preview level", textStyle.Data.color, 16f, FontStyles.Normal, 24f);
                GameObject sliderObject = AddControl(card.Content, UiStyleAssetType.Slider, sliderStyle, 36f);
                UiSlider slider = sliderObject.GetComponent<UiSlider>();
                GameObject meterObject = AddControl(card.Content, UiStyleAssetType.ProgressBar, meterStyle, 28f);
                UiProgressBar meter = meterObject.GetComponent<UiProgressBar>();
                UnityEventTools.AddPersistentListener(slider.onValueChanged, meter.SetValue);
                slider.value = 0.5f;
                meter.SetValue(0.5f);

                card.Footer.gameObject.SetActive(true);
                GameObject toolbarObject = CreateToolbarObject();
                toolbarObject.transform.SetParent(card.Footer, false);
                toolbarObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                UiToolbar toolbar = toolbarObject.GetComponent<UiToolbar>();
                UiButton light = AddButton(toolbar.Leading, "Light", buttonStyle);
                UiButton dark = AddButton(toolbar.Trailing, "Dark", buttonStyle);
                UnityEventTools.AddObjectPersistentListener(light.onClick, scope.SetTheme, kit.Light);
                UnityEventTools.AddObjectPersistentListener(dark.onClick, scope.SetTheme, kit.Dark);

                // The sample wires only the native controls it owns. Host
                // navigation is never assumed and no EventSystem is selected.
                SetVerticalNavigation(light, slider, slider);
                SetVerticalNavigation(dark, slider, slider);
                Navigation sliderNavigation = slider.navigation;
                sliderNavigation.mode = Navigation.Mode.Explicit;
                sliderNavigation.selectOnDown = light;
                sliderNavigation.selectOnUp = light;
                slider.navigation = sliderNavigation;
                if (!toolbar.ConfigureNavigation(new[] { light, dark }))
                    throw new InvalidOperationException("Could not configure sample toolbar navigation.");

                // Theme the spacing using the starter's existing semantic token,
                // while leaving each region's structural direction independent.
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

        internal static void AddToScene(Func<GameObject> create)
        {
            GameObject root = create();
            try
            {
                Transform parent = GPUIObjectMenus.ResolveParent();
                Undo.RegisterCreatedObjectUndo(root, "Create " + root.name);
                GameObjectUtility.SetParentAndAlign(root, parent.gameObject);
                Selection.activeGameObject = root;
                EditorSceneManager.MarkSceneDirty(root.scene);
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(root);
                throw;
            }
        }

        private static RectTransform CreateRect(Transform parent, string name)
        {
            GameObject child = GPUIPrefabTemplateUtility.CreateRectObject(name, parent.gameObject.scene);
            child.transform.SetParent(parent, false);
            return child.GetComponent<RectTransform>();
        }

        internal static RectTransform CreateRegion(Transform parent, string name, UiAutoLayoutDirection direction, bool fillWidth)
        {
            RectTransform region = CreateRect(parent, name);
            AddLayout(region.gameObject, direction, TextAnchor.UpperLeft);
            var sizing = region.gameObject.AddComponent<LayoutElement>();
            sizing.flexibleWidth = fillWidth ? 1f : 0f;
            return region;
        }

        internal static UiAutoLayout AddLayout(GameObject target, UiAutoLayoutDirection direction, TextAnchor alignment)
        {
            UiAutoLayout layout = target.AddComponent<UiAutoLayout>();
            layout.LocalStyle.direction = direction;
            layout.LocalStyle.childAlignment = alignment;
            layout.LocalStyle.gap = UiFloatReference.Literal(8f);
            layout.RefreshStyle();
            return layout;
        }

        internal static UiText AddText(Transform parent, string label, UiColorReference color, float size, FontStyles style, float height)
        {
            GameObject control = GPUIPrefabTemplateUtility.CreateControlObject(UiStyleAssetType.Text, parent.gameObject.scene);
            control.transform.SetParent(parent, false);
            control.name = label;
            UiText text = control.GetComponent<UiText>();
            text.text = label;
            text.raycastTarget = false;
            text.LocalStyle.color = color;
            text.LocalStyle.fontSize = size;
            text.LocalStyle.fontStyle = style;
            text.LocalStyle.alignment = TextAlignmentOptions.MidlineLeft;
            text.RefreshThemeScope();
            text.RefreshStyle();
            var sizing = control.AddComponent<LayoutElement>();
            sizing.minHeight = height;
            sizing.flexibleWidth = 1f;
            return text;
        }

        internal static GameObject AddControl(Transform parent, UiStyleAssetType type, UiBaseStyle style, float height)
        {
            GameObject control = GPUIPrefabTemplateUtility.CreateControlObject(type, parent.gameObject.scene);
            control.transform.SetParent(parent, false);
            var sizing = control.AddComponent<LayoutElement>();
            sizing.minHeight = sizing.preferredHeight = height;
            sizing.flexibleWidth = 1f;
            foreach (MonoBehaviour behaviour in control.GetComponents<MonoBehaviour>())
            {
                if (behaviour is IUiStyledElement)
                {
                    AssignStyle(behaviour, style);
                    break;
                }
            }

            return control;
        }

        internal static UiButton AddButton(Transform parent, string label, ButtonUiStyle style)
        {
            GameObject control = AddControl(parent, UiStyleAssetType.Button, style, 44f);
            control.name = label;
            UiText text = control.GetComponentInChildren<UiText>();
            text.text = label;
            text.raycastTarget = false;
            LayoutElement sizing = control.GetComponent<LayoutElement>();
            sizing.minWidth = sizing.preferredWidth = 100f;
            sizing.flexibleWidth = 0f;
            return control.GetComponent<UiButton>();
        }

        internal static void SetVerticalNavigation(Selectable control, Selectable up, Selectable down)
        {
            Navigation navigation = control.navigation;
            navigation.mode = Navigation.Mode.Explicit;
            navigation.selectOnUp = up;
            navigation.selectOnDown = down;
            control.navigation = navigation;
        }

        internal static T RequireStyle<T>(UiTheme theme, string folder, UiStyleAssetType type) where T : UiBaseStyle
        {
            UiStyleRole role = AssetDatabase.LoadAssetAtPath<UiStyleRole>($"{folder}/Shared/{type} Role.asset");
            if (role == null || !theme.TryGetStyle(role, out T style) || style == null)
                throw new InvalidOperationException($"The Starter Kit is missing its '{type}' style. Restore the authored role and style, or create a different starter kit.");

            return style;
        }

        internal static void AssignStyle(MonoBehaviour component, UiBaseStyle style) =>
            GPUIStarterKit.SetAuthoredStyle(component, style);
    }
}
