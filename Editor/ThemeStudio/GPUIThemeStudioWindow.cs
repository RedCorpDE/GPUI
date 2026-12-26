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
            "create-starter-button",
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
            "advanced-token-mappings",
            "advanced-token-fields",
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
        private ScrollView advancedTokenFields;
        private UiTheme advancedTokenTheme;
        private ScrollView validationScroll;
        private InspectorElement inspectorHost;
        private Label previewLabel;
        private VisualElement previewSurface;
        private UiBaseStyle previewStyle;
        private EnumField styleTypeField;
        private ObjectField styleRoleField;
        private ObjectField colorTokenField;
        private ColorField colorTokenValueField;
        private ObjectField spacingTokenField;
        private FloatField spacingTokenValueField;
        private EnumField previewStateField;
        private UiTheme activeTheme;

        [MenuItem("Red Corp/Modular General Purpose UI Framework/Theme Studio")]
        public static void Open()
        {
            GPUIThemeStudioWindow window = GetWindow<GPUIThemeStudioWindow>();
            window.titleContent = new GUIContent("GPUI Theme Studio");
            window.minSize = new Vector2(980f, 580f);
            window.Show();
        }

        public static void OpenTheme(UiTheme theme)
        {
            GPUIThemeStudioWindow window = GetWindow<GPUIThemeStudioWindow>();
            window.activeTheme = theme;
            window.titleContent = new GUIContent("GPUI Theme Studio");
            window.minSize = new Vector2(980f, 580f);
            window.Show();
            if (window.themeList != null)
                window.RefreshThemes();
        }

        private void OnEnable()
        {
            UiTheme.Validated -= HandleThemeValidation;
            UiTheme.Validated += HandleThemeValidation;
            UiBaseStyle.Validated -= HandleStyleValidation;
            UiBaseStyle.Validated += HandleStyleValidation;
            Undo.undoRedoPerformed -= HandleUndo;
            Undo.undoRedoPerformed += HandleUndo;
        }

        private void OnDisable()
        {
            UiTheme.Validated -= HandleThemeValidation;
            UiBaseStyle.Validated -= HandleStyleValidation;
            Undo.undoRedoPerformed -= HandleUndo;
        }

        private void HandleThemeValidation(UiTheme theme)
        {
            if (theme == activeTheme)
                RefreshPresentation();
        }

        private void HandleStyleValidation(UiBaseStyle style)
        {
            if (style != null && style.OwnerTheme == activeTheme)
                RefreshPresentation();
        }

        private void HandleUndo()
        {
            RefreshPresentation();
            GPUIEditorCompatibility.RefreshOpenSceneStyledElements();
        }

        private void RefreshPresentation()
        {
            RebuildTokenSummary();
            RebuildValidation();
            RefreshPreview();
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
            UnityEditor.PackageManager.PackageInfo package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(GPUIThemeStudioWindow).Assembly);
            if (package != null)
                return AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{package.assetPath}/Editor/ThemeStudio/GPUIThemeStudioWindow.uxml");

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
            UnityEditor.PackageManager.PackageInfo package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(GPUIThemeStudioWindow).Assembly);
            if (package != null)
                return AssetDatabase.LoadAssetAtPath<StyleSheet>($"{package.assetPath}/Editor/ThemeStudio/GPUIThemeStudioWindow.uss");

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
            advancedTokenFields = rootVisualElement.Q<ScrollView>("advanced-token-fields");
            advancedTokenTheme = null;
            validationScroll = rootVisualElement.Q<ScrollView>("validation-scroll");
            inspectorHost = rootVisualElement.Q<InspectorElement>("inspector-host");
            previewLabel = rootVisualElement.Q<Label>("preview-label");
            previewSurface = rootVisualElement.Q<VisualElement>("preview-surface");
            styleTypeField = rootVisualElement.Q<EnumField>("style-type-field");
            styleRoleField = rootVisualElement.Q<ObjectField>("style-role-field");
            colorTokenField = rootVisualElement.Q<ObjectField>("color-token-field");
            colorTokenValueField = rootVisualElement.Q<ColorField>("color-token-value-field");
            spacingTokenField = rootVisualElement.Q<ObjectField>("spacing-token-field");
            spacingTokenValueField = rootVisualElement.Q<FloatField>("spacing-token-value-field");
            previewStateField = rootVisualElement.Q<EnumField>("preview-state-field");

            Button refresh = rootVisualElement.Q<Button>("refresh-button");
            Button createTheme = rootVisualElement.Q<Button>("create-theme-button");
            Button createStarter = rootVisualElement.Q<Button>("create-starter-button");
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
            if (createStarter != null)
                createStarter.clicked += GPUIStarterKit.CreateStarterKit;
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
            {
                styleTypeField.Init(UiStyleAssetType.Panel);
                styleTypeField.RegisterValueChangedCallback(_ => UpdateRoleFilter());
            }
            UpdateRoleFilter();
            if (colorTokenField != null)
            {
                colorTokenField.objectType = typeof(UiColorToken);
                colorTokenField.RegisterValueChangedCallback(evt =>
                {
                    if (colorTokenValueField != null && activeTheme != null && evt.newValue is UiColorToken token &&
                        activeTheme.TryResolve(token, out Color value))
                        colorTokenValueField.SetValueWithoutNotify(value);
                });
            }
            if (spacingTokenField != null)
            {
                spacingTokenField.objectType = typeof(UiSpacingToken);
                spacingTokenField.RegisterValueChangedCallback(evt =>
                {
                    if (spacingTokenValueField != null && activeTheme != null && evt.newValue is UiSpacingToken token &&
                        activeTheme.TryResolve(token, out float value))
                        spacingTokenValueField.SetValueWithoutNotify(value);
                });
            }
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
                    previewStyle = null;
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
                            activeThemeField.SetValueWithoutNotify(activeTheme);
                        previewStyle = null;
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
                        RefreshPreview();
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

            themes.Sort((left, right) => string.Compare(left.DisplayName, right.DisplayName, System.StringComparison.OrdinalIgnoreCase));
            if (activeTheme == null && themes.Count > 0)
                activeTheme = themes[0];

            if (activeThemeField != null)
                activeThemeField.SetValueWithoutNotify(activeTheme);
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
            BindAdvancedTokenMappings();
            RebuildValidation();
            if (activeTheme != null && previewStyle != null && previewStyle.OwnerTheme == activeTheme)
                SelectInspectorTarget(previewStyle);
            else
                SelectInspectorTarget(activeTheme);
            RefreshPreview();
        }

        private void BindAdvancedTokenMappings()
        {
            if (advancedTokenFields == null)
                return;

            // Keep the native serialized fields bound when validation/preview
            // refreshes, instead of rebuilding an editor while typing.
            UiTheme nextTheme = activeTheme != null ? activeTheme : null;
            advancedTokenFields.SetEnabled(nextTheme == null || GPUIThemeStudioAssetUtility.IsProjectTheme(nextTheme));
            if (ReferenceEquals(advancedTokenTheme, nextTheme) && advancedTokenFields.childCount > 0)
                return;

            advancedTokenFields.Unbind();
            advancedTokenFields.Clear();
            advancedTokenTheme = nextTheme;
            if (nextTheme == null)
            {
                advancedTokenFields.Add(new Label("Select a theme to configure its token mappings."));
                return;
            }

            SerializedObject serializedTheme = new SerializedObject(nextTheme);
            string[] properties =
            {
                "gradientTokens", "cornerRadiusTokens", "borderTokens",
                "shadowTokens", "spriteTokens", "materialTokens"
            };
            foreach (string property in properties)
            {
                SerializedProperty mapping = serializedTheme.FindProperty(property);
                if (mapping != null)
                    advancedTokenFields.Add(new PropertyField(mapping));
            }
            advancedTokenFields.Bind(serializedTheme);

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
                VisualElement swatch = new VisualElement();
                swatch.style.width = 18f;
                swatch.style.height = 18f;
                swatch.style.marginRight = 6f;
                swatch.style.backgroundColor = entry.value;
                swatch.tooltip = "#" + ColorUtility.ToHtmlStringRGBA(entry.value);
                row.Insert(0, swatch);
                Button edit = new Button(() =>
                {
                    colorTokenField.value = entry.token;
                    colorTokenValueField.value = entry.value;
                }) { text = "Edit", tooltip = "Load this token into the color editor" };
                edit.SetEnabled(entry.token != null);
                row.Insert(row.childCount - 1, edit);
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
                Button edit = new Button(() =>
                {
                    spacingTokenField.value = entry.token;
                    spacingTokenValueField.value = entry.value;
                }) { text = "Edit", tooltip = "Load this token into the spacing editor" };
                edit.SetEnabled(entry.token != null);
                row.Insert(row.childCount - 1, edit);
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
            previewStyle = target as UiBaseStyle;
            if (inspectorHost == null)
                return;

            inspectorHost.Clear();
            if (target != null)
                inspectorHost.Bind(new SerializedObject(target));
        }

        private void UpdateRoleFilter()
        {
            if (styleRoleField == null)
                return;

            UiStyleAssetType type = styleTypeField != null ? (UiStyleAssetType)styleTypeField.value : UiStyleAssetType.Panel;
            if (!GPUIThemeStudioAssetUtility.IsRoleCompatible(type, styleRoleField.value as UiStyleRole))
                styleRoleField.SetValueWithoutNotify(null);
            styleRoleField.objectType = GPUIThemeStudioAssetUtility.GetRoleType(type);
        }

        private void CreateThemeAsset()
        {
            string path = EditorUtility.SaveFilePanelInProject("Create GPUI Theme", "New GPUI Theme", "asset", "Choose where to create the theme asset.");
            if (string.IsNullOrEmpty(path))
                return;

            activeTheme = GPUIThemeStudioAssetUtility.CreateTheme(path);
            AssetDatabase.SaveAssetIfDirty(activeTheme);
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
            AssetDatabase.SaveAssetIfDirty(token);
        }

        private void CreateSpacingTokenAsset()
        {
            string path = EditorUtility.SaveFilePanelInProject("Create GPUI Spacing Token", "New Spacing Token", "asset", "Choose where to create the token asset.");
            if (string.IsNullOrEmpty(path))
                return;

            UiSpacingToken token = GPUIThemeStudioAssetUtility.CreateToken<UiSpacingToken>(path);
            if (spacingTokenField != null)
                spacingTokenField.value = token;
            AssetDatabase.SaveAssetIfDirty(token);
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
            AssetDatabase.SaveAssetIfDirty(role);
        }

        private void CreateStyleAsset()
        {
            if (activeTheme == null)
            {
                EditorUtility.DisplayDialog("Create Style", "Select or create a theme first.", "OK");
                return;
            }

            string path = AssetDatabase.GetAssetPath(activeTheme);
            if (!GPUIThemeStudioAssetUtility.IsProjectTheme(activeTheme))
            {
                EditorUtility.DisplayDialog("Create Style", "Create or select a project-owned theme under Assets before editing.", "OK");
                return;
            }

            UiStyleAssetType styleType = styleTypeField != null ? (UiStyleAssetType)styleTypeField.value : UiStyleAssetType.Panel;
            UiBaseStyle style = GPUIThemeStudioAssetUtility.CreateStyle(styleType);
            style.name = ObjectNames.NicifyVariableName(styleType.ToString()) + " Style";
            style.Role = styleRoleField != null ? styleRoleField.value as UiStyleRole : null;
            if (style.Role == null || !GPUIThemeStudioAssetUtility.IsRoleCompatible(styleType, style.Role))
            {
                Object.DestroyImmediate(style);
                EditorUtility.DisplayDialog("Create Style", "Select or create a matching role before creating the style.", "OK");
                return;
            }

            GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(activeTheme, style, path);
            AssetDatabase.SaveAssetIfDirty(activeTheme);
            GPUIEditorCompatibility.RefreshOpenSceneStyledElements();
            RebuildDetails();
        }

        private void SetColorToken()
        {
            if (!GPUIThemeStudioAssetUtility.IsProjectTheme(activeTheme) || colorTokenField == null || colorTokenValueField == null)
                return;

            UiColorToken token = colorTokenField.value as UiColorToken;
            if (token == null)
                return;

            GPUIThemeStudioAssetUtility.SetToken(activeTheme, token, colorTokenValueField.value);
            RebuildDetailsAfterAssetMutation();
        }

        private void RemoveColorToken()
        {
            if (!GPUIThemeStudioAssetUtility.IsProjectTheme(activeTheme) || colorTokenField == null)
                return;

            UiColorToken token = colorTokenField.value as UiColorToken;
            if (token == null)
                return;

            GPUIThemeStudioAssetUtility.RemoveToken(activeTheme, token);
            RebuildDetailsAfterAssetMutation();
        }

        private void SetSpacingToken()
        {
            if (!GPUIThemeStudioAssetUtility.IsProjectTheme(activeTheme) || spacingTokenField == null || spacingTokenValueField == null)
                return;

            UiSpacingToken token = spacingTokenField.value as UiSpacingToken;
            if (token == null)
                return;

            GPUIThemeStudioAssetUtility.SetToken(activeTheme, token, spacingTokenValueField.value);
            RebuildDetailsAfterAssetMutation();
        }

        private void RemoveSpacingToken()
        {
            if (!GPUIThemeStudioAssetUtility.IsProjectTheme(activeTheme) || spacingTokenField == null)
                return;

            UiSpacingToken token = spacingTokenField.value as UiSpacingToken;
            if (token == null)
                return;

            GPUIThemeStudioAssetUtility.RemoveToken(activeTheme, token);
            RebuildDetailsAfterAssetMutation();
        }

        private void RebuildDetailsAfterAssetMutation()
        {
            if (activeTheme != null)
                AssetDatabase.SaveAssetIfDirty(activeTheme);
            GPUIEditorCompatibility.RefreshOpenSceneStyledElements();
            RebuildDetails();
        }

        private void RefreshPreview()
        {
            if (previewLabel == null)
                return;

            UiPreviewState state = previewStateField != null ? (UiPreviewState)previewStateField.value : UiPreviewState.Normal;
            previewLabel.text = activeTheme != null ? $"{activeTheme.DisplayName} — {state}" : "Select a theme or style";
            if (previewSurface == null)
                return;

            VisualElement previous = previewSurface.Q<VisualElement>("style-preview-card");
            previous?.RemoveFromHierarchy();
            if (activeTheme != null)
                previewSurface.Add(GPUIThemePreview.Build(activeTheme, previewStyle, state));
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
        public static System.Type GetRoleType(UiStyleAssetType type)
        {
            switch (type)
            {
                case UiStyleAssetType.Text: return typeof(TextStyleRole);
                case UiStyleAssetType.Image: return typeof(ImageStyleRole);
                case UiStyleAssetType.Button: return typeof(ButtonStyleRole);
                case UiStyleAssetType.AutoLayout: return typeof(AutoLayoutStyleRole);
                case UiStyleAssetType.Toggle: return typeof(ToggleStyleRole);
                case UiStyleAssetType.ProgressBar: return typeof(ProgressBarStyleRole);
                case UiStyleAssetType.Slider: return typeof(SliderStyleRole);
                case UiStyleAssetType.InputField: return typeof(InputFieldStyleRole);
                case UiStyleAssetType.Dropdown: return typeof(DropdownStyleRole);
                default: return typeof(PanelStyleRole);
            }
        }

        public static bool IsProjectTheme(UiTheme theme)
        {
            return theme != null && AssetDatabase.GetAssetPath(theme).StartsWith("Assets/", System.StringComparison.Ordinal);
        }

        private static string NewAssetPath(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/", System.StringComparison.Ordinal) ||
                !assetPath.EndsWith(".asset", System.StringComparison.OrdinalIgnoreCase))
                throw new System.ArgumentException("Choose a project-owned Assets/*.asset path.", nameof(assetPath));

            return AssetDatabase.GenerateUniqueAssetPath(assetPath);
        }
        public static UiTheme CreateTheme(string assetPath)
        {
            assetPath = NewAssetPath(assetPath);
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            theme.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(theme, assetPath);
            GPUIEditorCompatibility.MarkDirty(theme);
            return theme;
        }

        public static TToken CreateToken<TToken>(string assetPath)
            where TToken : UiToken
        {
            assetPath = NewAssetPath(assetPath);
            TToken token = ScriptableObject.CreateInstance<TToken>();
            token.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(token, assetPath);
            GPUIEditorCompatibility.MarkDirty(token);
            return token;
        }

        public static UiStyleRole CreateRole(UiStyleAssetType styleType, string assetPath)
        {
            assetPath = NewAssetPath(assetPath);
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

            if (AssetDatabase.GetAssetPath(theme) != assetPath ||
                !assetPath.StartsWith("Assets/", System.StringComparison.Ordinal) || AssetDatabase.Contains(style))
                throw new System.InvalidOperationException("Styles must be new objects stored in their project-owned theme asset.");

            AssetDatabase.AddObjectToAsset(style, assetPath);
            Undo.RecordObject(theme, "Add GPUI Style");
            Undo.RecordObject(style, "Assign GPUI Style");
            foreach (UiBaseStyle previous in theme.Styles)
            {
                if (previous != null && previous.Role == style.Role && previous.GetType() == style.GetType())
                {
                    Undo.RecordObject(previous, "Replace GPUI Style");
                    EditorUtility.SetDirty(previous);
                }
            }

            SetThemeStyle(theme, style);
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
            if (!IsProjectTheme(theme) || token == null)
                return;

            Undo.RecordObject(theme, "Set GPUI Token");
            theme.SetToken(token, value);
            GPUIEditorCompatibility.MarkDirty(theme);
        }

        public static void SetToken(UiTheme theme, UiSpacingToken token, float value)
        {
            if (!IsProjectTheme(theme) || token == null)
                return;

            Undo.RecordObject(theme, "Set GPUI Token");
            theme.SetToken(token, value);
            GPUIEditorCompatibility.MarkDirty(theme);
        }

        public static bool RemoveToken(UiTheme theme, UiColorToken token)
        {
            if (!IsProjectTheme(theme) || token == null)
                return false;

            Undo.RecordObject(theme, "Remove GPUI Token");
            bool removed = theme.RemoveToken(token);
            if (removed)
                GPUIEditorCompatibility.MarkDirty(theme);
            return removed;
        }

        public static bool RemoveToken(UiTheme theme, UiSpacingToken token)
        {
            if (!IsProjectTheme(theme) || token == null)
                return false;

            Undo.RecordObject(theme, "Remove GPUI Token");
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
