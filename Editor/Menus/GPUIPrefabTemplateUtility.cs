using System.Collections.Generic;
using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIPrefabTemplateUtility
    {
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
            "Dropdown.prefab"
        };

        [MenuItem("Window/RedCorp GPUI/Create Sample Prefab Templates")]
        public static void CreatePackageSamplePrefabs()
        {
            string folder = ResolvePackageSampleFolder();
            if (string.IsNullOrEmpty(folder))
            {
                EditorUtility.DisplayDialog("GPUI Prefab Templates", "Could not resolve the package sample folder.", "OK");
                return;
            }

            CreateTemplatePrefabs(folder);
            AssetDatabase.SaveAssets();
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
            return prefabs;
        }

        private static GameObject CreatePanelObject()
        {
            GameObject go = CreateRoot("GPUI Panel", new Vector2(160f, 80f));
            go.AddComponent<UiRectShape>();
            go.AddComponent<UiPanel>();
            return go;
        }

        private static GameObject CreateTextObject()
        {
            GameObject go = CreateRoot("GPUI Text", new Vector2(200f, 48f));
            UiText text = go.AddComponent<UiText>();
            text.text = "GPUI Text";
            text.alignment = TextAlignmentOptions.Center;
            return go;
        }

        private static GameObject CreateImageObject()
        {
            GameObject go = CreateRoot("GPUI Image", new Vector2(96f, 96f));
            go.AddComponent<UiImage>();
            return go;
        }

        private static GameObject CreateButtonObject()
        {
            GameObject go = CreateRoot("GPUI Button", new Vector2(180f, 48f));
            UiRectShape shape = go.AddComponent<UiRectShape>();
            UiButton button = go.AddComponent<UiButton>();

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(UiText));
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
            return go;
        }

        private static GameObject CreateAutoLayoutObject()
        {
            GameObject go = CreateRoot("GPUI Auto Layout", new Vector2(360f, 160f));
            go.AddComponent<UiAutoLayout>();
            return go;
        }

        private static GameObject CreateToggleObject()
        {
            GameObject go = CreateRoot("GPUI Toggle", new Vector2(180f, 32f));
            UiRectShape background = go.AddComponent<UiRectShape>();
            UiToggle toggle = go.AddComponent<UiToggle>();

            GameObject checkObject = CreateChild(go.transform, "Checkmark", new Vector2(24f, 24f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, 0f));
            UiImage checkmark = checkObject.AddComponent<UiImage>();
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
            return go;
        }

        private static GameObject CreateProgressBarObject()
        {
            GameObject go = CreateRoot("GPUI Progress Bar", new Vector2(220f, 24f));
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

        private static GameObject CreateSliderObject()
        {
            GameObject go = CreateRoot("GPUI Slider", new Vector2(220f, 32f));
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

        private static GameObject CreateInputFieldObject()
        {
            GameObject go = CreateRoot("GPUI Input Field", new Vector2(220f, 40f));
            UiRectShape background = go.AddComponent<UiRectShape>();
            UiInputField input = go.AddComponent<UiInputField>();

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

        private static GameObject CreateDropdownObject()
        {
            GameObject go = CreateRoot("GPUI Dropdown", new Vector2(220f, 40f));
            UiRectShape background = go.AddComponent<UiRectShape>();
            UiDropdown dropdown = go.AddComponent<UiDropdown>();

            GameObject labelObject = CreateChild(go.transform, "Caption", Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.offsetMin = new Vector2(12f, 0f);
            labelRect.offsetMax = new Vector2(-36f, 0f);
            UiText caption = labelObject.AddComponent<UiText>();
            caption.text = "Option A";
            caption.alignment = TextAlignmentOptions.MidlineLeft;

            GameObject arrowObject = CreateChild(go.transform, "Arrow", new Vector2(20f, 20f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-18f, 0f));
            UiImage arrow = arrowObject.AddComponent<UiImage>();

            dropdown.captionText = caption;
            dropdown.options.Clear();
            dropdown.options.Add(new TMP_Dropdown.OptionData("Option A"));
            dropdown.options.Add(new TMP_Dropdown.OptionData("Option B"));
            SerializedObject serializedDropdown = new SerializedObject(dropdown);
            serializedDropdown.FindProperty("background").objectReferenceValue = background;
            serializedDropdown.FindProperty("arrow").objectReferenceValue = arrow;
            serializedDropdown.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        private static GameObject CreateRoot(string name, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            return go;
        }

        private static GameObject CreateChild(Transform parent, string name, Vector2 size, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition)
        {
            GameObject child = new GameObject(name, typeof(RectTransform));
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

        private static GameObject SavePrefab(GameObject source, string path)
        {
            GameObject prefab = GPUIEditorCompatibility.SavePrefab(source, path);
            Object.DestroyImmediate(source);
            return prefab;
        }

        private static string ResolvePackageSampleFolder()
        {
            string[] candidates =
            {
                "Packages/com.redcorp.gpui/Samples~/PrefabTemplates",
                "Packages/Unity-Modular-General-Purpose-User-Interface-Framework-Package/Samples~/PrefabTemplates"
            };

            for (int i = 0; i < candidates.Length; i++)
            {
                if (AssetDatabase.IsValidFolder(candidates[i]))
                    return candidates[i];
            }

            return null;
        }

        private static void EnsureFolder(string folderPath)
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
