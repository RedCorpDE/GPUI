using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIPrefabFactory
    {
        [MenuItem("GameObject/GPUI/Button", false, 10)]
        public static void CreateButton(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIButton", command.context as GameObject);
            GPUIShapeRect shape = root.AddComponent<GPUIShapeRect>();
            GPUIButton button = root.AddComponent<GPUIButton>();
            button.targetGraphic = shape;

            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180f, 48f);

            GameObject labelObject = CreateUIObject("Label", root);
            TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
            label.text = "Button";
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            Stretch(labelObject.GetComponent<RectTransform>());

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Text", false, 11)]
        public static void CreateText(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIText", command.context as GameObject);
            TextMeshProUGUI label = root.AddComponent<TextMeshProUGUI>();
            label.text = "Text";
            label.alignment = TextAlignmentOptions.Center;
            root.AddComponent<GPUIText>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 40f);
            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Panel", false, 12)]
        public static void CreatePanel(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIPanel", command.context as GameObject);
            GPUIShapeRect shape = root.AddComponent<GPUIShapeRect>();
            root.AddComponent<GPUIPanel>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(320f, 200f);
            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Card", false, 13)]
        public static void CreateCard(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUICard", command.context as GameObject);
            root.AddComponent<GPUIShapeRect>();
            root.AddComponent<GPUICard>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(280f, 180f);
            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Flex Layout", false, 14)]
        public static void CreateFlexLayout(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIFlexLayout", command.context as GameObject);
            root.AddComponent<GPUIFlexLayoutGroup>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 220f);
            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Input Field", false, 15)]
        public static void CreateInputField(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIInputField", command.context as GameObject);
            GPUIShapeRect shape = root.AddComponent<GPUIShapeRect>();
            TMP_InputField input = root.AddComponent<TMP_InputField>();
            GPUIInputField gpui = root.AddComponent<GPUIInputField>();

            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(240f, 44f);

            GameObject textObject = CreateUIObject("Text", root);
            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            text.text = string.Empty;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            StretchWithPadding(textObject.GetComponent<RectTransform>(), 14f, 8f);

            GameObject placeholderObject = CreateUIObject("Placeholder", root);
            TextMeshProUGUI placeholder = placeholderObject.AddComponent<TextMeshProUGUI>();
            placeholder.text = "Input";
            placeholder.alignment = TextAlignmentOptions.MidlineLeft;
            placeholder.color = new Color(1f, 1f, 1f, 0.45f);
            StretchWithPadding(placeholderObject.GetComponent<RectTransform>(), 14f, 8f);

            input.textComponent = text;
            input.placeholder = placeholder;
            Assign(gpui, "inputField", input);
            Assign(gpui, "background", shape);
            Assign(gpui, "text", text);
            Assign(gpui, "placeholder", placeholder);

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Dropdown", false, 16)]
        public static void CreateDropdown(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIDropdown", command.context as GameObject);
            GPUIShapeRect shape = root.AddComponent<GPUIShapeRect>();
            TMP_Dropdown dropdown = root.AddComponent<TMP_Dropdown>();
            GPUIDropdown gpui = root.AddComponent<GPUIDropdown>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(240f, 44f);

            GameObject labelObject = CreateUIObject("Label", root);
            TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
            label.text = "Option";
            label.alignment = TextAlignmentOptions.MidlineLeft;
            StretchWithPadding(labelObject.GetComponent<RectTransform>(), 14f, 8f);

            dropdown.captionText = label;
            dropdown.options.Clear();
            dropdown.options.Add(new TMP_Dropdown.OptionData("Option A"));
            dropdown.options.Add(new TMP_Dropdown.OptionData("Option B"));
            dropdown.targetGraphic = shape;

            Assign(gpui, "dropdown", dropdown);
            Assign(gpui, "background", shape);
            Assign(gpui, "caption", label);

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Toggle", false, 17)]
        public static void CreateToggle(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUToggle", command.context as GameObject);
            GPUIShapeRect shape = root.AddComponent<GPUIShapeRect>();
            GPUToggle toggle = root.AddComponent<GPUToggle>();
            toggle.targetGraphic = shape;
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(180f, 44f);

            GameObject checkmarkObject = CreateUIObject("Checkmark", root);
            GPUIShapeRect checkmark = checkmarkObject.AddComponent<GPUIShapeRect>();
            RectTransform checkmarkRect = checkmarkObject.GetComponent<RectTransform>();
            checkmarkRect.anchorMin = new Vector2(0f, 0.5f);
            checkmarkRect.anchorMax = new Vector2(0f, 0.5f);
            checkmarkRect.pivot = new Vector2(0.5f, 0.5f);
            checkmarkRect.anchoredPosition = new Vector2(22f, 0f);
            checkmarkRect.sizeDelta = new Vector2(16f, 16f);

            GameObject labelObject = CreateUIObject("Label", root);
            TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
            label.text = "Toggle";
            label.alignment = TextAlignmentOptions.MidlineLeft;
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(44f, 0f);
            labelRect.offsetMax = new Vector2(-10f, 0f);

            Assign(toggle, "background", shape);
            Assign(toggle, "checkmark", checkmark);
            Assign(toggle, "label", label);

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Slider", false, 18)]
        public static void CreateSlider(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUISlider", command.context as GameObject);
            Slider slider = root.AddComponent<Slider>();
            GPUISlider gpui = root.AddComponent<GPUISlider>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(240f, 28f);

            GameObject trackObject = CreateUIObject("Track", root);
            GPUIShapeRect track = trackObject.AddComponent<GPUIShapeRect>();
            Stretch(trackObject.GetComponent<RectTransform>());

            GameObject fillArea = CreateUIObject("Fill Area", root);
            StretchWithPadding(fillArea.GetComponent<RectTransform>(), 4f, 4f);

            GameObject fillObject = CreateUIObject("Fill", fillArea);
            GPUIShapeRect fill = fillObject.AddComponent<GPUIShapeRect>();
            Stretch(fillObject.GetComponent<RectTransform>());

            slider.targetGraphic = track;
            slider.fillRect = fillObject.GetComponent<RectTransform>();
            Assign(gpui, "slider", slider);
            Assign(gpui, "track", track);
            Assign(gpui, "fill", fill);

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Window", false, 19)]
        public static void CreateWindow(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIWindow", command.context as GameObject);
            root.AddComponent<CanvasGroup>();
            GPUIShapeRect background = root.AddComponent<GPUIShapeRect>();
            GPUIWindow window = root.AddComponent<GPUIWindow>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(520f, 360f);

            GameObject titleObject = CreateUIObject("Title", root);
            TextMeshProUGUI title = titleObject.AddComponent<TextMeshProUGUI>();
            title.text = "Window";
            title.alignment = TextAlignmentOptions.MidlineLeft;
            RectTransform titleRect = titleObject.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.offsetMin = new Vector2(20f, -56f);
            titleRect.offsetMax = new Vector2(-20f, -12f);

            GameObject body = CreateUIObject("Body", root);
            RectTransform bodyRect = body.GetComponent<RectTransform>();
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(20f, 20f);
            bodyRect.offsetMax = new Vector2(-20f, -68f);

            Assign(window, "background", background);
            Assign(window, "canvasGroup", root.GetComponent<CanvasGroup>());
            Assign(window, "titleLabel", title);

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Modal", false, 20)]
        public static void CreateModal(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIModalWindow", command.context as GameObject);
            root.AddComponent<CanvasGroup>();
            GPUIShapeRect background = root.AddComponent<GPUIShapeRect>();
            GPUIModalWindow modal = root.AddComponent<GPUIModalWindow>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 260f);

            GameObject titleObject = CreateUIObject("Title", root);
            TextMeshProUGUI title = titleObject.AddComponent<TextMeshProUGUI>();
            title.text = "Modal";
            title.alignment = TextAlignmentOptions.Center;
            RectTransform titleRect = titleObject.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.offsetMin = new Vector2(20f, -64f);
            titleRect.offsetMax = new Vector2(-20f, -16f);

            Assign(modal, "background", background);
            Assign(modal, "canvasGroup", root.GetComponent<CanvasGroup>());
            Assign(modal, "titleLabel", title);

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Progress Bar", false, 21)]
        public static void CreateProgressBar(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIProgressBar", command.context as GameObject);
            GPUIShapeRect track = root.AddComponent<GPUIShapeRect>();
            GPUIProgressBar progress = root.AddComponent<GPUIProgressBar>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(240f, 24f);

            GameObject fillObject = CreateUIObject("Fill", root);
            GPUIShapeRect fill = fillObject.AddComponent<GPUIShapeRect>();
            RectTransform fillRect = fillObject.GetComponent<RectTransform>();
            Stretch(fillRect);

            Assign(progress, "track", track);
            Assign(progress, "fill", fill);
            Assign(progress, "fillTransform", fillRect);

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Progress Ring", false, 22)]
        public static void CreateProgressRing(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIProgressRing", command.context as GameObject);
            GPUIShapeSector sector = root.AddComponent<GPUIShapeSector>();
            GPUIProgressRing ring = root.AddComponent<GPUIProgressRing>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(96f, 96f);
            Assign(ring, "sector", sector);
            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Tabs", false, 23)]
        public static void CreateTabs(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUTabs", command.context as GameObject);
            GPUTabs tabs = root.AddComponent<GPUTabs>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(520f, 320f);

            GameObject tabRow = CreateUIObject("Tab Row", root);
            GPUIFlexLayoutGroup rowLayout = tabRow.AddComponent<GPUIFlexLayoutGroup>();
            rowLayout.Direction = GPUIFlexDirection.Row;
            rowLayout.MainGap = 8f;
            RectTransform rowRect = tabRow.GetComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0f, 1f);
            rowRect.anchorMax = new Vector2(1f, 1f);
            rowRect.offsetMin = new Vector2(0f, -48f);
            rowRect.offsetMax = Vector2.zero;

            GPUTab[] createdTabs = new GPUTab[2];
            for (int i = 0; i < createdTabs.Length; i++)
            {
                GameObject buttonObject = CreateUIObject("Tab " + (i + 1), tabRow);
                GPUIShapeRect shape = buttonObject.AddComponent<GPUIShapeRect>();
                GPUIButton button = buttonObject.AddComponent<GPUIButton>();
                button.targetGraphic = shape;
                buttonObject.GetComponent<RectTransform>().sizeDelta = new Vector2(140f, 40f);

                GameObject labelObject = CreateUIObject("Label", buttonObject);
                TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
                label.text = "Tab " + (i + 1);
                label.alignment = TextAlignmentOptions.Center;
                Stretch(labelObject.GetComponent<RectTransform>());
                Assign(button, "background", shape);
                Assign(button, "label", label);

                GameObject panel = CreateUIObject("Panel " + (i + 1), root);
                RectTransform panelRect = panel.GetComponent<RectTransform>();
                panelRect.anchorMin = Vector2.zero;
                panelRect.anchorMax = Vector2.one;
                panelRect.offsetMin = new Vector2(0f, 0f);
                panelRect.offsetMax = new Vector2(0f, -56f);
                panel.SetActive(i == 0);

                GPUTab tab = buttonObject.AddComponent<GPUTab>();
                Assign(tab, "button", button);
                Assign(tab, "panel", panel);
                Assign(tab, "tabs", tabs);
                createdTabs[i] = tab;
            }

            SerializedObject serializedTabs = new SerializedObject(tabs);
            SerializedProperty tabsProperty = serializedTabs.FindProperty("tabs");
            tabsProperty.arraySize = createdTabs.Length;
            for (int i = 0; i < createdTabs.Length; i++)
                tabsProperty.GetArrayElementAtIndex(i).objectReferenceValue = createdTabs[i];
            serializedTabs.ApplyModifiedPropertiesWithoutUndo();

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Tooltip Setup", false, 24)]
        public static void CreateTooltip(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUTooltip", command.context as GameObject);
            root.AddComponent<CanvasGroup>();
            root.AddComponent<GPUIShapeRect>();
            GPUTooltip tooltip = root.AddComponent<GPUTooltip>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 48f);

            GameObject labelObject = CreateUIObject("Label", root);
            TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
            label.text = "Tooltip";
            label.alignment = TextAlignmentOptions.Center;
            Stretch(labelObject.GetComponent<RectTransform>());
            Assign(tooltip, "label", label);

            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Context Menu", false, 25)]
        public static void CreateContextMenu(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIContextMenu", command.context as GameObject);
            root.AddComponent<CanvasGroup>();
            root.AddComponent<GPUIShapeRect>();
            root.AddComponent<GPUIContextMenu>();
            root.AddComponent<GPUIFlexLayoutGroup>().Direction = GPUIFlexDirection.Column;
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 160f);
            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Toast Container", false, 26)]
        public static void CreateToastContainer(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUIToastContainer", command.context as GameObject);
            root.AddComponent<GPUIFlexLayoutGroup>().Direction = GPUIFlexDirection.Column;
            root.AddComponent<GPUIToastContainer>();
            root.GetComponent<RectTransform>().sizeDelta = new Vector2(320f, 400f);
            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        [MenuItem("GameObject/GPUI/Safe Area Panel", false, 27)]
        public static void CreateSafeAreaPanel(MenuCommand command)
        {
            GameObject root = CreateUIObject("GPUISafeAreaPanel", command.context as GameObject);
            GPUISafeAreaPanel safeArea = root.AddComponent<GPUISafeAreaPanel>();
            Stretch(root.GetComponent<RectTransform>());
            Assign(safeArea, "target", root.GetComponent<RectTransform>());
            Selection.activeGameObject = root;
            MarkSceneDirty(root);
        }

        private static GameObject CreateUIObject(string name, GameObject parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            if (parent != null)
                GameObjectUtility.SetParentAndAlign(go, parent);
            Undo.RegisterCreatedObjectUndo(go, $"Create {name}");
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
            {
                property.objectReferenceValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void MarkSceneDirty(GameObject go)
        {
            if (go != null && go.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(go.scene);
        }
    }
}
