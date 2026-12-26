using System.Collections.Generic;
using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIPrefabTemplateUtility
    {
        internal const string GeneratedTemplateFolder = "Assets/RedCorp GPUI/Prefab Templates";

        public static readonly string[] TemplateFileNames =
        {
            "Panel.prefab",
            "Text.prefab",
            "Image.prefab",
            "Button.prefab",
            "Auto Layout Container.prefab",
            "Toggle.prefab",
            "Progress Bar.prefab",
            "Slider.prefab",
            "Input Field.prefab",
            "Dropdown.prefab",
            "Card.prefab",
            "Toolbar.prefab",
            "Toast Host.prefab"
        };

        [MenuItem("Red Corp/Modular General Purpose UI Framework/Create Sample Prefab Templates")]
        public static void CreatePackageSamplePrefabs()
        {
            CreateTemplatePrefabs(GeneratedTemplateFolder);
            AssetDatabase.Refresh();
        }

        public static IReadOnlyList<GameObject> CreateTemplatePrefabs(string folderPath)
        {
            EnsureFolder(folderPath);
            List<GameObject> prefabs = new List<GameObject>();
            prefabs.Add(SavePrefab(CreatePanelObject(), $"{folderPath}/Panel.prefab"));
            prefabs.Add(SavePrefab(CreateTextObject(), $"{folderPath}/Text.prefab"));
            prefabs.Add(SavePrefab(CreateImageObject(), $"{folderPath}/Image.prefab"));
            prefabs.Add(SavePrefab(CreateButtonObject(), $"{folderPath}/Button.prefab"));
            prefabs.Add(SavePrefab(CreateAutoLayoutObject(), $"{folderPath}/Auto Layout Container.prefab"));
            prefabs.Add(SavePrefab(CreateToggleObject(), $"{folderPath}/Toggle.prefab"));
            prefabs.Add(SavePrefab(CreateProgressBarObject(), $"{folderPath}/Progress Bar.prefab"));
            prefabs.Add(SavePrefab(CreateSliderObject(), $"{folderPath}/Slider.prefab"));
            prefabs.Add(SavePrefab(CreateInputFieldObject(), $"{folderPath}/Input Field.prefab"));
            prefabs.Add(SavePrefab(CreateDropdownObject(), $"{folderPath}/Dropdown.prefab"));
            prefabs.Add(SavePrefab(GPUIPatternTemplateUtility.CreateCardObject(), $"{folderPath}/Card.prefab"));
            prefabs.Add(SavePrefab(GPUIPatternTemplateUtility.CreateToolbarObject(), $"{folderPath}/Toolbar.prefab"));
            prefabs.Add(SavePrefab(GPUIToastTemplateUtility.CreateToastHostObject(), $"{folderPath}/Toast Host.prefab"));
            return prefabs;
        }

        internal static GameObject CreateControlObject(UiStyleAssetType type, Scene scene = default)
        {
            switch (type)
            {
                case UiStyleAssetType.Panel: return CreatePanelObject(scene);
                case UiStyleAssetType.Text: return CreateTextObject(scene);
                case UiStyleAssetType.Image: return CreateImageObject(scene);
                case UiStyleAssetType.Button: return CreateButtonObject(scene);
                case UiStyleAssetType.AutoLayout: return CreateAutoLayoutObject(scene);
                case UiStyleAssetType.Toggle: return CreateToggleObject(scene);
                case UiStyleAssetType.ProgressBar: return CreateProgressBarObject(scene);
                case UiStyleAssetType.Slider: return CreateSliderObject(scene);
                case UiStyleAssetType.InputField: return CreateInputFieldObject(scene);
                case UiStyleAssetType.Dropdown: return CreateDropdownObject(scene);
                default: throw new System.ArgumentOutOfRangeException(nameof(type));
            }
        }

        private static GameObject CreatePanelObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Panel", new Vector2(160f, 80f), scene);
            go.AddComponent<UiRectShape>();
            go.AddComponent<UiPanel>();
            return go;
        }

        private static GameObject CreateTextObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Text", new Vector2(200f, 48f), scene);
            UiText text = go.AddComponent<UiText>();
            text.text = "GPUI Text";
            text.alignment = TextAlignmentOptions.Center;
            return go;
        }

        private static GameObject CreateImageObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Image", new Vector2(96f, 96f), scene);
            go.AddComponent<UiImage>();
            return go;
        }

        private static GameObject CreateButtonObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Button", new Vector2(180f, 48f), scene);
            UiRectShape shape = go.AddComponent<UiRectShape>();
            UiButton button = go.AddComponent<UiButton>();
            button.targetGraphic = shape;
            button.transition = Selectable.Transition.None;

            GameObject labelObject = CreateRectObject("Label", go.scene);
            labelObject.transform.SetParent(go.transform, false);
            labelObject.AddComponent<UiText>();
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            UiText label = labelObject.GetComponent<UiText>();
            label.text = "Button";
            label.alignment = TextAlignmentOptions.Center;

            SerializedObject serializedButton = new SerializedObject(button);
            serializedButton.FindProperty("background").objectReferenceValue = shape;
            serializedButton.FindProperty("label").objectReferenceValue = label;
            serializedButton.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        private static GameObject CreateAutoLayoutObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Auto Layout", new Vector2(360f, 160f), scene);
            go.AddComponent<UiAutoLayout>();
            return go;
        }

        private static GameObject CreateToggleObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Toggle", new Vector2(180f, 32f), scene);
            UiRectShape background = go.AddComponent<UiRectShape>();
            UiToggle toggle = go.AddComponent<UiToggle>();

            GameObject checkObject = CreateChild(go.transform, "Checkmark", new Vector2(24f, 24f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, 0f));
            UiImage checkmark = checkObject.AddComponent<UiImage>();
            checkObject.AddComponent<CanvasGroup>();
            checkmark.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd");
            checkmark.raycastTarget = false;
            GameObject labelObject = CreateChild(go.transform, "Label", Vector2.zero, Vector2.zero, Vector2.one, new Vector2(28f, 0f));
            UiText label = labelObject.AddComponent<UiText>();
            label.text = "Toggle";
            label.alignment = TextAlignmentOptions.MidlineLeft;

            toggle.targetGraphic = background;
            toggle.graphic = checkmark;
            SerializedObject serializedToggle = new SerializedObject(toggle);
            serializedToggle.FindProperty("background").objectReferenceValue = background;
            serializedToggle.FindProperty("checkmark").objectReferenceValue = checkmark;
            serializedToggle.FindProperty("label").objectReferenceValue = label;
            serializedToggle.ApplyModifiedPropertiesWithoutUndo();
            toggle.RefreshThemeScope();
            toggle.RefreshStyle();
            return go;
        }

        private static GameObject CreateProgressBarObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Progress Bar", new Vector2(220f, 24f), scene);
            UiRectShape background = go.AddComponent<UiRectShape>();
            UiProgressBar progress = go.AddComponent<UiProgressBar>();

            GameObject fillObject = CreateChild(go.transform, "Fill", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            UiRectShape fill = fillObject.AddComponent<UiRectShape>();
            GameObject labelObject = CreateChild(go.transform, "Label", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            UiText label = labelObject.AddComponent<UiText>();
            label.text = "50%";
            label.alignment = TextAlignmentOptions.Center;

            SerializedObject serializedProgress = new SerializedObject(progress);
            serializedProgress.FindProperty("background").objectReferenceValue = background;
            serializedProgress.FindProperty("fill").objectReferenceValue = fill;
            serializedProgress.FindProperty("fillRect").objectReferenceValue = fillObject.GetComponent<RectTransform>();
            serializedProgress.FindProperty("label").objectReferenceValue = label;
            serializedProgress.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        private static GameObject CreateSliderObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Slider", new Vector2(220f, 32f), scene);
            UiSlider slider = go.AddComponent<UiSlider>();

            GameObject trackObject = CreateChild(go.transform, "Track", new Vector2(0f, 8f), new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero);
            UiRectShape track = trackObject.AddComponent<UiRectShape>();
            GameObject fillObject = CreateChild(trackObject.transform, "Fill", Vector2.zero, Vector2.zero, new Vector2(0.5f, 1f), Vector2.zero);
            UiRectShape fill = fillObject.AddComponent<UiRectShape>();
            GameObject handleObject = CreateChild(go.transform, "Handle", new Vector2(24f, 24f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero);
            UiRectShape handle = handleObject.AddComponent<UiRectShape>();

            slider.targetGraphic = handle;
            slider.fillRect = fillObject.GetComponent<RectTransform>();
            slider.handleRect = handleObject.GetComponent<RectTransform>();
            SerializedObject serializedSlider = new SerializedObject(slider);
            serializedSlider.FindProperty("trackShape").objectReferenceValue = track;
            serializedSlider.FindProperty("fillShape").objectReferenceValue = fill;
            serializedSlider.FindProperty("handleShape").objectReferenceValue = handle;
            serializedSlider.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        private static GameObject CreateInputFieldObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Input Field", new Vector2(220f, 40f), scene);
            UiRectShape background = go.AddComponent<UiRectShape>();
            UiInputField input = go.AddComponent<UiInputField>();
            input.targetGraphic = background;

            GameObject textArea = CreateChild(go.transform, "Text Area", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            textArea.AddComponent<RectMask2D>();
            RectTransform textAreaRect = textArea.GetComponent<RectTransform>();
            textAreaRect.offsetMin = new Vector2(12f, 6f);
            textAreaRect.offsetMax = new Vector2(-12f, -6f);

            GameObject placeholderObject = CreateChild(textArea.transform, "Placeholder", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            UiText placeholder = placeholderObject.AddComponent<UiText>();
            placeholder.text = "Enter text...";
            placeholder.alignment = TextAlignmentOptions.MidlineLeft;

            GameObject textObject = CreateChild(textArea.transform, "Text", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            UiText text = textObject.AddComponent<UiText>();
            text.text = string.Empty;
            text.alignment = TextAlignmentOptions.MidlineLeft;

            input.textViewport = textAreaRect;
            input.textComponent = text;
            input.placeholder = placeholder;
            SerializedObject serializedInput = new SerializedObject(input);
            serializedInput.FindProperty("background").objectReferenceValue = background;
            serializedInput.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        private static GameObject CreateDropdownObject(Scene scene = default)
        {
            GameObject go = CreateRoot("GPUI Dropdown", new Vector2(220f, 40f), scene);
            ConfigureDropdown(go);
            return go;
        }

        // Both menu-created controls and generated prefab assets use this hierarchy.
        internal static void ConfigureDropdown(GameObject go)
        {
            UiRectShape background = go.AddComponent<UiRectShape>();
            UiDropdown dropdown = go.AddComponent<UiDropdown>();
            dropdown.targetGraphic = background;

            GameObject labelObject = CreateChild(go.transform, "Caption", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.offsetMin = new Vector2(12f, 0f);
            labelRect.offsetMax = new Vector2(-36f, 0f);
            TextMeshProUGUI caption = labelObject.AddComponent<TextMeshProUGUI>();
            caption.raycastTarget = false;
            caption.text = "Option A";

            GameObject arrowObject = CreateChild(go.transform, "Arrow", new Vector2(20f, 20f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-18f, 0f));
            UiImage arrow = arrowObject.AddComponent<UiImage>();
            arrow.raycastTarget = false;
            arrow.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd");

            GameObject template = CreateChild(go.transform, "Template", new Vector2(0f, 144f), Vector2.zero, Vector2.right, Vector2.zero);
            RectTransform templateRect = template.GetComponent<RectTransform>();
            templateRect.pivot = new Vector2(0.5f, 1f);
            templateRect.anchoredPosition = new Vector2(0f, -2f);
            Image popupBackground = template.AddComponent<Image>();
            popupBackground.color = new Color(0.17f, 0.18f, 0.2f, 1f);
            ScrollRect scroll = template.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            GameObject viewport = CreateChild(template.transform, "Viewport", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            viewport.AddComponent<RectMask2D>();
            scroll.viewport = viewport.GetComponent<RectTransform>();

            GameObject content = CreateChild(viewport.transform, "Content", new Vector2(0f, 36f), Vector2.up, Vector2.one, Vector2.zero);
            RectTransform contentRect = content.GetComponent<RectTransform>();
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;
            scroll.content = contentRect;

            GameObject item = CreateChild(content.transform, "Item", new Vector2(0f, 36f), new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero);
            UiRectShape itemBackground = item.AddComponent<UiRectShape>();
            Toggle toggle = item.AddComponent<Toggle>();
            toggle.targetGraphic = itemBackground;
            GameObject mark = CreateChild(item.transform, "Checkmark", new Vector2(16f, 16f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, 0f));
            Image checkmark = mark.AddComponent<Image>();
            checkmark.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd");
            checkmark.raycastTarget = false;
            toggle.graphic = checkmark;

            GameObject itemLabel = CreateChild(item.transform, "Label", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            RectTransform itemLabelRect = itemLabel.GetComponent<RectTransform>();
            itemLabelRect.offsetMin = new Vector2(32f, 0f);
            itemLabelRect.offsetMax = new Vector2(-8f, 0f);
            TextMeshProUGUI itemText = itemLabel.AddComponent<TextMeshProUGUI>();
            itemText.raycastTarget = false;
            itemText.text = "Option A";

            dropdown.LocalStyle.caption.alignment = TextAlignmentOptions.MidlineLeft;
            dropdown.LocalStyle.itemText.alignment = TextAlignmentOptions.MidlineLeft;
            dropdown.captionText = caption;
            dropdown.itemText = itemText;
            dropdown.template = templateRect;
            dropdown.options.Clear();
            dropdown.options.Add(new TMP_Dropdown.OptionData("Option A"));
            dropdown.options.Add(new TMP_Dropdown.OptionData("Option B"));
            SerializedObject serializedDropdown = new SerializedObject(dropdown);
            serializedDropdown.FindProperty("background").objectReferenceValue = background;
            serializedDropdown.FindProperty("arrow").objectReferenceValue = arrow;
            serializedDropdown.FindProperty("itemBackground").objectReferenceValue = itemBackground;
            serializedDropdown.ApplyModifiedPropertiesWithoutUndo();
            template.SetActive(false);
            dropdown.RefreshStyle();
            dropdown.RefreshShownValue();
        }

        private static GameObject CreateRoot(string name, Vector2 size, Scene scene)
        {
            GameObject go = CreateRectObject(name, scene);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            return go;
        }

        internal static GameObject CreateRectObject(string name, Scene scene)
        {
            if (!scene.IsValid() || !EditorSceneManager.IsPreviewScene(scene))
                return new GameObject(name, typeof(RectTransform));

            // ObjectFactory's default-parent processing can redirect objects away
            // from the requested preview scene. Unity PreviewRenderUtility instead
            // creates a hidden temporary object and explicitly moves it.
            GameObject go = EditorUtility.CreateGameObjectWithHideFlags(
                name, HideFlags.HideAndDontSave, typeof(RectTransform));
            try
            {
                SceneManager.MoveGameObjectToScene(go, scene);
                go.hideFlags = HideFlags.None;
                if (go.scene != scene)
                    throw new System.InvalidOperationException("Could not place a GPUI object in its preview scene.");
                return go;
            }
            catch
            {
                Object.DestroyImmediate(go);
                throw;
            }
        }

        private static GameObject CreateChild(Transform parent, string name, Vector2 size, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition)
        {
            GameObject child = CreateRectObject(name, parent.gameObject.scene);
            child.transform.SetParent(parent, false);
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;
            if (anchorMin == Vector2.zero && anchorMax == Vector2.one)
            {
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }

            return child;
        }

        internal static GameObject SavePrefab(GameObject source, string path)
        {
            try
            {
                string uniquePath = AssetDatabase.GenerateUniqueAssetPath(path);
                return GPUIEditorCompatibility.SavePrefab(source, uniquePath);
            }
            finally
            {
                Object.DestroyImmediate(source);
            }
        }

        internal static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
                return;

            string[] parts = folderPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
