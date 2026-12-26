using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIObjectMenus
    {
        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Panel", false, 10)]
        public static void CreatePanel()
        {
            if (TryInstantiateTemplate("Panel.prefab"))
                return;

            GameObject go = CreateUiObject("GPUI Panel");
            go.AddComponent<UiRectShape>();
            go.AddComponent<UiPanel>();
            Select(go);
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Text", false, 11)]
        public static void CreateText()
        {
            if (TryInstantiateTemplate("Text.prefab"))
                return;

            GameObject go = CreateUiObject("GPUI Text");
            UiText text = go.AddComponent<UiText>();
            text.text = "GPUI Text";
            text.alignment = TextAlignmentOptions.Center;
            Select(go);
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Image", false, 12)]
        public static void CreateImage()
        {
            if (TryInstantiateTemplate("Image.prefab"))
                return;

            GameObject go = CreateUiObject("GPUI Image");
            go.AddComponent<UiImage>();
            Select(go);
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Button", false, 13)]
        public static void CreateButton()
        {
            if (TryInstantiateTemplate("Button.prefab"))
                return;

            GameObject go = CreateUiObject("GPUI Button");
            UiRectShape shape = go.AddComponent<UiRectShape>();
            UiButton button = go.AddComponent<UiButton>();
            button.targetGraphic = shape;
            button.transition = Selectable.Transition.None;
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180f, 48f);

            GameObject labelObject = CreateRectObject(go.transform, "Label");
            labelObject.AddComponent<UiText>();
            labelObject.transform.SetParent(go.transform, false);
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
            Select(go);
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Auto Layout Container", false, 14)]
        public static void CreateAutoLayout()
        {
            if (TryInstantiateTemplate("Auto Layout Container.prefab"))
                return;

            GameObject go = CreateUiObject("GPUI Auto Layout");
            go.AddComponent<UiAutoLayout>();
            Select(go);
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Toggle", false, 20)]
        public static void CreateToggle()
        {
            if (TryInstantiateTemplate("Toggle.prefab"))
                return;

            Select(BuildToggleObject());
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Progress Bar", false, 21)]
        public static void CreateProgressBar()
        {
            if (TryInstantiateTemplate("Progress Bar.prefab"))
                return;

            Select(BuildProgressBarObject());
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Slider", false, 22)]
        public static void CreateSlider()
        {
            if (TryInstantiateTemplate("Slider.prefab"))
                return;

            Select(BuildSliderObject());
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Input Field", false, 23)]
        public static void CreateInputField()
        {
            if (TryInstantiateTemplate("Input Field.prefab"))
                return;

            Select(BuildInputFieldObject());
        }

        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Dropdown", false, 24)]
        public static void CreateDropdown()
        {
            if (TryInstantiateTemplate("Dropdown.prefab"))
                return;

            Select(BuildDropdownObject());
        }

        internal static bool TryInstantiateTemplate(string prefabName)
        {
            string path = FindTemplatePrefabPath(prefabName);
            if (string.IsNullOrEmpty(path))
                return false;

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                return false;

            // Older generated dropdown templates did not include the native popup.
            if (prefab.TryGetComponent(out UiDropdown dropdown)
                && (dropdown.template == null || dropdown.itemText == null))
                return false;

            Transform parent = ResolveParent();
            GameObject instance = GPUIEditorCompatibility.InstantiatePrefab(prefab, parent);
            if (instance == null)
                return false;

            Undo.RegisterCreatedObjectUndo(instance, $"Create {prefab.name}");
            EditorSceneManager.MarkSceneDirty(instance.scene);
            Select(instance);
            return true;
        }

        private static string FindTemplatePrefabPath(string prefabName)
        {
            string[] candidates =
            {
                $"{GPUIPrefabTemplateUtility.GeneratedTemplateFolder}/{prefabName}",
                $"Packages/com.redcorp.gpui/Samples~/PrefabTemplates/{prefabName}"
            };

            for (int i = 0; i < candidates.Length; i++)
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(candidates[i]) != null)
                    return candidates[i];
            }

            return null;
        }

        internal static Transform ResolveParent()
        {
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            Transform selected = Selection.activeTransform;
            // An explicitly selected Canvas in an isolated preview scene is
            // already an authoring context; do not redirect to another stage.
            if (selected is RectTransform && !EditorUtility.IsPersistent(selected)
                && EditorSceneManager.IsPreviewScene(selected.gameObject.scene)
                && selected.GetComponentInParent<Canvas>() != null)
                return selected;

            if (stage != null)
            {
                Transform root = stage.prefabContentsRoot.transform;
                if (selected is RectTransform && (selected == root || selected.IsChildOf(root)))
                    return selected;

                return root;
            }

            if (selected is RectTransform && !EditorUtility.IsPersistent(selected)
                && selected.GetComponentInParent<Canvas>() != null)
            {
                GPUIEditorCompatibility.EnsureEventSystem();
                return selected;
            }

            GPUIEditorCompatibility.EnsureEventSystem();

            Canvas canvas = GPUIEditorCompatibility.FindCanvas();
            if (canvas != null)
                return canvas.transform;

            GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            Undo.RegisterCreatedObjectUndo(canvasObject, "Create GPUI Canvas");
            return canvasObject.transform;
        }

        private static GameObject CreateRectObject(Transform parent, string name)
        {
            return GPUIPrefabTemplateUtility.CreateRectObject(name, parent.gameObject.scene);
        }

        private static GameObject CreateUiObject(string name)
        {
            Transform parent = ResolveParent();
            GameObject go = CreateRectObject(parent, name);
            Undo.RegisterCreatedObjectUndo(go, $"Create {name}");
            GameObjectUtility.SetParentAndAlign(go, parent.gameObject);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(160f, 48f);
            EditorSceneManager.MarkSceneDirty(go.scene);
            return go;
        }

        private static GameObject BuildToggleObject()
        {
            GameObject go = CreateUiObject("GPUI Toggle");
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180f, 32f);
            UiRectShape background = go.AddComponent<UiRectShape>();
            UiToggle toggle = go.AddComponent<UiToggle>();

            GameObject checkObject = CreateChild(go.transform, "Checkmark", new Vector2(24f, 24f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, 0f));
            UiImage checkmark = checkObject.AddComponent<UiImage>();
            checkObject.AddComponent<CanvasGroup>();
            checkmark.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd");
            checkmark.raycastTarget = false;
            GameObject labelObject = CreateChild(go.transform, "Label", Vector2.zero, new Vector2(0f, 0f), Vector2.one, new Vector2(28f, 0f));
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

        private static GameObject BuildProgressBarObject()
        {
            GameObject go = CreateUiObject("GPUI Progress Bar");
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220f, 24f);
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

        private static GameObject BuildSliderObject()
        {
            GameObject go = CreateUiObject("GPUI Slider");
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220f, 32f);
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

        private static GameObject BuildInputFieldObject()
        {
            GameObject go = CreateUiObject("GPUI Input Field");
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220f, 40f);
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

        private static GameObject BuildDropdownObject()
        {
            GameObject go = CreateUiObject("GPUI Dropdown");
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 40f);
            GPUIPrefabTemplateUtility.ConfigureDropdown(go);
            return go;
        }

        private static GameObject CreateChild(Transform parent, string name, Vector2 size, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition)
        {
            GameObject child = CreateRectObject(parent, name);
            child.transform.SetParent(parent, false);
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;
            rect.offsetMin = anchorMin == Vector2.zero && anchorMax == Vector2.one ? Vector2.zero : rect.offsetMin;
            rect.offsetMax = anchorMin == Vector2.zero && anchorMax == Vector2.one ? Vector2.zero : rect.offsetMax;
            return child;
        }

        private static void Select(GameObject go)
        {
            Selection.activeGameObject = go;
            EditorGUIUtility.PingObject(go);
        }
    }
}
