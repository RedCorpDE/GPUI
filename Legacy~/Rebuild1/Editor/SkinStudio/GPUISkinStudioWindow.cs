using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;
using UIToolkitButton = UnityEngine.UIElements.Button;
using UIToolkitImage = UnityEngine.UIElements.Image;
using UIToolkitSlider = UnityEngine.UIElements.Slider;
using UIToolkitToggle = UnityEngine.UIElements.Toggle;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUISkinStudioWindow : EditorWindow
    {
        private const string StyleSheetName = "SkinStudioWindow";
        private const string LayoutName = "SkinStudioWindow";

        private GPUISkinStudioAssetIndex index;
        private GPUISkinStudioTreeModel treeModel;
        private TreeView treeView;
        private VisualElement detailsPane;
        private GPUISkinPreviewElement previewElement;
        private EnumField createKindField;
        private TextField paletteFolderField;
        private ObjectField parentSkinField;
        private Object selectedAsset;
        private GPUISkinStudioNode selection;
        private string search = string.Empty;
        private string paletteFolder = "Assets/GPUI/Palettes/NewPalette";
        private GPUIComponentSkin parentSkin;
        private GPUISkinStudioAssetKind createKind = GPUISkinStudioAssetKind.ComponentSkin;
        private GPUIState previewState = GPUIState.Normal;
        private bool previewBackground = true;
        private float previewScale = 1f;
        private UnityEditor.Editor assetEditor;

        private UIToolkitButton createSkinButton;
        private UIToolkitButton duplicateButton;
        private UIToolkitButton deleteButton;
        private UIToolkitButton pingButton;
        private UIToolkitButton revealButton;
        private UIToolkitButton createSkinFooterButton;
        private UIToolkitButton createDerivedFooterButton;
        private UIToolkitButton createPaletteFooterButton;
        private Label createFolderLabel;

        [MenuItem("Tools/GPUI/Skin Studio")]
        public static void Open()
        {
            GetWindow<GPUISkinStudioWindow>("GPUI Skin Studio");
        }

        private void OnEnable()
        {
            RefreshIndex();
        }

        private void OnDisable()
        {
            DestroyImmediate(assetEditor);
            assetEditor = null;
        }

        public void CreateGUI()
        {
            rootVisualElement.Clear();
            StyleSheet styleSheet = LoadStyleSheet();
            if (styleSheet != null)
                rootVisualElement.styleSheets.Add(styleSheet);

            VisualTreeAsset layout = LoadLayout();
            if (layout == null)
            {
                rootVisualElement.Add(new HelpBox("Missing Editor/SkinStudio/SkinStudioWindow.uxml. Skin Studio is UXML-owned so designers can edit the layout in UI Builder.", HelpBoxMessageType.Error));
                return;
            }

            layout.CloneTree(rootVisualElement);
            BindUxmlLayout();

            RefreshTree(selectedAsset);
            RebuildDetails();
            RefreshPreview();
            UpdateCommandState();
        }

        private void BindUxmlLayout()
        {
            BindToolbarButton("refresh-button", Refresh);
            BindToolbarButton("create-palette-button", CreatePalette);
            createSkinButton = BindToolbarButton("create-skin-button", CreateSkin);
            duplicateButton = BindToolbarButton("duplicate-button", DuplicateSelected);
            deleteButton = BindToolbarButton("delete-button", DeleteSelected);
            pingButton = BindToolbarButton("ping-button", () => EditorGUIUtility.PingObject(selectedAsset));
            revealButton = BindToolbarButton("reveal-button", () => Selection.activeObject = selectedAsset);

            paletteFolderField = rootVisualElement.Q<TextField>("palette-folder-field");
            if (paletteFolderField != null)
            {
                paletteFolderField.SetValueWithoutNotify(paletteFolder);
                paletteFolderField.RegisterValueChangedCallback(evt =>
                {
                    paletteFolder = evt.newValue;
                    UpdateCommandState();
                });
            }

            ToolbarSearchField searchField = rootVisualElement.Q<ToolbarSearchField>("search-field");
            BindSearchField(searchField);

            treeView = rootVisualElement.Q<TreeView>("skin-tree");
            ConfigureTreeView(treeView);

            detailsPane = rootVisualElement.Q<ScrollView>("details-pane");

            BindPreviewControls();
            BindCreationFooter();

            VisualElement previewContent = rootVisualElement.Q<VisualElement>("preview-content");
            if (previewContent != null)
            {
                previewElement = new GPUISkinPreviewElement();
                previewContent.Add(previewElement);
            }
        }

        private UIToolkitButton BindToolbarButton(string elementName, System.Action action)
        {
            UIToolkitButton button = rootVisualElement.Q<UIToolkitButton>(elementName);
            if (button != null)
                button.clicked += action;
            return button;
        }

        private void BindCreationFooter()
        {
            createKindField = rootVisualElement.Q<EnumField>("create-kind-field");
            if (createKindField != null)
            {
                createKindField.Init(createKind);
                createKindField.SetValueWithoutNotify(createKind);
                createKindField.RegisterValueChangedCallback(evt =>
                {
                    createKind = (GPUISkinStudioAssetKind)evt.newValue;
                    UpdateCommandState();
                });
            }

            parentSkinField = rootVisualElement.Q<ObjectField>("parent-skin-field");
            if (parentSkinField != null)
            {
                parentSkinField.objectType = typeof(GPUIComponentSkin);
                parentSkinField.allowSceneObjects = false;
                parentSkinField.SetValueWithoutNotify(parentSkin);
                parentSkinField.RegisterValueChangedCallback(evt => parentSkin = evt.newValue as GPUIComponentSkin);
            }

            createFolderLabel = rootVisualElement.Q<Label>("create-folder-label");
            createSkinFooterButton = rootVisualElement.Q<UIToolkitButton>("create-skin-footer-button");
            if (createSkinFooterButton != null)
                createSkinFooterButton.clicked += CreateSkin;

            createDerivedFooterButton = rootVisualElement.Q<UIToolkitButton>("create-derived-footer-button");
            if (createDerivedFooterButton != null)
            {
                createDerivedFooterButton.clicked += () =>
                {
                    if (!(selectedAsset is GPUIComponentSkin selectedSkin))
                        return;

                    parentSkin = selectedSkin;
                    parentSkinField?.SetValueWithoutNotify(parentSkin);
                    CreateSkin();
                };
            }

            createPaletteFooterButton = rootVisualElement.Q<UIToolkitButton>("create-palette-footer-button");
            if (createPaletteFooterButton != null)
                createPaletteFooterButton.clicked += CreatePalette;
        }

        private void BindSearchField(ToolbarSearchField searchField)
        {
            if (searchField == null)
                return;

            searchField.SetValueWithoutNotify(search);
            searchField.RegisterValueChangedCallback(evt =>
            {
                search = evt.newValue;
                RefreshTree(selectedAsset);
            });
        }

        private void ConfigureTreeView(TreeView view)
        {
            if (view == null)
                return;

            view.selectionType = SelectionType.Single;
            view.virtualizationMethod = CollectionVirtualizationMethod.FixedHeight;
            view.fixedItemHeight = 22f;
            view.makeItem = MakeTreeItem;
            view.bindItem = BindTreeItem;
            view.style.flexGrow = 1f;
            view.selectionChanged -= OnTreeSelectionChanged;
            view.selectionChanged += OnTreeSelectionChanged;
        }

        private void BindPreviewControls()
        {
            EnumField stateField = rootVisualElement.Q<EnumField>("preview-state-field");
            if (stateField != null)
            {
                stateField.Init(previewState);
                stateField.SetValueWithoutNotify(previewState);
                stateField.RegisterValueChangedCallback(evt =>
                {
                    previewState = (GPUIState)evt.newValue;
                    RefreshPreview();
                });
            }

            UIToolkitToggle backgroundToggle = rootVisualElement.Q<UIToolkitToggle>("preview-background-toggle");
            if (backgroundToggle != null)
            {
                backgroundToggle.SetValueWithoutNotify(previewBackground);
                backgroundToggle.RegisterValueChangedCallback(evt =>
                {
                    previewBackground = evt.newValue;
                    RefreshPreview();
                });
            }

            UIToolkitSlider scaleSlider = rootVisualElement.Q<UIToolkitSlider>("preview-scale-slider");
            if (scaleSlider != null)
            {
                scaleSlider.lowValue = 0.5f;
                scaleSlider.highValue = 1.5f;
                scaleSlider.SetValueWithoutNotify(previewScale);
                scaleSlider.RegisterValueChangedCallback(evt =>
                {
                    previewScale = evt.newValue;
                    RefreshPreview();
                });
            }

            UIToolkitButton themeBoardButton = rootVisualElement.Q<UIToolkitButton>("theme-board-button");
            if (themeBoardButton != null)
                themeBoardButton.clicked += () => CreateThemeBoard(CurrentPalette());
        }

        private VisualElement MakeTreeItem()
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("gpui-tree-row");
            UIToolkitImage icon = new UIToolkitImage();
            icon.AddToClassList("gpui-tree-icon");
            icon.name = "icon";
            row.Add(icon);
            Label label = new Label();
            label.name = "label";
            row.Add(label);
            return row;
        }

        private void BindTreeItem(VisualElement element, int indexInTree)
        {
            GPUISkinStudioNode node = treeView.GetItemDataForIndex<GPUISkinStudioNode>(indexInTree);
            element.Q<Label>("label").text = node.DisplayName;
            UIToolkitImage icon = element.Q<UIToolkitImage>("icon");
            icon.image = IconFor(node);
        }

        private void OnTreeSelectionChanged(IEnumerable<object> selectedItems)
        {
            foreach (object item in selectedItems)
            {
                Select(item as GPUISkinStudioNode);
                return;
            }

            Select(null);
        }

        private void Select(GPUISkinStudioNode node)
        {
            selection = node;
            selectedAsset = node != null ? node.Asset : null;
            if (node != null && GPUISkinStudioAssetIndex.CanCreate(node.Kind))
                createKind = node.Kind;

            if (createKindField != null)
                createKindField.SetValueWithoutNotify(createKind);

            RebuildDetails();
            RefreshPreview();
            UpdateCommandState();
        }

        private void Refresh()
        {
            Object preserve = selectedAsset;
            RefreshIndex();
            RefreshTree(preserve);
            RebuildDetails();
            RefreshPreview();
        }

        private void RefreshIndex()
        {
            index = GPUISkinStudioAssetIndex.Build();
        }

        private void RefreshTree(Object selectAsset)
        {
            if (treeView == null)
                return;

            treeModel = GPUISkinStudioTreeModel.Build(index, search);
            treeView.SetRootItems(treeModel.RootItems);
            treeView.Rebuild();
            treeView.ExpandAll();

            GPUISkinStudioNode node = treeModel.FindAsset(selectAsset);
            if (node != null)
            {
                treeView.SetSelectionById(node.Id);
                Select(node);
            }
            else
            {
                Select(null);
            }
        }

        private void RebuildDetails()
        {
            if (detailsPane == null)
                return;

            detailsPane.Clear();
            DestroyImmediate(assetEditor);
            assetEditor = null;

            if (selection == null && selectedAsset == null)
            {
                DrawEmptyState(detailsPane);
                return;
            }

            if (selection != null && selection.IsGroup)
            {
                DrawGroupDetails(detailsPane, selection);
                return;
            }

            if (selectedAsset is GPUISkinPalette palette)
            {
                DrawPaletteDetails(detailsPane, palette);
                return;
            }

            if (selectedAsset != null)
            {
                DrawAssetDetails(detailsPane, selectedAsset);
                return;
            }

            DrawEmptyState(detailsPane);
        }

        private void DrawEmptyState(VisualElement parent)
        {
            parent.Add(Title("GPUI Skin Studio"));
            parent.Add(new HelpBox("Create or select a palette. Palettes own GPUI skins in their folder and subfolders.", HelpBoxMessageType.Info));
        }

        private void DrawGroupDetails(VisualElement parent, GPUISkinStudioNode node)
        {
            parent.Add(Title(GPUISkinStudioAssetIndex.GetGroupName(node.Kind)));
            parent.Add(Muted("Folder: " + node.Folder));
        }

        private void DrawPaletteDetails(VisualElement parent, GPUISkinPalette palette)
        {
            parent.Add(Title(palette.name));
            ObjectField paletteField = ReadOnlyObjectField("Palette", palette, typeof(GPUISkinPalette));
            parent.Add(paletteField);

            parent.Add(Title("Palette Assets"));
            parent.Add(ReadOnlyObjectField("Colors", palette.colors, typeof(GPUIColorTokenSet)));
            parent.Add(ReadOnlyObjectField("Typography", palette.typography, typeof(GPUITypographySet)));
            parent.Add(ReadOnlyObjectField("Default Shape", palette.defaultShape, typeof(GPUIShapeStyle)));
            parent.Add(ReadOnlyObjectField("Default Text", palette.defaultText, typeof(GPUITextSkin)));
            parent.Add(ReadOnlyObjectField("Default Button", palette.defaultButton, typeof(GPUIButtonSkin)));
            parent.Add(ReadOnlyObjectField("Default Input", palette.defaultInput, typeof(GPUIInputSkin)));
            parent.Add(ReadOnlyObjectField("Default Window", palette.defaultWindow, typeof(GPUIWindowSkin)));

            VisualElement actions = Row();
            actions.Add(new UIToolkitButton(() => ApplyPaletteToSelection(palette)) { text = "Apply Palette To Selection" });
            actions.Add(new UIToolkitButton(() => CreateThemeBoard(palette)) { text = "Open Scene Theme Board" });
            parent.Add(actions);
        }

        private void DrawAssetDetails(VisualElement parent, Object asset)
        {
            parent.Add(Title(asset.name));
            assetEditor = UnityEditor.Editor.CreateEditor(asset);
            InspectorElement inspector = new InspectorElement(assetEditor);
            inspector.RegisterCallback<SerializedPropertyChangeEvent>(_ =>
            {
                EditorUtility.SetDirty(asset);
                RefreshPreview();
            });
            parent.Add(inspector);
            DrawPaletteDefaultActions(parent, asset);
        }

        private void RefreshPreview()
        {
            previewElement?.SetTarget(PreviewTarget(), previewState, previewBackground, previewScale);
        }

        private void DrawPaletteDefaultActions(VisualElement parent, Object asset)
        {
            GPUISkinPalette palette = CurrentPalette();
            if (palette == null || !CanAssignAsPaletteDefault(asset))
                return;

            VisualElement row = Row();
            UIToolkitButton button = new UIToolkitButton(() =>
            {
                if (GPUISkinStudioAssetCreator.AssignAsPaletteDefault(palette, asset))
                {
                    RefreshIndex();
                    RefreshTree(asset);
                    RefreshPreview();
                }
            })
            {
                text = "Set As Palette Default"
            };
            row.Add(button);
            parent.Add(row);
        }

        private static bool CanAssignAsPaletteDefault(Object asset)
        {
            return asset is GPUIColorTokenSet ||
                   asset is GPUITypographySet ||
                   asset is GPUIShapeStyle ||
                   asset is GPUITextSkin ||
                   asset is GPUIButtonSkin ||
                   asset is GPUIInputSkin ||
                   asset is GPUIWindowSkin;
        }

        private Object PreviewTarget()
        {
            if (selectedAsset != null)
                return selectedAsset;
            return selection != null && selection.HasPalette ? selection.Palette.Palette : null;
        }

        private GPUISkinPalette CurrentPalette()
        {
            if (selection != null && selection.Palette != null)
                return selection.Palette.Palette;
            return selectedAsset as GPUISkinPalette;
        }

        private void CreatePalette()
        {
            if (!IsValidAssetsFolder(paletteFolder))
                return;

            Object created = GPUISkinStudioAssetCreator.CreatePalette(paletteFolder);
            RefreshIndex();
            RefreshTree(created);
            EditorGUIUtility.PingObject(created);
        }

        private void CreateSkin()
        {
            if (!CanCreateSkin())
                return;

            Object created = GPUISkinStudioAssetCreator.CreateSkin(createKind, CurrentCreateFolder(), parentSkin);
            RefreshIndex();
            RefreshTree(created);
            EditorGUIUtility.PingObject(created);
        }

        private void DuplicateSelected()
        {
            Object duplicate = GPUISkinStudioAssetCreator.Duplicate(selectedAsset);
            RefreshIndex();
            RefreshTree(duplicate);
            EditorGUIUtility.PingObject(duplicate);
        }

        private void DeleteSelected()
        {
            if (!GPUISkinStudioAssetCreator.Delete(selectedAsset))
                return;

            selectedAsset = null;
            RefreshIndex();
            RefreshTree(null);
            RebuildDetails();
            RefreshPreview();
        }

        private bool CanCreateSkin()
        {
            return GPUISkinStudioAssetIndex.CanCreate(createKind) && IsValidAssetsFolder(CurrentCreateFolder());
        }

        private static System.Type KindType(GPUISkinStudioAssetKind kind)
        {
            switch (kind)
            {
                case GPUISkinStudioAssetKind.ComponentSkin:
                    return typeof(GPUIComponentSkin);
                case GPUISkinStudioAssetKind.ButtonSkin:
                    return typeof(GPUIButtonSkin);
                case GPUISkinStudioAssetKind.InputSkin:
                    return typeof(GPUIInputSkin);
                case GPUISkinStudioAssetKind.WindowSkin:
                    return typeof(GPUIWindowSkin);
                default:
                    return typeof(Object);
            }
        }

        private string CurrentCreateFolder()
        {
            if (selection != null && selection.IsGroup)
                return selection.Folder;
            if (selection != null && selection.HasPalette)
                return selection.Palette.Folder;
            if (selectedAsset != null)
            {
                string path = AssetDatabase.GetAssetPath(selectedAsset);
                if (!string.IsNullOrEmpty(path))
                    return System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            }
            return paletteFolder;
        }

        private void UpdateCommandState()
        {
            bool hasAsset = selectedAsset != null;
            createSkinButton?.SetEnabled(CanCreateSkin());
            createSkinFooterButton?.SetEnabled(CanCreateSkin());
            createPaletteFooterButton?.SetEnabled(IsValidAssetsFolder(paletteFolder));
            createDerivedFooterButton?.SetEnabled(
                selectedAsset is GPUIComponentSkin &&
                GPUISkinStudioAssetIndex.CanCreate(createKind) &&
                typeof(GPUIComponentSkin).IsAssignableFrom(KindType(createKind)));
            duplicateButton?.SetEnabled(hasAsset);
            deleteButton?.SetEnabled(hasAsset);
            pingButton?.SetEnabled(hasAsset);
            revealButton?.SetEnabled(hasAsset);

            if (createKindField != null)
                createKindField.SetValueWithoutNotify(createKind);
            if (createFolderLabel != null)
                createFolderLabel.text = "Folder: " + CurrentCreateFolder();
        }

        private static bool IsValidAssetsFolder(string folder)
        {
            return !string.IsNullOrWhiteSpace(folder) && (folder == "Assets" || folder.StartsWith("Assets/"));
        }

        private static Texture IconFor(GPUISkinStudioNode node)
        {
            if (node == null)
                return null;
            if (node.Asset != null)
                return AssetPreview.GetMiniThumbnail(node.Asset);
            if (node.Type == GPUISkinStudioNodeType.Group)
                return EditorGUIUtility.IconContent("Folder Icon").image;
            return EditorGUIUtility.IconContent("ScriptableObject Icon").image;
        }

        private static Label Title(string text)
        {
            Label label = new Label(text);
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.fontSize = 14f;
            label.style.marginTop = 8f;
            label.style.marginBottom = 6f;
            return label;
        }

        private static Label Muted(string text)
        {
            Label label = new Label(text);
            label.style.color = new Color(0.65f, 0.68f, 0.74f, 1f);
            label.style.marginBottom = 6f;
            return label;
        }

        private static ObjectField ReadOnlyObjectField(string label, Object value, System.Type type)
        {
            ObjectField field = new ObjectField(label)
            {
                objectType = type,
                allowSceneObjects = false,
                value = value
            };
            field.SetEnabled(false);
            return field;
        }

        private static VisualElement Row()
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginTop = 4f;
            row.style.marginBottom = 8f;
            return row;
        }

        private static StyleSheet LoadStyleSheet()
        {
            string[] guids = AssetDatabase.FindAssets(StyleSheetName + " t:StyleSheet");
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (path.EndsWith("Editor/SkinStudio/SkinStudioWindow.uss", System.StringComparison.Ordinal))
                    return AssetDatabase.LoadAssetAtPath<StyleSheet>(path);
            }

            return null;
        }

        private static VisualTreeAsset LoadLayout()
        {
            string[] guids = AssetDatabase.FindAssets(LayoutName + " t:VisualTreeAsset");
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (path.EndsWith("Editor/SkinStudio/SkinStudioWindow.uxml", System.StringComparison.Ordinal))
                    return AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(path);
            }

            return null;
        }

        private void ApplyPaletteToSelection(GPUISkinPalette targetPalette)
        {
            if (targetPalette == null)
                return;

            Object[] selected = Selection.objects;
            for (int i = 0; i < selected.Length; i++)
            {
                GameObject go = selected[i] as GameObject;
                if (go == null)
                    continue;

                MonoBehaviour[] behaviours = go.GetComponentsInChildren<MonoBehaviour>(true);
                for (int j = 0; j < behaviours.Length; j++)
                {
                    if (!(behaviours[j] is IGPUIThemeable themeable))
                        continue;

                    Undo.RecordObject(behaviours[j], "Apply GPUI Palette");
                    themeable.ApplyPalette(targetPalette);
                    EditorUtility.SetDirty(behaviours[j]);
                }
            }
        }

        private void CreateThemeBoard(GPUISkinPalette targetPalette)
        {
            if (targetPalette == null)
                return;

            Canvas canvas = Object.FindAnyObjectByType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObject = new GameObject("GPUI Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                Undo.RegisterCreatedObjectUndo(canvasObject, "Create GPUI Canvas");
            }

            GameObject board = CreateUIObject("GPUI Theme Board", canvas.gameObject);
            RectTransform boardRect = board.GetComponent<RectTransform>();
            boardRect.anchorMin = new Vector2(0.5f, 0.5f);
            boardRect.anchorMax = new Vector2(0.5f, 0.5f);
            boardRect.pivot = new Vector2(0.5f, 0.5f);
            boardRect.sizeDelta = new Vector2(640f, 360f);

            GPUIShapeRect background = board.AddComponent<GPUIShapeRect>();
            GPUIPanel panel = board.AddComponent<GPUIPanel>();
            GPUIFlexLayoutGroup layout = board.AddComponent<GPUIFlexLayoutGroup>();
            layout.Direction = GPUIFlexDirection.Column;
            layout.MainGap = 12f;
            layout.CrossAlignment = GPUICrossAlignment.Stretch;
            layout.padding = new RectOffset(24, 24, 24, 24);

            panel.SkinAsset = targetPalette.defaultButton;
            background.ApplyStyle(targetPalette.defaultShape, GPUIState.Normal);

            AddText(board, "Theme Board", 28f, TextAlignmentOptions.Left, targetPalette.defaultText);
            AddText(board, "Normal, hover, pressed, disabled, input, and progress previews use direct skin references.", 16f, TextAlignmentOptions.Left, targetPalette.defaultText);

            GameObject row = CreateUIObject("Buttons", board);
            GPUIFlexLayoutGroup rowLayout = row.AddComponent<GPUIFlexLayoutGroup>();
            rowLayout.Direction = GPUIFlexDirection.Row;
            rowLayout.MainGap = 10f;
            rowLayout.CrossAlignment = GPUICrossAlignment.Center;
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 48f);

            AddButton(row, "Normal", targetPalette.defaultButton, GPUIState.Normal);
            AddButton(row, "Hover", targetPalette.defaultButton, GPUIState.Hover);
            AddButton(row, "Pressed", targetPalette.defaultButton, GPUIState.Pressed);
            AddButton(row, "Disabled", targetPalette.defaultButton, GPUIState.Disabled);
            AddInput(board, targetPalette.defaultInput);

            GPUIPaletteController controller = board.AddComponent<GPUIPaletteController>();
            controller.ApplyPalette(targetPalette);
            Selection.activeGameObject = board;
            EditorSceneManager.MarkSceneDirty(board.scene);
        }

        private static GameObject AddText(GameObject parent, string value, float size, TextAlignmentOptions alignment, GPUITextSkin skin)
        {
            GameObject go = CreateUIObject(value, parent);
            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.alignment = alignment;
            GPUIText gpuiText = go.AddComponent<GPUIText>();
            gpuiText.SkinAsset = skin;
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, size + 10f);
            return go;
        }

        private static void AddButton(GameObject parent, string labelText, GPUIComponentSkin skin, GPUIState state)
        {
            GameObject go = CreateUIObject(labelText + " Button", parent);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(132f, 44f);
            GPUIShapeRect shape = go.AddComponent<GPUIShapeRect>();
            GPUIButton button = go.AddComponent<GPUIButton>();
            button.SkinAsset = skin;
            button.targetGraphic = shape;
            button.PreviewState = state;
            button.UsePreviewState = true;

            GameObject label = CreateUIObject("Label", go);
            TextMeshProUGUI text = label.AddComponent<TextMeshProUGUI>();
            text.text = labelText;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            Stretch(label.GetComponent<RectTransform>());
            Assign(button, "background", shape);
            Assign(button, "label", text);
            button.ApplySkin();
        }

        private static void AddInput(GameObject parent, GPUIInputSkin skin)
        {
            GameObject go = CreateUIObject("Input Preview", parent);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 44f);
            GPUIShapeRect shape = go.AddComponent<GPUIShapeRect>();
            TMP_InputField input = go.AddComponent<TMP_InputField>();
            GPUIInputField gpuiInput = go.AddComponent<GPUIInputField>();
            gpuiInput.SkinAsset = skin;

            GameObject placeholderObject = CreateUIObject("Placeholder", go);
            TextMeshProUGUI placeholder = placeholderObject.AddComponent<TextMeshProUGUI>();
            placeholder.text = "Input preview";
            placeholder.alignment = TextAlignmentOptions.MidlineLeft;
            StretchWithPadding(placeholderObject.GetComponent<RectTransform>(), 14f, 8f);

            GameObject textObject = CreateUIObject("Text", go);
            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            text.alignment = TextAlignmentOptions.MidlineLeft;
            StretchWithPadding(textObject.GetComponent<RectTransform>(), 14f, 8f);

            input.textComponent = text;
            input.placeholder = placeholder;
            Assign(gpuiInput, "inputField", input);
            Assign(gpuiInput, "background", shape);
            Assign(gpuiInput, "text", text);
            Assign(gpuiInput, "placeholder", placeholder);
            gpuiInput.ApplySkin();
        }

        private static GameObject CreateUIObject(string name, GameObject parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            GameObjectUtility.SetParentAndAlign(go, parent);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void StretchWithPadding(RectTransform rect, float horizontal, float vertical)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(horizontal, vertical);
            rect.offsetMax = new Vector2(-horizontal, -vertical);
        }

        private static void Assign(Object target, string propertyName, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property != null)
                property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
