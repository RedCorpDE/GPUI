using System.Collections.Generic;
using RedCorp.GPUI;
using RedCorp.GPUI.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace RedCorp.GPUI.ThemeStudio.Editor
{
    public sealed class GPUIThemeStudioWindow : EditorWindow
    {
        private const string LayoutName = "GPUIThemeStudioWindow";
        private const string StyleSheetName = "GPUIThemeStudioWindow";

        [SerializeField] private GPUIPalette selectedPalette;
        [SerializeField] private string newPaletteName = "New Palette";
        [SerializeField] private GPUISkin previewSkin;
        [SerializeField] private GPUISkinKey selectedSkinKey;
        [SerializeField] private Object selectedSceneObject;
        [SerializeField] private Object selectedThemeStudioAsset;
        [SerializeField] private GPUIThemeStudioPreviewState previewState;
        [SerializeField] private GPUIThemeStudioPreviewSize previewSize = GPUIThemeStudioPreviewSize.Desktop;
        [SerializeField] private GPUIThemeStudioInspectorTarget inspectorTarget = GPUIThemeStudioInspectorTarget.Palette;
        [SerializeField] private GPUIThemeStudioSkinEditTab skinEditTab;
        [SerializeField] private TextAsset cssImportSource;
        [SerializeField] private string cssImportSelector = ".button-primary";
        [SerializeField] private string cssImportSkinName = "Imported Skin";
        [SerializeField] private GPUISkinAssetKind cssImportSkinKind = GPUISkinAssetKind.Button;
        [SerializeField] private bool cssImportBindDefault;
        [SerializeField] private bool cssImportBindReplacement = true;

        private readonly List<GPUIPalette> palettes = new List<GPUIPalette>();
        private readonly List<GPUISkin> allManagedSkins = new List<GPUISkin>();
        private readonly List<GPUISkinKey> allManagedSkinKeys = new List<GPUISkinKey>();
        private readonly List<GPUISkin> managedSkins = new List<GPUISkin>();
        private readonly List<GPUISkinKey> managedSkinKeys = new List<GPUISkinKey>();
        private ListView paletteList;
        private ListView skinList;
        private ListView skinKeyList;
        private ToolbarSearchField skinSearchField;
        private ToolbarSearchField skinKeySearchField;
        private ObjectField paletteField;
        private TextField paletteNameField;
        private TextField skinNameField;
        private EnumField skinKindField;
        private Toggle bindDefaultToggle;
        private TextField skinKeyNameField;
        private ObjectField authoredSkinField;
        private ObjectField replacementKeyField;
        private ObjectField replacementSkinField;
        private ObjectField sceneObjectField;
        private TextField variantNameField;
        private Toggle bindReplacementToggle;
        private ObjectField previewSkinField;
        private EnumField previewStateField;
        private EnumField previewSizeField;
        private EnumField inspectorTargetField;
        private EnumField copyStateSourceField;
        private EnumField copyStateTargetField;
        private EnumField skinEditTabField;
        private EnumField surfaceFillTokenField;
        private EnumField surfaceDetailTokenField;
        private EnumField stateTokenTargetField;
        private EnumField stateFillTokenField;
        private EnumField stateDetailTokenField;
        private EnumField paletteColorTokenField;
        private ColorField paletteColorValueField;
        private Toggle paletteColorOverrideToggle;
        private ObjectField cssImportSourceField;
        private TextField cssImportSelectorField;
        private TextField cssImportSkinNameField;
        private EnumField cssImportSkinKindField;
        private ObjectField cssImportSkinKeyField;
        private Toggle cssImportBindDefaultToggle;
        private Toggle cssImportBindReplacementToggle;
        private Label cssImportReportLabel;
        private ToolbarButton createChildPaletteButton;
        private ToolbarButton pingSelectedButton;
        private ToolbarButton revealSelectedButton;
        private Button renderPreviewButton;
        private UnityEngine.UIElements.Image previewImage;
        private Texture2D previewTexture;
        private VisualElement inspectorPane;
        private VisualElement skinEditActionsPane;
        private VisualElement inspectorHostPane;
        private VisualElement diagnosticsPane;
        private VisualElement previewPane;

        [MenuItem("Window/GPUI/Theme Studio")]
        public static void Open()
        {
            GPUIThemeStudioWindow window = GetWindow<GPUIThemeStudioWindow>();
            window.titleContent = new GUIContent("GPUI Theme Studio");
            window.minSize = new Vector2(960f, 540f);
            window.Show();
        }

        public void CreateGUI()
        {
            rootVisualElement.Clear();

            StyleSheet styleSheet = LoadStyleSheet();
            if (styleSheet != null)
            {
                rootVisualElement.styleSheets.Add(styleSheet);
            }

            VisualTreeAsset layout = LoadLayout();
            if (layout == null)
            {
                rootVisualElement.Add(new HelpBox(
                    "Missing Editor/ThemeStudio/GPUIThemeStudioWindow.uxml. Theme Studio is UXML-owned so designers can edit the window layout in UI Builder.",
                    HelpBoxMessageType.Error));
                return;
            }

            layout.CloneTree(rootVisualElement);
            BindUxmlLayout();

            RefreshPalettes();
            SelectPalette(selectedPalette);
        }

        private void OnDisable()
        {
            DestroyPreviewTexture();
        }

        private void BindUxmlLayout()
        {
            BindHeaderControls();
            BindAssetTreeControls();

            previewPane = RequiredSlot("preview-pane");
            BindPreviewControls();
            BindInspectorControls();
            diagnosticsPane = RequiredSlot("diagnostics-pane");
            RequiredSlot("skin-creation-controls-slot").Add(BuildSkinCreationPane());
            RequiredSlot("replacement-controls-slot").Add(BuildReplacementPane());
            RequiredSlot("css-import-controls-slot").Add(BuildCssImportPane());
            RequiredSlot("scene-element-controls-slot").Add(BuildSceneElementPane());
        }

        private VisualElement RequiredSlot(string name)
        {
            VisualElement slot = rootVisualElement.Q<VisualElement>(name);
            if (slot != null)
            {
                return slot;
            }

            HelpBox warning = new HelpBox($"Theme Studio UXML is missing required slot '{name}'.", HelpBoxMessageType.Error);
            rootVisualElement.Add(warning);
            return warning;
        }

        private void BindHeaderControls()
        {
            BindToolbarButton("refresh-button", RefreshPalettes);
            BindToolbarButton("create-palette-button", CreateRootPalette);
            createChildPaletteButton = BindToolbarButton("create-child-palette-button", CreateChildPalette);
            pingSelectedButton = BindToolbarButton("ping-selected-button", PingSelectedAsset);
            revealSelectedButton = BindToolbarButton("reveal-selected-button", RevealSelectedAsset);

            paletteNameField = new TextField
            {
                value = newPaletteName
            };
            paletteNameField.RegisterValueChangedCallback(evt => newPaletteName = evt.newValue);
            RequiredSlot("palette-name-slot").Add(paletteNameField);

            paletteField = new ObjectField
            {
                objectType = typeof(GPUIPalette),
                allowSceneObjects = false
            };
            paletteField.RegisterValueChangedCallback(evt => SelectPalette(evt.newValue as GPUIPalette));
            RequiredSlot("selected-palette-slot").Add(paletteField);
        }

        private void BindAssetTreeControls()
        {
            paletteList = new ListView
            {
                itemsSource = palettes,
                selectionType = SelectionType.Single,
                makeItem = () => new Label(),
                bindItem = (element, index) =>
                {
                    Label label = (Label)element;
                    GPUIPalette palette = palettes[index];
                    label.text = palette != null ? palette.name : "<missing>";
                }
            };
            paletteList.style.flexGrow = 1f;
            paletteList.onSelectionChange += selection =>
            {
                foreach (object item in selection)
                {
                    SelectPalette(item as GPUIPalette);
                    break;
                }
            };
            RequiredSlot("palette-list-slot").Add(paletteList);

            skinSearchField = rootVisualElement.Q<ToolbarSearchField>("skin-search-field");
            if (skinSearchField != null)
            {
                skinSearchField.RegisterValueChangedCallback(_ => ApplyManagedAssetFilters());
            }

            skinList = new ListView
            {
                itemsSource = managedSkins,
                selectionType = SelectionType.Single,
                makeItem = () => new Label(),
                bindItem = (element, index) =>
                {
                    Label label = (Label)element;
                    GPUISkin skin = managedSkins[index];
                    label.text = skin != null ? skin.name : "<missing>";
                }
            };
            skinList.onSelectionChange += selection =>
            {
                foreach (object item in selection)
                {
                    SelectManagedSkin(item as GPUISkin);
                    break;
                }
            };
            RequiredSlot("skin-list-slot").Add(skinList);

            skinKeySearchField = rootVisualElement.Q<ToolbarSearchField>("skin-key-search-field");
            if (skinKeySearchField != null)
            {
                skinKeySearchField.RegisterValueChangedCallback(_ => ApplyManagedAssetFilters());
            }

            skinKeyList = new ListView
            {
                itemsSource = managedSkinKeys,
                selectionType = SelectionType.Single,
                makeItem = () => new Label(),
                bindItem = (element, index) =>
                {
                    Label label = (Label)element;
                    GPUISkinKey key = managedSkinKeys[index];
                    label.text = key != null ? key.name : "<missing>";
                }
            };
            skinKeyList.onSelectionChange += selection =>
            {
                foreach (object item in selection)
                {
                    SelectManagedSkinKey(item as GPUISkinKey);
                    break;
                }
            };
            RequiredSlot("skin-key-list-slot").Add(skinKeyList);
        }

        private void BindPreviewControls()
        {
            previewSkinField = new ObjectField
            {
                objectType = typeof(GPUISkin),
                allowSceneObjects = false
            };
            previewSkinField.SetValueWithoutNotify(previewSkin);
            previewSkinField.RegisterValueChangedCallback(evt =>
            {
                previewSkin = evt.newValue as GPUISkin;
                if (previewSkin != null)
                {
                    selectedSkinKey = null;
                    selectedThemeStudioAsset = previewSkin;
                    inspectorTarget = GPUIThemeStudioInspectorTarget.Skin;
                    inspectorTargetField?.SetValueWithoutNotify(inspectorTarget);
                }

                UpdateSelectionCommandState();
                RebuildInspectorPane();
                RenderSkinPreview();
            });
            RequiredSlot("preview-skin-slot").Add(previewSkinField);

            previewStateField = new EnumField(previewState);
            previewStateField.RegisterValueChangedCallback(evt =>
            {
                previewState = (GPUIThemeStudioPreviewState)evt.newValue;
                RenderSkinPreview();
            });
            RequiredSlot("preview-state-slot").Add(previewStateField);

            previewSizeField = new EnumField(previewSize);
            previewSizeField.RegisterValueChangedCallback(evt =>
            {
                previewSize = (GPUIThemeStudioPreviewSize)evt.newValue;
                RebuildPreviewPane();
                RenderSkinPreview();
            });
            RequiredSlot("preview-size-slot").Add(previewSizeField);

            renderPreviewButton = rootVisualElement.Q<Button>("render-preview-button");
            if (renderPreviewButton != null)
            {
                renderPreviewButton.clicked += RenderSkinPreview;
            }
        }

        private void BindInspectorControls()
        {
            inspectorPane = RequiredSlot("inspector-target-slot");
            skinEditActionsPane = RequiredSlot("skin-edit-actions-slot");
            inspectorHostPane = RequiredSlot("inspector-host-slot");

            inspectorTargetField = new EnumField(inspectorTarget);
            inspectorTargetField.RegisterValueChangedCallback(evt =>
            {
                inspectorTarget = (GPUIThemeStudioInspectorTarget)evt.newValue;
                RebuildInspectorPane();
            });
            inspectorPane.Add(inspectorTargetField);
        }

        private ToolbarButton BindToolbarButton(string elementName, System.Action action)
        {
            ToolbarButton button = rootVisualElement.Q<ToolbarButton>(elementName);
            if (button != null)
            {
                button.clicked += action;
            }

            return button;
        }

        private VisualElement BuildSkinCreationPane()
        {
            VisualElement pane = new VisualElement();

            skinNameField = new TextField
            {
                label = "Name",
                value = "New Skin"
            };
            pane.Add(skinNameField);

            skinKindField = new EnumField("Kind", RedCorp.GPUI.Editor.GPUISkinAssetKind.Button);
            pane.Add(skinKindField);

            bindDefaultToggle = new Toggle("Bind Default")
            {
                value = true
            };
            pane.Add(bindDefaultToggle);

            Button createButton = new Button(CreateSkinForSelectedPalette)
            {
                text = "Create Skin"
            };
            pane.Add(createButton);

            return pane;
        }

        private VisualElement BuildReplacementPane()
        {
            VisualElement pane = new VisualElement();

            skinKeyNameField = new TextField
            {
                label = "Key Name",
                value = "New Skin Key"
            };
            pane.Add(skinKeyNameField);

            authoredSkinField = new ObjectField
            {
                label = "Authored Skin",
                objectType = typeof(GPUISkin),
                allowSceneObjects = false
            };
            pane.Add(authoredSkinField);

            Button createKeyButton = new Button(CreateSkinKeyForAuthoredSkin)
            {
                text = "Create / Assign Key"
            };
            pane.Add(createKeyButton);

            replacementKeyField = new ObjectField
            {
                label = "Key",
                objectType = typeof(GPUISkinKey),
                allowSceneObjects = false
            };
            pane.Add(replacementKeyField);

            replacementSkinField = new ObjectField
            {
                label = "Replacement",
                objectType = typeof(GPUISkin),
                allowSceneObjects = false
            };
            pane.Add(replacementSkinField);

            Button bindReplacementButton = new Button(BindReplacementForSelectedPalette)
            {
                text = "Bind Replacement"
            };
            pane.Add(bindReplacementButton);

            variantNameField = new TextField
            {
                label = "Variant",
                value = "Skin Variant"
            };
            pane.Add(variantNameField);

            bindReplacementToggle = new Toggle("Bind Variant")
            {
                value = true
            };
            pane.Add(bindReplacementToggle);

            Button createVariantButton = new Button(CreateVariantForSelectedPalette)
            {
                text = "Create Variant"
            };
            pane.Add(createVariantButton);

            return pane;
        }

        private VisualElement BuildCssImportPane()
        {
            VisualElement pane = new VisualElement();

            cssImportSourceField = new ObjectField
            {
                label = "Source",
                objectType = typeof(TextAsset),
                allowSceneObjects = false
            };
            cssImportSourceField.SetValueWithoutNotify(cssImportSource);
            cssImportSourceField.RegisterValueChangedCallback(evt => cssImportSource = evt.newValue as TextAsset);
            pane.Add(cssImportSourceField);

            VisualElement tokenActions = new VisualElement();
            tokenActions.style.flexDirection = FlexDirection.Row;
            tokenActions.style.flexWrap = Wrap.Wrap;

            Button importVariablesButton = new Button(ImportCssVariablesForSelectedPalette)
            {
                text = "Import Tokens"
            };
            tokenActions.Add(importVariablesButton);

            Button importLayoutButton = new Button(ImportCssLayoutsForSelectedPalette)
            {
                text = "Import Layouts"
            };
            importLayoutButton.style.marginLeft = 4f;
            tokenActions.Add(importLayoutButton);
            pane.Add(tokenActions);

            cssImportSelectorField = new TextField
            {
                label = "Selector",
                value = cssImportSelector
            };
            cssImportSelectorField.RegisterValueChangedCallback(evt => cssImportSelector = evt.newValue);
            pane.Add(cssImportSelectorField);

            cssImportSkinNameField = new TextField
            {
                label = "Skin",
                value = cssImportSkinName
            };
            cssImportSkinNameField.RegisterValueChangedCallback(evt => cssImportSkinName = evt.newValue);
            pane.Add(cssImportSkinNameField);

            cssImportSkinKindField = new EnumField("Kind", cssImportSkinKind);
            cssImportSkinKindField.RegisterValueChangedCallback(evt => cssImportSkinKind = (GPUISkinAssetKind)evt.newValue);
            pane.Add(cssImportSkinKindField);

            cssImportSkinKeyField = new ObjectField
            {
                label = "Skin Key",
                objectType = typeof(GPUISkinKey),
                allowSceneObjects = false
            };
            pane.Add(cssImportSkinKeyField);

            cssImportBindDefaultToggle = new Toggle("Bind Default")
            {
                value = cssImportBindDefault
            };
            cssImportBindDefaultToggle.RegisterValueChangedCallback(evt => cssImportBindDefault = evt.newValue);
            pane.Add(cssImportBindDefaultToggle);

            cssImportBindReplacementToggle = new Toggle("Bind Replacement")
            {
                value = cssImportBindReplacement
            };
            cssImportBindReplacementToggle.RegisterValueChangedCallback(evt => cssImportBindReplacement = evt.newValue);
            pane.Add(cssImportBindReplacementToggle);

            Button importSkinButton = new Button(ImportCssSkinForSelectedPalette)
            {
                text = "Import Skin"
            };
            pane.Add(importSkinButton);

            cssImportReportLabel = new Label("No CSS import report yet.");
            cssImportReportLabel.style.whiteSpace = WhiteSpace.Normal;
            cssImportReportLabel.style.marginTop = 4f;
            pane.Add(cssImportReportLabel);

            return pane;
        }

        private VisualElement BuildSceneElementPane()
        {
            VisualElement pane = new VisualElement();

            sceneObjectField = new ObjectField
            {
                label = "Object",
                objectType = typeof(Object),
                allowSceneObjects = true
            };
            sceneObjectField.SetValueWithoutNotify(selectedSceneObject);
            sceneObjectField.RegisterValueChangedCallback(evt => SelectSceneObject(evt.newValue));
            pane.Add(sceneObjectField);

            VisualElement actions = new VisualElement();
            actions.style.flexDirection = FlexDirection.Row;
            actions.style.flexWrap = Wrap.Wrap;

            Button useSelectionButton = new Button(UseCurrentSceneSelection)
            {
                text = "Use Selection"
            };
            actions.Add(useSelectionButton);

            Button refreshButton = new Button(RefreshSelectedSceneElement)
            {
                text = "Refresh Appearance"
            };
            refreshButton.style.marginLeft = 4f;
            actions.Add(refreshButton);
            pane.Add(actions);

            return pane;
        }

        private void CreateRootPalette()
        {
            CreatePalette(null, true);
        }

        private void CreateChildPalette()
        {
            CreatePalette(selectedPalette, false);
        }

        private void CreatePalette(GPUIPalette parent, bool seedTokenOverrides)
        {
            GPUIPaletteAssetCreationResult result = GPUIPaletteAssetFactory.CreatePaletteFolder(
                GPUIPaletteAssetFactory.DefaultPaletteRoot,
                newPaletteName,
                parent,
                seedTokenOverrides);

            RefreshPalettes();
            SelectPalette(result.Palette);
            Selection.activeObject = result.Palette;
            EditorGUIUtility.PingObject(result.Palette);
        }

        private void CreateSkinForSelectedPalette()
        {
            if (selectedPalette == null)
            {
                EditorUtility.DisplayDialog("GPUI Theme Studio", "Select or create a Palette before creating a Skin.", "OK");
                return;
            }

            GPUISkinAssetKind kind = (GPUISkinAssetKind)skinKindField.value;
            GPUISkinAssetCreationResult result = GPUISkinAssetFactory.CreateSkin(
                selectedPalette,
                kind,
                skinNameField.value,
                bindDefaultToggle.value);

            previewSkin = result.Skin;
            selectedSkinKey = null;
            inspectorTarget = GPUIThemeStudioInspectorTarget.Skin;
            if (previewSkinField != null)
            {
                previewSkinField.value = result.Skin;
            }

            selectedThemeStudioAsset = result.Skin;
            RefreshManagedAssets();
            Selection.activeObject = result.Skin;
            EditorGUIUtility.PingObject(result.Skin);
            UpdateSelectionCommandState();
            RebuildInspectorPane();
            RebuildDiagnosticsPane();
            RenderSkinPreview();
        }

        private void CreateSkinKeyForAuthoredSkin()
        {
            if (selectedPalette == null)
            {
                EditorUtility.DisplayDialog("GPUI Theme Studio", "Select or create a Palette before creating a Skin Key.", "OK");
                return;
            }

            GPUISkin authoredSkin = authoredSkinField.value as GPUISkin;
            GPUISkinKey key = GPUISkinKeyAssetFactory.CreateSkinKey(
                selectedPalette,
                skinKeyNameField.value,
                authoredSkin != null ? authoredSkin.GetType().Name : string.Empty);

            if (authoredSkin != null)
            {
                GPUISkinKeyAssetFactory.AssignSkinKey(authoredSkin, key);
            }

            replacementKeyField.value = key;
            selectedSkinKey = key;
            selectedThemeStudioAsset = key;
            inspectorTarget = GPUIThemeStudioInspectorTarget.SkinKey;
            inspectorTargetField?.SetValueWithoutNotify(inspectorTarget);
            RefreshManagedAssets();
            Selection.activeObject = key;
            EditorGUIUtility.PingObject(key);
            UpdateSelectionCommandState();
            RebuildInspectorPane();
            RebuildDiagnosticsPane();
        }

        private void BindReplacementForSelectedPalette()
        {
            if (selectedPalette == null)
            {
                EditorUtility.DisplayDialog("GPUI Theme Studio", "Select or create a Palette before binding a replacement.", "OK");
                return;
            }

            GPUISkinKey key = replacementKeyField.value as GPUISkinKey;
            GPUISkin replacement = replacementSkinField.value as GPUISkin;
            if (key == null)
            {
                EditorUtility.DisplayDialog("GPUI Theme Studio", "Choose a Skin Key before binding a replacement.", "OK");
                return;
            }

            GPUISkinKeyAssetFactory.SetReplacementBinding(selectedPalette, key, replacement);
            RebuildInspectorPane();
            RebuildDiagnosticsPane();
        }

        private void CreateVariantForSelectedPalette()
        {
            if (selectedPalette == null)
            {
                EditorUtility.DisplayDialog("GPUI Theme Studio", "Select or create a Palette before creating a Skin Variant.", "OK");
                return;
            }

            GPUISkin authoredSkin = authoredSkinField.value as GPUISkin;
            if (authoredSkin == null)
            {
                EditorUtility.DisplayDialog("GPUI Theme Studio", "Choose an authored Skin before creating a variant.", "OK");
                return;
            }

            GPUISkinKey key = replacementKeyField.value as GPUISkinKey;
            GPUISkinAssetCreationResult result = GPUISkinKeyAssetFactory.CreateSkinVariant(
                selectedPalette,
                authoredSkin,
                variantNameField.value,
                key,
                bindReplacementToggle.value);

            previewSkin = result.Skin;
            selectedSkinKey = null;
            inspectorTarget = GPUIThemeStudioInspectorTarget.Skin;
            replacementSkinField.value = result.Skin;
            if (previewSkinField != null)
            {
                previewSkinField.value = result.Skin;
            }

            selectedThemeStudioAsset = result.Skin;
            RefreshManagedAssets();
            Selection.activeObject = result.Skin;
            EditorGUIUtility.PingObject(result.Skin);
            UpdateSelectionCommandState();
            RebuildInspectorPane();
            RebuildDiagnosticsPane();
            RenderSkinPreview();
        }

        private void ImportCssVariablesForSelectedPalette()
        {
            if (!TryReadCssImportSource(out string css))
                return;

            GPUICssImportReport report = GPUICssImporter.ImportVariables(
                selectedPalette,
                css,
                AssetDatabase.GetAssetPath(cssImportSource));

            FinishCssImport("Token import", report);
        }

        private void ImportCssLayoutsForSelectedPalette()
        {
            if (!TryReadCssImportSource(out string css))
                return;

            GPUICssImportReport report = GPUICssImporter.ImportLayoutPresets(
                selectedPalette,
                css,
                AssetDatabase.GetAssetPath(cssImportSource));

            FinishCssImport("Layout import", report);
        }

        private void ImportCssSkinForSelectedPalette()
        {
            if (!TryReadCssImportSource(out string css))
                return;

            GPUISkinKey key = cssImportSkinKeyField != null ? cssImportSkinKeyField.value as GPUISkinKey : null;
            GPUICssImportReport report = GPUICssImporter.ImportSelectorSkins(
                selectedPalette,
                css,
                new[]
                {
                    new GPUICssSelectorSkinMapping(
                        cssImportSelector,
                        cssImportSkinKind,
                        cssImportSkinName,
                        cssImportBindDefault,
                        key,
                        cssImportBindReplacement)
                },
                AssetDatabase.GetAssetPath(cssImportSource));

            if (report.Entries.Count > 0 && !string.IsNullOrEmpty(report.Entries[0].AffectedAsset))
            {
                previewSkin = AssetDatabase.LoadAssetAtPath<GPUISkin>(report.Entries[0].AffectedAsset);
                selectedThemeStudioAsset = previewSkin;
                selectedSkinKey = null;
                inspectorTarget = GPUIThemeStudioInspectorTarget.Skin;
            }

            FinishCssImport("Skin import", report);
        }

        private bool TryReadCssImportSource(out string css)
        {
            css = string.Empty;
            if (selectedPalette == null)
            {
                EditorUtility.DisplayDialog("GPUI Theme Studio", "Select or create a Palette before importing CSS.", "OK");
                return false;
            }

            if (cssImportSource == null)
            {
                EditorUtility.DisplayDialog("GPUI Theme Studio", "Assign a CSS TextAsset before importing.", "OK");
                return false;
            }

            css = cssImportSource.text;
            return !string.IsNullOrWhiteSpace(css);
        }

        private void FinishCssImport(string label, GPUICssImportReport report)
        {
            if (cssImportReportLabel != null)
            {
                cssImportReportLabel.text = $"{label}: {report.MappedCount} mapped, {report.UnmappedCount} unmapped, {report.UnsupportedCount} unsupported.";
                for (int i = 0; i < report.Entries.Count && i < 4; i++)
                {
                    GPUICssImportEntry entry = report.Entries[i];
                    string asset = string.IsNullOrEmpty(entry.AffectedAsset) ? string.Empty : $" -> {entry.AffectedAsset}";
                    cssImportReportLabel.text += $"\n{entry.Status}: {entry.Name}{asset}";
                }
            }

            RefreshManagedAssets();
            RebuildPreviewPane();
            RebuildInspectorPane();
            RebuildDiagnosticsPane();
            UpdateSelectionCommandState();
            RenderSkinPreview();
        }

        private void RefreshPalettes()
        {
            palettes.Clear();
            string[] guids = AssetDatabase.FindAssets("t:GPUIPalette");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GPUIPalette palette = AssetDatabase.LoadAssetAtPath<GPUIPalette>(path);
                if (palette != null)
                {
                    palettes.Add(palette);
                }
            }

            palettes.Sort((left, right) => string.Compare(left.name, right.name, System.StringComparison.Ordinal));
            paletteList?.Rebuild();
        }

        private void SelectPalette(GPUIPalette palette)
        {
            selectedPalette = palette;
            paletteField?.SetValueWithoutNotify(palette);

            if (paletteList != null)
            {
                int index = palettes.IndexOf(palette);
                paletteList.SetSelectionWithoutNotify(index >= 0 ? new[] { index } : System.Array.Empty<int>());
            }

            if (palette != null)
            {
                selectedSkinKey = null;
                selectedThemeStudioAsset = palette;
                inspectorTarget = GPUIThemeStudioInspectorTarget.Palette;
                inspectorTargetField?.SetValueWithoutNotify(inspectorTarget);
            }
            else
            {
                selectedSkinKey = null;
                selectedThemeStudioAsset = null;
                inspectorTarget = GPUIThemeStudioInspectorTarget.Palette;
                inspectorTargetField?.SetValueWithoutNotify(inspectorTarget);
            }

            RebuildPreviewPane();
            RebuildInspectorPane();
            RebuildDiagnosticsPane();
            RefreshManagedAssets();
            UpdateSelectionCommandState();
        }

        private void RefreshManagedAssets()
        {
            allManagedSkins.Clear();
            allManagedSkinKeys.Clear();
            managedSkins.Clear();
            managedSkinKeys.Clear();

            GPUIThemeStudioAssetIndex index = GPUIThemeStudioAssetIndex.Build(selectedPalette);
            allManagedSkins.AddRange(index.Skins);
            allManagedSkinKeys.AddRange(index.SkinKeys);

            ApplyManagedAssetFilters();
        }

        private void ApplyManagedAssetFilters()
        {
            managedSkins.Clear();
            managedSkinKeys.Clear();

            GPUIThemeStudioAssetIndex index = new GPUIThemeStudioAssetIndex(
                selectedPalette,
                string.Empty,
                string.Empty,
                allManagedSkins,
                allManagedSkinKeys);
            managedSkins.AddRange(index.FilterSkins(skinSearchField != null ? skinSearchField.value : string.Empty));
            managedSkinKeys.AddRange(index.FilterSkinKeys(skinKeySearchField != null ? skinKeySearchField.value : string.Empty));

            skinList?.Rebuild();
            skinKeyList?.Rebuild();
        }

        private void SelectManagedSkin(GPUISkin skin)
        {
            if (skin == null)
            {
                return;
            }

            previewSkin = skin;
            selectedSkinKey = null;
            selectedThemeStudioAsset = skin;
            inspectorTarget = GPUIThemeStudioInspectorTarget.Skin;
            authoredSkinField?.SetValueWithoutNotify(skin);
            replacementSkinField?.SetValueWithoutNotify(skin);
            previewSkinField?.SetValueWithoutNotify(skin);
            inspectorTargetField?.SetValueWithoutNotify(inspectorTarget);
            Selection.activeObject = skin;
            UpdateSelectionCommandState();
            RebuildInspectorPane();
            RenderSkinPreview();
        }

        private void SelectManagedSkinKey(GPUISkinKey key)
        {
            if (key == null)
            {
                return;
            }

            selectedSkinKey = key;
            selectedThemeStudioAsset = key;
            inspectorTarget = GPUIThemeStudioInspectorTarget.SkinKey;
            replacementKeyField?.SetValueWithoutNotify(key);
            inspectorTargetField?.SetValueWithoutNotify(inspectorTarget);
            Selection.activeObject = key;
            EditorGUIUtility.PingObject(key);
            UpdateSelectionCommandState();
            RebuildInspectorPane();
        }

        private void UseCurrentSceneSelection()
        {
            SelectSceneObject(Selection.activeObject);
        }

        private void SelectSceneObject(Object target)
        {
            selectedSceneObject = ResolveSceneInspectable(target);
            sceneObjectField?.SetValueWithoutNotify(selectedSceneObject);
            if (selectedSceneObject != null)
            {
                selectedThemeStudioAsset = selectedSceneObject;
                inspectorTarget = GPUIThemeStudioInspectorTarget.SceneObject;
                inspectorTargetField?.SetValueWithoutNotify(inspectorTarget);
            }

            UpdateSelectionCommandState();
            RebuildInspectorPane();
        }

        private void RefreshSelectedSceneElement()
        {
            if (selectedSceneObject is IGPUIElement element)
            {
                element.RefreshAppearance(selectedPalette);
            }
        }

        private void RebuildPreviewPane()
        {
            previewPane.Clear();
            previewSkinField?.SetValueWithoutNotify(previewSkin);
            previewSkinField?.SetEnabled(selectedPalette != null);
            previewStateField?.SetValueWithoutNotify(previewState);
            previewStateField?.SetEnabled(selectedPalette != null);
            previewSizeField?.SetValueWithoutNotify(previewSize);
            previewSizeField?.SetEnabled(selectedPalette != null);
            renderPreviewButton?.SetEnabled(selectedPalette != null);

            if (selectedPalette == null)
            {
                previewPane.Add(new Label("Select or create a Palette to inspect token coverage."));
                return;
            }

            previewPane.Add(new Label(selectedPalette.name));
            previewPane.Add(BuildTokenSummary("Colors", selectedPalette.Colors != null ? selectedPalette.Colors.Colors.Count : 0));
            previewPane.Add(BuildTokenSummary("Values", selectedPalette.Values != null ? selectedPalette.Values.Values.Count : 0));
            previewPane.Add(BuildTokenSummary("Shadows", selectedPalette.Shadows != null ? selectedPalette.Shadows.Shadows.Count : 0));
            previewPane.Add(BuildTokenSummary("Typography", selectedPalette.Typography != null ? selectedPalette.Typography.Typography.Count : 0));
            previewPane.Add(BuildTokenSummary("Cursors", selectedPalette.Cursor != null ? selectedPalette.Cursor.Cursors.Count : 0));

            if (selectedPalette.Colors != null)
            {
                previewPane.Add(BuildColorSwatches(selectedPalette.Colors));
            }

            Vector2Int size = ResolvePreviewSize(previewSize);
            previewPane.Add(BuildTokenSummary("Preview Size", $"{size.x} x {size.y}"));

            previewImage = new UnityEngine.UIElements.Image
            {
                scaleMode = ScaleMode.ScaleToFit
            };
            previewImage.style.height = Mathf.Clamp(320f * size.y / Mathf.Max(1, size.x), 140f, 300f);
            previewImage.style.marginTop = 8f;
            previewPane.Add(previewImage);
        }

        private VisualElement BuildTokenSummary(string label, int count)
        {
            return BuildTokenSummary(label, count.ToString());
        }

        private VisualElement BuildTokenSummary(string label, string value)
        {
            Label summary = new Label($"{label}: {value}");
            summary.style.marginTop = 3f;
            return summary;
        }

        private VisualElement BuildColorSwatches(GPUIColorTokens colors)
        {
            VisualElement swatches = new VisualElement();
            swatches.style.flexDirection = FlexDirection.Row;
            swatches.style.flexWrap = Wrap.Wrap;
            swatches.style.marginTop = 8f;

            foreach (GPUIColorTokenEntry entry in colors.Colors)
            {
                VisualElement swatch = new VisualElement
                {
                    tooltip = entry.Token.ToString()
                };
                swatch.style.width = 22f;
                swatch.style.height = 22f;
                swatch.style.marginRight = 4f;
                swatch.style.marginBottom = 4f;
                swatch.style.backgroundColor = entry.Value;
                swatch.style.opacity = entry.Override ? 1f : 0.35f;
                swatches.Add(swatch);
            }

            return swatches;
        }

        private void RebuildInspectorPane()
        {
            skinEditActionsPane.Clear();
            inspectorHostPane.Clear();
            inspectorTargetField?.SetValueWithoutNotify(inspectorTarget);

            if (inspectorTarget == GPUIThemeStudioInspectorTarget.Skin && previewSkin != null)
            {
                skinEditActionsPane.Add(BuildSkinEditingActions());
            }
            else if (inspectorTarget == GPUIThemeStudioInspectorTarget.Palette && selectedPalette != null)
            {
                skinEditActionsPane.Add(BuildPaletteEditingActions());
            }

            Object target = GetInspectorTarget();
            if (target == null)
            {
                inspectorHostPane.Add(new Label("No inspectable asset selected."));
                return;
            }

            InspectorElement inspector = new InspectorElement(new SerializedObject(target));
            inspector.style.flexGrow = 1f;
            inspectorHostPane.Add(inspector);
        }

        private VisualElement BuildSkinEditingActions()
        {
            VisualElement actions = new VisualElement();
            actions.style.flexDirection = FlexDirection.Row;
            actions.style.flexWrap = Wrap.Wrap;
            actions.style.marginTop = 6f;
            actions.style.marginBottom = 6f;

            skinEditTabField = new EnumField("Edit", skinEditTab);
            skinEditTabField.style.width = 150f;
            skinEditTabField.RegisterValueChangedCallback(evt =>
            {
                skinEditTab = (GPUIThemeStudioSkinEditTab)evt.newValue;
                RebuildInspectorPane();
            });
            actions.Add(skinEditTabField);

            if (skinEditTab == GPUIThemeStudioSkinEditTab.Preset)
            {
                BuildSkinPresetActions(actions);
            }
            else if (skinEditTab == GPUIThemeStudioSkinEditTab.SurfaceTokens)
            {
                BuildSkinSurfaceTokenActions(actions);
            }
            else if (skinEditTab == GPUIThemeStudioSkinEditTab.SelectableStates)
            {
                BuildSelectableStateActions(actions);
            }

            return actions;
        }

        private void BuildSkinPresetActions(VisualElement actions)
        {
            Button resetButton = new Button(ResetPreviewSkinPreset)
            {
                text = "Reset Preset"
            };
            actions.Add(resetButton);

            Button copyNormalButton = new Button(CopyPreviewSkinNormalState)
            {
                text = "Copy Normal"
            };
            copyNormalButton.SetEnabled(previewSkin is GPUISelectableSkin);
            copyNormalButton.style.marginLeft = 4f;
            actions.Add(copyNormalButton);
        }

        private void BuildSkinSurfaceTokenActions(VisualElement actions)
        {
            if (previewSkin is GPUISurfaceSkin)
            {
                surfaceFillTokenField = new EnumField("Surface", GPUIColorToken.SurfaceRaised);
                surfaceFillTokenField.style.width = 150f;
                surfaceFillTokenField.style.marginLeft = 4f;
                actions.Add(surfaceFillTokenField);

                surfaceDetailTokenField = new EnumField("Text", GPUIColorToken.TextPrimary);
                surfaceDetailTokenField.style.width = 150f;
                surfaceDetailTokenField.style.marginLeft = 4f;
                actions.Add(surfaceDetailTokenField);

                Button applySurfaceTokensButton = new Button(ApplyPreviewSkinSurfaceTokens)
                {
                    text = "Apply Surface"
                };
                applySurfaceTokensButton.style.marginLeft = 4f;
                actions.Add(applySurfaceTokensButton);
            }
            else
            {
                actions.Add(new Label("Selected Skin has no surface appearance."));
            }
        }

        private void BuildSelectableStateActions(VisualElement actions)
        {
            if (previewSkin is GPUISelectableSkin)
            {
                copyStateSourceField = new EnumField("From", GPUIThemeStudioPreviewState.Normal);
                copyStateSourceField.style.width = 118f;
                copyStateSourceField.style.marginLeft = 4f;
                actions.Add(copyStateSourceField);

                copyStateTargetField = new EnumField("To", previewState);
                copyStateTargetField.style.width = 118f;
                copyStateTargetField.style.marginLeft = 4f;
                actions.Add(copyStateTargetField);

                Button copyStateButton = new Button(CopyPreviewSkinState)
                {
                    text = "Copy State"
                };
                copyStateButton.style.marginLeft = 4f;
                actions.Add(copyStateButton);

                stateTokenTargetField = new EnumField("State", previewState);
                stateTokenTargetField.style.width = 118f;
                stateTokenTargetField.style.marginTop = 4f;
                actions.Add(stateTokenTargetField);

                stateFillTokenField = new EnumField("Fill", GPUIColorToken.SurfaceRaised);
                stateFillTokenField.style.width = 150f;
                stateFillTokenField.style.marginLeft = 4f;
                stateFillTokenField.style.marginTop = 4f;
                actions.Add(stateFillTokenField);

                stateDetailTokenField = new EnumField("Text", GPUIColorToken.TextPrimary);
                stateDetailTokenField.style.width = 150f;
                stateDetailTokenField.style.marginLeft = 4f;
                stateDetailTokenField.style.marginTop = 4f;
                actions.Add(stateDetailTokenField);

                Button applyTokensButton = new Button(ApplyPreviewSkinStateTokens)
                {
                    text = "Apply Tokens"
                };
                applyTokensButton.style.marginLeft = 4f;
                applyTokensButton.style.marginTop = 4f;
                actions.Add(applyTokensButton);
            }
            else
            {
                actions.Add(new Label("Selected Skin has no selectable states."));
            }
        }

        private VisualElement BuildPaletteEditingActions()
        {
            VisualElement actions = new VisualElement();
            actions.style.flexDirection = FlexDirection.Row;
            actions.style.flexWrap = Wrap.Wrap;
            actions.style.marginTop = 6f;
            actions.style.marginBottom = 6f;

            paletteColorTokenField = new EnumField("Color", GPUIColorToken.Primary);
            paletteColorTokenField.style.width = 150f;
            actions.Add(paletteColorTokenField);

            paletteColorValueField = new ColorField("Value")
            {
                value = Color.white
            };
            paletteColorValueField.style.width = 150f;
            paletteColorValueField.style.marginLeft = 4f;
            actions.Add(paletteColorValueField);

            paletteColorOverrideToggle = new Toggle("Override")
            {
                value = true
            };
            paletteColorOverrideToggle.style.marginLeft = 4f;
            actions.Add(paletteColorOverrideToggle);

            Button applyButton = new Button(ApplyPaletteColorToken)
            {
                text = "Apply Color"
            };
            applyButton.style.marginLeft = 4f;
            actions.Add(applyButton);

            return actions;
        }

        private void ResetPreviewSkinPreset()
        {
            if (GPUISkinEditingTools.ResetToStarterPreset(previewSkin))
            {
                RebuildInspectorPane();
                RenderSkinPreview();
            }
        }

        private void CopyPreviewSkinState()
        {
            GPUIThemeStudioPreviewState source = copyStateSourceField != null
                ? (GPUIThemeStudioPreviewState)copyStateSourceField.value
                : GPUIThemeStudioPreviewState.Normal;
            GPUIThemeStudioPreviewState target = copyStateTargetField != null
                ? (GPUIThemeStudioPreviewState)copyStateTargetField.value
                : previewState;

            if (GPUISkinEditingTools.CopySelectableState(previewSkin as GPUISelectableSkin, source, target))
            {
                previewState = target;
                previewStateField?.SetValueWithoutNotify(previewState);
                RebuildInspectorPane();
                RenderSkinPreview();
            }
        }

        private void ApplyPaletteColorToken()
        {
            GPUIColorToken token = paletteColorTokenField != null
                ? (GPUIColorToken)paletteColorTokenField.value
                : GPUIColorToken.Primary;
            Color value = paletteColorValueField != null ? paletteColorValueField.value : Color.white;
            bool enabled = paletteColorOverrideToggle == null || paletteColorOverrideToggle.value;

            if (GPUIPaletteEditingTools.ApplyColorToken(selectedPalette, token, value, enabled))
            {
                RebuildPreviewPane();
                RebuildDiagnosticsPane();
            }
        }

        private void ApplyPreviewSkinSurfaceTokens()
        {
            GPUIColorToken fill = surfaceFillTokenField != null
                ? (GPUIColorToken)surfaceFillTokenField.value
                : GPUIColorToken.SurfaceRaised;
            GPUIColorToken detail = surfaceDetailTokenField != null
                ? (GPUIColorToken)surfaceDetailTokenField.value
                : GPUIColorToken.TextPrimary;

            if (GPUISkinEditingTools.ApplySurfaceColorTokens(previewSkin as GPUISurfaceSkin, fill, detail))
            {
                RebuildInspectorPane();
                RenderSkinPreview();
            }
        }

        private void ApplyPreviewSkinStateTokens()
        {
            GPUIThemeStudioPreviewState state = stateTokenTargetField != null
                ? (GPUIThemeStudioPreviewState)stateTokenTargetField.value
                : previewState;
            GPUIColorToken fill = stateFillTokenField != null
                ? (GPUIColorToken)stateFillTokenField.value
                : GPUIColorToken.SurfaceRaised;
            GPUIColorToken detail = stateDetailTokenField != null
                ? (GPUIColorToken)stateDetailTokenField.value
                : GPUIColorToken.TextPrimary;

            if (GPUISkinEditingTools.ApplySelectableStateColorTokens(previewSkin as GPUISelectableSkin, state, fill, detail))
            {
                previewState = state;
                previewStateField?.SetValueWithoutNotify(previewState);
                RebuildInspectorPane();
                RenderSkinPreview();
            }
        }

        private void CopyPreviewSkinNormalState()
        {
            if (GPUISkinEditingTools.CopyNormalStateToAll(previewSkin as GPUISelectableSkin))
            {
                RebuildInspectorPane();
                RenderSkinPreview();
            }
        }

        private void RebuildDiagnosticsPane()
        {
            diagnosticsPane.Clear();

            Label title = new Label("Diagnostics");
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            diagnosticsPane.Add(title);

            foreach (GPUIPaletteDiagnostic diagnostic in GPUIPaletteDiagnostics.Analyze(selectedPalette))
            {
                Label row = new Label($"{diagnostic.Severity}: {diagnostic.Message}");
                row.style.whiteSpace = WhiteSpace.Normal;
                row.style.marginTop = 2f;
                diagnosticsPane.Add(row);
            }
        }

        private void RenderSkinPreview()
        {
            if (selectedPalette == null || previewImage == null)
            {
                return;
            }

            DestroyPreviewTexture();

            using (GPUIThemeStudioPreviewRenderer renderer = new GPUIThemeStudioPreviewRenderer())
            {
                previewTexture = renderer.RenderSkin(selectedPalette, previewSkin, previewState, ResolvePreviewSize(previewSize));
            }

            previewImage.image = previewTexture;
        }

        private static Vector2Int ResolvePreviewSize(GPUIThemeStudioPreviewSize size)
        {
            switch (size)
            {
                case GPUIThemeStudioPreviewSize.PhonePortrait:
                    return new Vector2Int(390, 844);
                case GPUIThemeStudioPreviewSize.PhoneLandscape:
                    return new Vector2Int(844, 390);
                case GPUIThemeStudioPreviewSize.Tablet:
                    return new Vector2Int(820, 1180);
                case GPUIThemeStudioPreviewSize.Wide:
                    return new Vector2Int(1600, 900);
                default:
                    return new Vector2Int(1280, 720);
            }
        }

        private Object GetInspectorTarget()
        {
            switch (inspectorTarget)
            {
                case GPUIThemeStudioInspectorTarget.Skin:
                    return previewSkin;
                case GPUIThemeStudioInspectorTarget.SkinKey:
                    return selectedSkinKey;
                case GPUIThemeStudioInspectorTarget.SceneObject:
                    return selectedSceneObject;
                default:
                    return selectedPalette;
            }
        }

        private static Object ResolveSceneInspectable(Object target)
        {
            if (target == null)
            {
                return null;
            }

            if (target is IGPUIElement || target is IGPUIBackHandler)
            {
                return target;
            }

            GameObject gameObject = null;
            if (target is GameObject selectedGameObject)
            {
                gameObject = selectedGameObject;
            }
            else if (target is Component component)
            {
                gameObject = component.gameObject;
            }

            if (gameObject == null)
            {
                return target;
            }

            MonoBehaviour[] behaviours = gameObject.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IGPUIElement)
                {
                    return behaviours[i];
                }
            }

            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IGPUIBackHandler)
                {
                    return behaviours[i];
                }
            }

            return target;
        }

        private Object GetSelectedThemeStudioAsset()
        {
            return selectedThemeStudioAsset;
        }

        private void PingSelectedAsset()
        {
            Object asset = GetSelectedThemeStudioAsset();
            if (asset != null)
            {
                EditorGUIUtility.PingObject(asset);
            }
        }

        private void RevealSelectedAsset()
        {
            Object asset = GetSelectedThemeStudioAsset();
            if (asset != null)
            {
                Selection.activeObject = asset;
                EditorGUIUtility.PingObject(asset);
            }
        }

        private void UpdateSelectionCommandState()
        {
            bool hasSelection = GetSelectedThemeStudioAsset() != null;
            createChildPaletteButton?.SetEnabled(selectedPalette != null);
            pingSelectedButton?.SetEnabled(hasSelection);
            revealSelectedButton?.SetEnabled(hasSelection);
        }

        private void DestroyPreviewTexture()
        {
            if (previewTexture != null)
            {
                DestroyImmediate(previewTexture);
                previewTexture = null;
            }
        }

        private static StyleSheet LoadStyleSheet()
        {
            string[] guids = AssetDatabase.FindAssets(StyleSheetName + " t:StyleSheet");
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (path.EndsWith("Editor/ThemeStudio/GPUIThemeStudioWindow.uss", System.StringComparison.Ordinal))
                {
                    return AssetDatabase.LoadAssetAtPath<StyleSheet>(path);
                }
            }

            return null;
        }

        private static VisualTreeAsset LoadLayout()
        {
            string[] guids = AssetDatabase.FindAssets(LayoutName + " t:VisualTreeAsset");
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (path.EndsWith("Editor/ThemeStudio/GPUIThemeStudioWindow.uxml", System.StringComparison.Ordinal))
                {
                    return AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(path);
                }
            }

            return null;
        }
    }

    public enum GPUIThemeStudioInspectorTarget
    {
        Palette,
        Skin,
        SkinKey,
        SceneObject
    }

    public enum GPUIThemeStudioSkinEditTab
    {
        Preset,
        SurfaceTokens,
        SelectableStates
    }
}
