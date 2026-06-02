using System.Collections.Generic;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUIThemeStudioWindow : EditorWindow
    {
        public static readonly string[] RequiredSlotNames =
        {
            "theme-studio-root",
            "theme-studio-toolbar",
            "refresh-button",
            "create-theme-button",
            "create-style-button",
            "create-role-button",
            "active-theme-field",
            "style-type-field",
            "style-role-field",
            "theme-list-panel",
            "theme-list",
            "style-list",
            "token-editor-panel",
            "token-edit-row",
            "color-token-field",
            "color-token-value-field",
            "create-color-token-button",
            "add-color-token-button",
            "remove-color-token-button",
            "spacing-token-edit-row",
            "spacing-token-field",
            "spacing-token-value-field",
            "create-spacing-token-button",
            "add-spacing-token-button",
            "remove-spacing-token-button",
            "token-scroll",
            "inspector-panel",
            "inspector-host",
            "preview-panel",
            "preview-state-field",
            "preview-surface",
            "preview-label",
            "validation-panel",
            "validation-scroll"
        };

        private readonly List<UiTheme> themes = new List<UiTheme>();
        private ListView themeList;
        private ListView styleList;
        private ObjectField activeThemeField;
        private ScrollView tokenScroll;
        private ScrollView validationScroll;
        private InspectorElement inspectorHost;
        private Label previewLabel;
        private EnumField styleTypeField;
        private ObjectField styleRoleField;
        private ObjectField colorTokenField;
        private ColorField colorTokenValueField;
        private ObjectField spacingTokenField;
        private FloatField spacingTokenValueField;
        private EnumField previewStateField;
        private UiTheme activeTheme;

        [MenuItem("Window/RedCorp GPUI/Theme Studio")]
        public static void Open()
        {
            GPUIThemeStudioWindow window = GetWindow<GPUIThemeStudioWindow>();
            window.titleContent = new GUIContent("GPUI Theme Studio");
            window.Show();
        }

        public void CreateGUI()
        {
            rootVisualElement.Clear();
            VisualTreeAsset tree = LoadVisualTree();
            if (tree != null)
                tree.CloneTree(rootVisualElement);
            else
                BuildFallbackUi(rootVisualElement);

            StyleSheet styleSheet = LoadStyleSheet();
            if (styleSheet != null)
                rootVisualElement.styleSheets.Add(styleSheet);

            BindSlots();
            RefreshThemes();
        }

        public static VisualTreeAsset LoadVisualTree()
        {
            string[] guids = AssetDatabase.FindAssets("GPUIThemeStudioWindow t:VisualTreeAsset");
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (path.EndsWith("GPUIThemeStudioWindow.uxml"))
                    return AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(path);
            }

            return null;
        }

        private static StyleSheet LoadStyleSheet()
        {
            string[] guids = AssetDatabase.FindAssets("GPUIThemeStudioWindow t:StyleSheet");
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (path.EndsWith("GPUIThemeStudioWindow.uss"))
                    return AssetDatabase.LoadAssetAtPath<StyleSheet>(path);
            }

            return null;
        }

        private void BindSlots()
        {
            themeList = rootVisualElement.Q<ListView>("theme-list");
            styleList = rootVisualElement.Q<ListView>("style-list");
            activeThemeField = rootVisualElement.Q<ObjectField>("active-theme-field");
            tokenScroll = rootVisualElement.Q<ScrollView>("token-scroll");
            validationScroll = rootVisualElement.Q<ScrollView>("validation-scroll");
            inspectorHost = rootVisualElement.Q<InspectorElement>("inspector-host");
            previewLabel = rootVisualElement.Q<Label>("preview-label");
            styleTypeField = rootVisualElement.Q<EnumField>("style-type-field");
            styleRoleField = rootVisualElement.Q<ObjectField>("style-role-field");
            colorTokenField = rootVisualElement.Q<ObjectField>("color-token-field");
            colorTokenValueField = rootVisualElement.Q<ColorField>("color-token-value-field");
            spacingTokenField = rootVisualElement.Q<ObjectField>("spacing-token-field");
            spacingTokenValueField = rootVisualElement.Q<FloatField>("spacing-token-value-field");
            previewStateField = rootVisualElement.Q<EnumField>("preview-state-field");

            Button refresh = rootVisualElement.Q<Button>("refresh-button");
            Button createTheme = rootVisualElement.Q<Button>("create-theme-button");
            Button createStyle = rootVisualElement.Q<Button>("create-style-button");
            Button createRole = rootVisualElement.Q<Button>("create-role-button");
            Button createColorToken = rootVisualElement.Q<Button>("create-color-token-button");
            Button addColorToken = rootVisualElement.Q<Button>("add-color-token-button");
            Button removeColorToken = rootVisualElement.Q<Button>("remove-color-token-button");
            Button createSpacingToken = rootVisualElement.Q<Button>("create-spacing-token-button");
            Button addSpacingToken = rootVisualElement.Q<Button>("add-spacing-token-button");
            Button removeSpacingToken = rootVisualElement.Q<Button>("remove-spacing-token-button");

            if (refresh != null)
                refresh.clicked += RefreshThemes;
            if (createTheme != null)
                createTheme.clicked += CreateThemeAsset;
            if (createStyle != null)
                createStyle.clicked += CreateStyleAsset;
            if (createRole != null)
                createRole.clicked += CreateRoleAsset;
            if (createColorToken != null)
                createColorToken.clicked += CreateColorTokenAsset;
            if (addColorToken != null)
                addColorToken.clicked += SetColorToken;
            if (removeColorToken != null)
                removeColorToken.clicked += RemoveColorToken;
            if (createSpacingToken != null)
                createSpacingToken.clicked += CreateSpacingTokenAsset;
            if (addSpacingToken != null)
                addSpacingToken.clicked += SetSpacingToken;
            if (removeSpacingToken != null)
                removeSpacingToken.clicked += RemoveSpacingToken;

            if (styleTypeField != null)
                styleTypeField.Init(UiStyleAssetType.Panel);
            if (styleRoleField != null)
                styleRoleField.objectType = typeof(UiStyleRole);
            if (colorTokenField != null)
                colorTokenField.objectType = typeof(UiColorToken);
            if (spacingTokenField != null)
                spacingTokenField.objectType = typeof(UiSpacingToken);
            if (previewStateField != null)
            {
                previewStateField.Init(UiPreviewState.Normal);
                previewStateField.RegisterValueChangedCallback(_ => RefreshPreview());
            }

            if (activeThemeField != null)
            {
                activeThemeField.objectType = typeof(UiTheme);
                activeThemeField.RegisterValueChangedCallback(evt =>
                {
                    activeTheme = evt.newValue as UiTheme;
                    RebuildDetails();
                });
            }

            if (themeList != null)
            {
                themeList.makeItem = () => new Label();
                themeList.bindItem = (element, index) => ((Label)element).text = themes[index] != null ? themes[index].DisplayName : "<missing>";
                themeList.selectionChanged += objects =>
                {
                    foreach (object item in objects)
                    {
                        activeTheme = item as UiTheme;
                        if (activeThemeField != null)
                            activeThemeField.value = activeTheme;
                        RebuildDetails();
                        break;
                    }
                };
            }

            if (styleList != null)
            {
                styleList.makeItem = () => new Label();
                styleList.bindItem = (element, index) =>
                {
                    UiBaseStyle style = activeTheme != null && index < activeTheme.Styles.Count ? activeTheme.Styles[index] : null;
                    ((Label)element).text = style != null ? $"{style.DisplayName} ({style.GetType().Name})" : "<missing>";
                };
                styleList.selectionChanged += objects =>
                {
                    foreach (object item in objects)
                    {
                        SelectInspectorTarget(item as Object);
                        break;
                    }
                };
            }
        }

        private void RefreshThemes()
        {
            themes.Clear();
            string[] guids = AssetDatabase.FindAssets("t:UiTheme");
            for (int i = 0; i < guids.Length; i++)
            {
                UiTheme theme = AssetDatabase.LoadAssetAtPath<UiTheme>(AssetDatabase.GUIDToAssetPath(guids[i]));
                if (theme != null)
                    themes.Add(theme);
            }

            if (activeTheme == null && themes.Count > 0)
                activeTheme = themes[0];

            if (activeThemeField != null)
                activeThemeField.value = activeTheme;
            if (themeList != null)
            {
                themeList.itemsSource = themes;
                themeList.Rebuild();
            }

            RebuildDetails();
        }

        private void RebuildDetails()
        {
            if (styleList != null)
            {
                styleList.itemsSource = activeTheme != null ? new List<UiBaseStyle>(activeTheme.Styles) : new List<UiBaseStyle>();
                styleList.Rebuild();
            }

            RebuildTokenSummary();
            RebuildValidation();
            SelectInspectorTarget(activeTheme);
            if (previewLabel != null)
                RefreshPreview();
        }

        private void RebuildTokenSummary()
        {
            if (tokenScroll == null)
                return;

            tokenScroll.Clear();
            if (activeTheme == null)
            {
                tokenScroll.Add(new Label("No theme selected."));
                return;
            }

            tokenScroll.Add(new Label($"Theme: {activeTheme.DisplayName}"));
            tokenScroll.Add(new Label($"Styles: {activeTheme.Styles.Count}"));
            tokenScroll.Add(new Label($"Color tokens: {activeTheme.ColorTokens.Count}"));
            for (int i = 0; i < activeTheme.ColorTokens.Count; i++)
            {
                UiColorTokenValue entry = activeTheme.ColorTokens[i];
                VisualElement row = CreateTokenRow(entry.token != null ? entry.token.DisplayName : "<missing>", entry.value.ToString(), () =>
                {
                    GPUIThemeStudioAssetUtility.RemoveToken(activeTheme, entry.token);
                    RebuildDetailsAfterAssetMutation();
                });
                tokenScroll.Add(row);
            }

            tokenScroll.Add(new Label($"Spacing tokens: {activeTheme.SpacingTokens.Count}"));
            for (int i = 0; i < activeTheme.SpacingTokens.Count; i++)
            {
                UiSpacingTokenValue entry = activeTheme.SpacingTokens[i];
                VisualElement row = CreateTokenRow(entry.token != null ? entry.token.DisplayName : "<missing>", entry.value.ToString("0.###"), () =>
                {
                    GPUIThemeStudioAssetUtility.RemoveToken(activeTheme, entry.token);
                    RebuildDetailsAfterAssetMutation();
                });
                tokenScroll.Add(row);
            }
        }

        private static VisualElement CreateTokenRow(string tokenName, string tokenValue, System.Action removeAction)
        {
            VisualElement row = new VisualElement { name = "token-map-row" };
            row.AddToClassList("gpui-token-map-row");
            Label label = new Label($"{tokenName}: {tokenValue}");
            label.AddToClassList("gpui-token-map-label");
            Button remove = new Button(removeAction) { text = "Remove" };
            row.Add(label);
            row.Add(remove);
            return row;
        }

        private void RebuildValidation()
        {
            if (validationScroll == null)
                return;

            validationScroll.Clear();
            if (activeTheme == null)
            {
                validationScroll.Add(new Label("No active theme."));
                return;
            }

            List<string> messages = activeTheme.Validate();
            if (messages.Count == 0)
            {
                validationScroll.Add(new Label("No validation issues."));
                return;
            }

            for (int i = 0; i < messages.Count; i++)
                validationScroll.Add(new HelpBox(messages[i], HelpBoxMessageType.Warning));
        }

        private void SelectInspectorTarget(Object target)
        {
            if (inspectorHost == null)
                return;

            inspectorHost.Clear();
            if (target != null)
                inspectorHost.Bind(new SerializedObject(target));
        }

        private void CreateThemeAsset()
        {
            string path = EditorUtility.SaveFilePanelInProject("Create GPUI Theme", "New GPUI Theme", "asset", "Choose where to create the theme asset.");
            if (string.IsNullOrEmpty(path))
                return;

            activeTheme = GPUIThemeStudioAssetUtility.CreateTheme(path);
            AssetDatabase.SaveAssets();
            RefreshThemes();
        }

        private void CreateColorTokenAsset()
        {
            string path = EditorUtility.SaveFilePanelInProject("Create GPUI Color Token", "New Color Token", "asset", "Choose where to create the token asset.");
            if (string.IsNullOrEmpty(path))
                return;

            UiColorToken token = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>(path);
            if (colorTokenField != null)
                colorTokenField.value = token;
            AssetDatabase.SaveAssets();
        }

        private void CreateSpacingTokenAsset()
        {
            string path = EditorUtility.SaveFilePanelInProject("Create GPUI Spacing Token", "New Spacing Token", "asset", "Choose where to create the token asset.");
            if (string.IsNullOrEmpty(path))
                return;

            UiSpacingToken token = GPUIThemeStudioAssetUtility.CreateToken<UiSpacingToken>(path);
            if (spacingTokenField != null)
                spacingTokenField.value = token;
            AssetDatabase.SaveAssets();
        }

        private void CreateRoleAsset()
        {
            UiStyleAssetType styleType = styleTypeField != null ? (UiStyleAssetType)styleTypeField.value : UiStyleAssetType.Panel;
            string roleName = ObjectNames.NicifyVariableName(styleType.ToString()) + " Role";
            string path = EditorUtility.SaveFilePanelInProject("Create GPUI Style Role", roleName, "asset", "Choose where to create the role asset.");
            if (string.IsNullOrEmpty(path))
                return;

            UiStyleRole role = GPUIThemeStudioAssetUtility.CreateRole(styleType, path);
            if (styleRoleField != null)
                styleRoleField.value = role;
            AssetDatabase.SaveAssets();
        }

        private void CreateStyleAsset()
        {
            if (activeTheme == null)
            {
                EditorUtility.DisplayDialog("Create Style", "Select or create a theme first.", "OK");
                return;
            }

            string path = AssetDatabase.GetAssetPath(activeTheme);
            UiStyleAssetType styleType = styleTypeField != null ? (UiStyleAssetType)styleTypeField.value : UiStyleAssetType.Panel;
            UiBaseStyle style = GPUIThemeStudioAssetUtility.CreateStyle(styleType);
            style.name = ObjectNames.NicifyVariableName(styleType.ToString()) + " Style";
            style.Role = styleRoleField != null ? styleRoleField.value as UiStyleRole : null;
            if (!GPUIThemeStudioAssetUtility.IsRoleCompatible(styleType, style.Role))
            {
                Object.DestroyImmediate(style);
                EditorUtility.DisplayDialog("Create Style", "The selected role type does not match the selected style type.", "OK");
                return;
            }

            GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(activeTheme, style, path);
            AssetDatabase.SaveAssets();
            GPUIEditorCompatibility.RefreshOpenSceneStyledElements();
            RebuildDetails();
        }

        private void SetColorToken()
        {
            if (activeTheme == null || colorTokenField == null || colorTokenValueField == null)
                return;

            UiColorToken token = colorTokenField.value as UiColorToken;
            if (token == null)
                return;

            GPUIThemeStudioAssetUtility.SetToken(activeTheme, token, colorTokenValueField.value);
            RebuildDetailsAfterAssetMutation();
        }

        private void RemoveColorToken()
        {
            if (activeTheme == null || colorTokenField == null)
                return;

            UiColorToken token = colorTokenField.value as UiColorToken;
            if (token == null)
                return;

            GPUIThemeStudioAssetUtility.RemoveToken(activeTheme, token);
            RebuildDetailsAfterAssetMutation();
        }

        private void SetSpacingToken()
        {
            if (activeTheme == null || spacingTokenField == null || spacingTokenValueField == null)
                return;

            UiSpacingToken token = spacingTokenField.value as UiSpacingToken;
            if (token == null)
                return;

            GPUIThemeStudioAssetUtility.SetToken(activeTheme, token, spacingTokenValueField.value);
            RebuildDetailsAfterAssetMutation();
        }

        private void RemoveSpacingToken()
        {
            if (activeTheme == null || spacingTokenField == null)
                return;

            UiSpacingToken token = spacingTokenField.value as UiSpacingToken;
            if (token == null)
                return;

            GPUIThemeStudioAssetUtility.RemoveToken(activeTheme, token);
            RebuildDetailsAfterAssetMutation();
        }

        private void RebuildDetailsAfterAssetMutation()
        {
            AssetDatabase.SaveAssets();
            GPUIEditorCompatibility.RefreshOpenSceneStyledElements();
            RebuildDetails();
        }

        private void RefreshPreview()
        {
            if (previewLabel == null)
                return;

            UiPreviewState state = previewStateField != null ? (UiPreviewState)previewStateField.value : UiPreviewState.Normal;
            previewLabel.text = activeTheme != null ? $"{activeTheme.DisplayName} - {state}" : "Select a theme or style";
        }

        private static void BuildFallbackUi(VisualElement root)
        {
            VisualElement container = new VisualElement { name = "theme-studio-root" };
            root.Add(container);
            container.Add(new HelpBox("Theme Studio UXML could not be loaded.", HelpBoxMessageType.Error));
        }
    }

    public static class GPUIThemeStudioAssetUtility
    {
        public static UiTheme CreateTheme(string assetPath)
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            theme.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(theme, assetPath);
            GPUIEditorCompatibility.MarkDirty(theme);
            return theme;
        }

        public static TToken CreateToken<TToken>(string assetPath)
            where TToken : UiToken
        {
            TToken token = ScriptableObject.CreateInstance<TToken>();
            token.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(token, assetPath);
            GPUIEditorCompatibility.MarkDirty(token);
            return token;
        }

        public static UiStyleRole CreateRole(UiStyleAssetType styleType, string assetPath)
        {
            UiStyleRole role;
            switch (styleType)
            {
                case UiStyleAssetType.Text:
                    role = ScriptableObject.CreateInstance<TextStyleRole>();
                    break;
                case UiStyleAssetType.Image:
                    role = ScriptableObject.CreateInstance<ImageStyleRole>();
                    break;
                case UiStyleAssetType.Button:
                    role = ScriptableObject.CreateInstance<ButtonStyleRole>();
                    break;
                case UiStyleAssetType.AutoLayout:
                    role = ScriptableObject.CreateInstance<AutoLayoutStyleRole>();
                    break;
                case UiStyleAssetType.Toggle:
                    role = ScriptableObject.CreateInstance<ToggleStyleRole>();
                    break;
                case UiStyleAssetType.ProgressBar:
                    role = ScriptableObject.CreateInstance<ProgressBarStyleRole>();
                    break;
                case UiStyleAssetType.Slider:
                    role = ScriptableObject.CreateInstance<SliderStyleRole>();
                    break;
                case UiStyleAssetType.InputField:
                    role = ScriptableObject.CreateInstance<InputFieldStyleRole>();
                    break;
                case UiStyleAssetType.Dropdown:
                    role = ScriptableObject.CreateInstance<DropdownStyleRole>();
                    break;
                default:
                    role = ScriptableObject.CreateInstance<PanelStyleRole>();
                    break;
            }

            role.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(role, assetPath);
            GPUIEditorCompatibility.MarkDirty(role);
            return role;
        }

        public static void AddOrReplaceStyleInTheme(UiTheme theme, UiBaseStyle style, string assetPath)
        {
            if (theme == null || style == null || string.IsNullOrEmpty(assetPath))
                return;

            SetThemeStyle(theme, style);
            AssetDatabase.AddObjectToAsset(style, assetPath);
            GPUIEditorCompatibility.MarkDirty(theme);
            GPUIEditorCompatibility.MarkDirty(style);
        }

        public static bool IsRoleCompatible(UiStyleAssetType styleType, UiStyleRole role)
        {
            if (role == null)
                return true;

            switch (styleType)
            {
                case UiStyleAssetType.Text:
                    return role is TextStyleRole;
                case UiStyleAssetType.Image:
                    return role is ImageStyleRole;
                case UiStyleAssetType.Button:
                    return role is ButtonStyleRole;
                case UiStyleAssetType.AutoLayout:
                    return role is AutoLayoutStyleRole;
                case UiStyleAssetType.Toggle:
                    return role is ToggleStyleRole;
                case UiStyleAssetType.ProgressBar:
                    return role is ProgressBarStyleRole;
                case UiStyleAssetType.Slider:
                    return role is SliderStyleRole;
                case UiStyleAssetType.InputField:
                    return role is InputFieldStyleRole;
                case UiStyleAssetType.Dropdown:
                    return role is DropdownStyleRole;
                default:
                    return role is PanelStyleRole;
            }
        }

        private static void SetThemeStyle(UiTheme theme, UiBaseStyle style)
        {
            if (style is TextUiStyle textStyle)
                theme.SetStyle(textStyle);
            else if (style is ImageUiStyle imageStyle)
                theme.SetStyle(imageStyle);
            else if (style is ButtonUiStyle buttonStyle)
                theme.SetStyle(buttonStyle);
            else if (style is AutoLayoutUiStyle autoLayoutStyle)
                theme.SetStyle(autoLayoutStyle);
            else if (style is ToggleUiStyle toggleStyle)
                theme.SetStyle(toggleStyle);
            else if (style is ProgressBarUiStyle progressBarStyle)
                theme.SetStyle(progressBarStyle);
            else if (style is SliderUiStyle sliderStyle)
                theme.SetStyle(sliderStyle);
            else if (style is InputFieldUiStyle inputFieldStyle)
                theme.SetStyle(inputFieldStyle);
            else if (style is DropdownUiStyle dropdownStyle)
                theme.SetStyle(dropdownStyle);
            else if (style is PanelUiStyle panelStyle)
                theme.SetStyle(panelStyle);
            else
                theme.AddStyle(style);
        }

        public static void SetToken(UiTheme theme, UiColorToken token, Color value)
        {
            if (theme == null || token == null)
                return;

            theme.SetToken(token, value);
            GPUIEditorCompatibility.MarkDirty(theme);
        }

        public static void SetToken(UiTheme theme, UiSpacingToken token, float value)
        {
            if (theme == null || token == null)
                return;

            theme.SetToken(token, value);
            GPUIEditorCompatibility.MarkDirty(theme);
        }

        public static bool RemoveToken(UiTheme theme, UiColorToken token)
        {
            if (theme == null || token == null)
                return false;

            bool removed = theme.RemoveToken(token);
            if (removed)
                GPUIEditorCompatibility.MarkDirty(theme);
            return removed;
        }

        public static bool RemoveToken(UiTheme theme, UiSpacingToken token)
        {
            if (theme == null || token == null)
                return false;

            bool removed = theme.RemoveToken(token);
            if (removed)
                GPUIEditorCompatibility.MarkDirty(theme);
            return removed;
        }

        public static UiBaseStyle CreateStyle(UiStyleAssetType styleType)
        {
            switch (styleType)
            {
                case UiStyleAssetType.Text:
                    return ScriptableObject.CreateInstance<TextUiStyle>();
                case UiStyleAssetType.Image:
                    return ScriptableObject.CreateInstance<ImageUiStyle>();
                case UiStyleAssetType.Button:
                    return ScriptableObject.CreateInstance<ButtonUiStyle>();
                case UiStyleAssetType.AutoLayout:
                    return ScriptableObject.CreateInstance<AutoLayoutUiStyle>();
                case UiStyleAssetType.Toggle:
                    return ScriptableObject.CreateInstance<ToggleUiStyle>();
                case UiStyleAssetType.ProgressBar:
                    return ScriptableObject.CreateInstance<ProgressBarUiStyle>();
                case UiStyleAssetType.Slider:
                    return ScriptableObject.CreateInstance<SliderUiStyle>();
                case UiStyleAssetType.InputField:
                    return ScriptableObject.CreateInstance<InputFieldUiStyle>();
                case UiStyleAssetType.Dropdown:
                    return ScriptableObject.CreateInstance<DropdownUiStyle>();
                default:
                    return ScriptableObject.CreateInstance<PanelUiStyle>();
            }
        }
    }
}
