using System;
using System.Collections.Generic;
using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RedCorp.GPUI.Editor
{
    /// <summary>
    /// Creates an editable, project-owned starter kit using the actual GPUI
    /// controls, token resolution and native Unity UI events.
    /// </summary>
    public static class GPUIStarterKit
    {
        public const string DefaultFolder = "Assets/RedCorp GPUI/Starter Kit";
        private const string LightFile = "Light.asset";
        private const string DarkFile = "Dark.asset";
        private const string GalleryFile = "Control Gallery.prefab";

        [MenuItem("Window/RedCorp GPUI/Create Starter Kit")]
        public static void CreateStarterKit()
        {
            try
            {
                GPUIStarterKitAssets kit = GetOrCreate(DefaultFolder);
                Selection.activeObject = kit.Light;
                EditorGUIUtility.PingObject(kit.Light);
                GPUIThemeStudioWindow.OpenTheme(kit.Light);
            }
            catch (Exception exception)
            {
                EditorUtility.DisplayDialog("GPUI Starter Kit", exception.Message, "OK");
            }
        }

        [MenuItem("GameObject/UI/RedCorp GPUI/Starter Gallery", false, 40)]
        public static void AddGalleryToScene()
        {
            try
            {
                GPUIStarterKitAssets kit = GetOrCreate(DefaultFolder);
                EventSystem previous = GPUIEditorCompatibility.FindEventSystem();
                GameObject instance = GPUIEditorCompatibility.InstantiatePrefab(kit.Gallery, GPUIObjectMenus.ResolveParent());
                if (instance == null)
                    throw new InvalidOperationException("The generated gallery prefab could not be instantiated.");

                Undo.RegisterCreatedObjectUndo(instance, "Create GPUI Starter Gallery");
                EventSystem current = GPUIEditorCompatibility.FindEventSystem();
                if (previous == null && current != null && current.firstSelectedGameObject == null)
                {
                    UiButton firstButton = instance.GetComponentInChildren<UiButton>();
                    if (firstButton != null)
                    {
                        Undo.RecordObject(current, "Set GPUI Gallery Keyboard Focus");
                        current.firstSelectedGameObject = firstButton.gameObject;
                    }
                }

                Selection.activeGameObject = instance;
                EditorSceneManager.MarkSceneDirty(instance.scene);
            }
            catch (Exception exception)
            {
                EditorUtility.DisplayDialog("GPUI Starter Gallery", exception.Message, "OK");
            }
        }

        public static GPUIStarterKitAssets GetOrCreate(string folder)
        {
            if (string.IsNullOrEmpty(folder) || !folder.StartsWith("Assets/", StringComparison.Ordinal) ||
                folder.EndsWith("/", StringComparison.Ordinal) || folder.Contains("..") || folder.Contains("\\"))
                throw new ArgumentException("Choose a project-owned folder under Assets.", nameof(folder));

            if (AssetDatabase.IsValidFolder(folder))
            {
                UiTheme light = AssetDatabase.LoadAssetAtPath<UiTheme>($"{folder}/{LightFile}");
                UiTheme dark = AssetDatabase.LoadAssetAtPath<UiTheme>($"{folder}/{DarkFile}");
                GameObject gallery = AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/{GalleryFile}");
                if (light != null && dark != null && gallery != null && gallery.GetComponent<UiThemeScope>() != null)
                    return new GPUIStarterKitAssets(light, dark, gallery);

                throw new InvalidOperationException($"'{folder}' already exists but does not contain a complete GPUI kit. No files were changed. Back up or move that folder before generating a new kit.");
            }

            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
                throw new InvalidOperationException("Create a new GPUI starter kit from a regular scene, not while editing an unrelated prefab. Existing kits can still be reused in Prefab Stage.");

            try
            {
                GPUIPrefabTemplateUtility.EnsureFolder(folder);
                GPUIStarterKitAssets kit = Build(folder);
                AssetDatabase.SaveAssetIfDirty(kit.Light);
                AssetDatabase.SaveAssetIfDirty(kit.Dark);
                return kit;
            }
            catch
            {
                // Only this newly created folder belongs to the failing operation.
                // An existing folder is never rewritten or removed by this command.
                if (AssetDatabase.IsValidFolder(folder))
                    AssetDatabase.DeleteAsset(folder);
                throw;
            }
        }

        private static GPUIStarterKitAssets Build(string folder)
        {
            string shared = $"{folder}/Shared";
            GPUIPrefabTemplateUtility.EnsureFolder(shared);
            Palette palette = new Palette(shared);
            Dictionary<UiStyleAssetType, UiStyleRole> roles = new Dictionary<UiStyleAssetType, UiStyleRole>();
            foreach (UiStyleAssetType type in Enum.GetValues(typeof(UiStyleAssetType)))
                roles[type] = GPUIThemeStudioAssetUtility.CreateRole(type, $"{shared}/{type} Role.asset");

            UiTheme light = BuildTheme($"{folder}/{LightFile}", false, palette, roles);
            UiTheme dark = BuildTheme($"{folder}/{DarkFile}", true, palette, roles);
            GameObject gallery = BuildGalleryInTemporaryScene(light, dark, palette, roles, $"{folder}/{GalleryFile}");
            if (gallery == null)
                throw new InvalidOperationException("Could not save the GPUI gallery prefab.");

            return new GPUIStarterKitAssets(light, dark, gallery);
        }

        private static UiTheme BuildTheme(string path, bool dark, Palette palette, Dictionary<UiStyleAssetType, UiStyleRole> roles)
        {
            UiTheme theme = GPUIThemeStudioAssetUtility.CreateTheme(path);
            theme.SetToken(palette.Surface, dark ? new Color32(23, 31, 45, 255) : new Color32(243, 246, 251, 255));
            theme.SetToken(palette.Field, dark ? (Color)new Color32(43, 55, 74, 255) : Color.white);
            theme.SetToken(palette.Text, dark ? new Color32(246, 249, 253, 255) : new Color32(26, 34, 48, 255));
            theme.SetToken(palette.Muted, dark ? new Color32(183, 197, 216, 255) : new Color32(64, 81, 103, 255));
            theme.SetToken(palette.Accent, dark ? new Color32(43, 94, 172, 255) : new Color32(25, 77, 156, 255));
            theme.SetToken(palette.Hover, new Color32(33, 75, 141, 255));
            theme.SetToken(palette.Pressed, new Color32(18, 53, 108, 255));
            theme.SetToken(palette.Disabled, new Color32(77, 88, 106, 255));
            theme.SetToken(palette.OnAccent, Color.white);
            theme.SetToken(palette.Gap, 10f);

            foreach (KeyValuePair<UiStyleAssetType, UiStyleRole> role in roles)
            {
                UiBaseStyle style = GPUIThemeStudioAssetUtility.CreateStyle(role.Key);
                style.name = ObjectNames.NicifyVariableName(role.Key.ToString()) + " Style";
                style.Role = role.Value;
                ConfigureStyle(style, theme, palette);
                GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(theme, style, path);
            }

            EditorUtility.SetDirty(theme);
            return theme;
        }

        private static void ConfigureStyle(UiBaseStyle style, UiTheme theme, Palette palette)
        {
            UiColorReference surface = Token(theme, palette.Surface);
            UiColorReference field = Token(theme, palette.Field);
            UiColorReference text = Token(theme, palette.Text);
            UiColorReference muted = Token(theme, palette.Muted);
            UiColorReference accent = Token(theme, palette.Accent);
            UiColorReference onAccent = Token(theme, palette.OnAccent);

            switch (style)
            {
                case PanelUiStyle panel:
                    panel.Data.fillColor = surface;
                    panel.Data.cornerRadius = Vector4.one * 12f;
                    break;
                case TextUiStyle typography:
                    typography.Data.color = text;
                    break;
                case ImageUiStyle image:
                    image.Data.tint = accent;
                    break;
                case ButtonUiStyle button:
                    SetButtonState(button.Data.normal, accent, onAccent);
                    SetButtonState(button.Data.highlighted, Token(theme, palette.Hover), onAccent);
                    SetButtonState(button.Data.pressed, Token(theme, palette.Pressed), onAccent);
                    button.Data.pressed.scale = 0.97f;
                    SetButtonState(button.Data.selected, accent, onAccent);
                    button.Data.selected.background.border = new UiBorderDefinition
                    {
                        color = new Color32(255, 218, 91, 255),
                        width = 3f,
                        placement = UiShapeOutlinePlacement.Inside
                    };
                    SetButtonState(button.Data.disabled, Token(theme, palette.Disabled), onAccent);
                    break;
                case AutoLayoutUiStyle layout:
                    layout.Data.direction = UiAutoLayoutDirection.Vertical;
                    layout.Data.childAlignment = TextAnchor.UpperCenter;
                    layout.Data.gap = new UiFloatReference { useToken = true, token = palette.Gap, value = 10f };
                    break;
                case ToggleUiStyle toggle:
                    toggle.Data.background.fillColor = field;
                    toggle.Data.checkmark.tint = accent;
                    toggle.Data.label.color = text;
                    toggle.Data.label.alignment = TextAlignmentOptions.MidlineLeft;
                    break;
                case ProgressBarUiStyle progress:
                    progress.Data.background.fillColor = Token(theme, palette.Disabled);
                    progress.Data.fill.fillColor = accent;
                    progress.Data.label.color = onAccent;
                    break;
                case SliderUiStyle slider:
                    slider.Data.track.fillColor = field;
                    slider.Data.fill.fillColor = accent;
                    slider.Data.handle.fillColor = accent;
                    break;
                case InputFieldUiStyle input:
                    input.Data.background.fillColor = field;
                    input.Data.text.color = text;
                    input.Data.text.alignment = TextAlignmentOptions.MidlineLeft;
                    input.Data.placeholder.color = muted;
                    input.Data.placeholder.alignment = TextAlignmentOptions.MidlineLeft;
                    input.Data.caretColor = text;
                    break;
                case DropdownUiStyle dropdown:
                    dropdown.Data.background.fillColor = field;
                    dropdown.Data.caption.color = text;
                    dropdown.Data.caption.alignment = TextAlignmentOptions.MidlineLeft;
                    dropdown.Data.arrow.tint = text;
                    dropdown.Data.itemBackground.fillColor = field;
                    dropdown.Data.itemText.color = text;
                    dropdown.Data.itemText.alignment = TextAlignmentOptions.MidlineLeft;
                    break;
            }
        }

        private static void SetButtonState(UiButtonStateStyleData data, UiColorReference background, UiColorReference label)
        {
            data.background.fillColor = background;
            data.label.color = label;
        }

        private static UiColorReference Token(UiTheme theme, UiColorToken token)
        {
            theme.TryResolve(token, out Color value);
            return new UiColorReference { useToken = true, token = token, value = value };
        }

        private static GameObject BuildGalleryInTemporaryScene(UiTheme light, UiTheme dark, Palette palette,
            Dictionary<UiStyleAssetType, UiStyleRole> roles, string path)
        {
            // Asset generation must not add transient controls to the user's active
            // scene, change its EventSystem, or save over it.
            Scene previous = SceneManager.GetActiveScene();
            Object previousSelection = Selection.activeObject;
            Scene temporary = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                if (!SceneManager.SetActiveScene(temporary))
                    throw new InvalidOperationException("Could not activate the temporary gallery scene.");

                return BuildGallery(light, dark, palette, roles, path);
            }
            finally
            {
                if (previous.IsValid() && previous.isLoaded)
                    SceneManager.SetActiveScene(previous);

                EditorSceneManager.CloseScene(temporary, true);
                Selection.activeObject = previousSelection;
            }
        }

        private static GameObject BuildGallery(UiTheme light, UiTheme dark, Palette palette, Dictionary<UiStyleAssetType, UiStyleRole> roles, string path)
        {
            GameObject root = GPUIPrefabTemplateUtility.CreateControlObject(UiStyleAssetType.Panel);
            root.name = "GPUI Control Gallery";
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(560f, 630f);
                UiThemeScope scope = root.AddComponent<UiThemeScope>();
                scope.SetTheme(light);
                SetAuthoredStyle(root.GetComponent<UiPanel>(), FindStyle<PanelUiStyle>(light, roles, UiStyleAssetType.Panel));
                UiAutoLayout layout = root.AddComponent<UiAutoLayout>();
                layout.padding = new RectOffset(24, 24, 24, 24);
                SetAuthoredStyle(layout, FindStyle<AutoLayoutUiStyle>(light, roles, UiStyleAssetType.AutoLayout));

                GameObject title = AddControl(root.transform, UiStyleAssetType.Text, light, roles, 440f, 32f);
                title.GetComponent<UiText>().text = "GPUI Control Gallery";

                GameObject darkButton = AddControl(root.transform, UiStyleAssetType.Button, light, roles, 440f, 42f);
                PrepareButton(darkButton, "Switch to Dark", scope, dark, Token(light, palette.OnAccent));
                GameObject lightButton = AddControl(root.transform, UiStyleAssetType.Button, light, roles, 440f, 42f);
                PrepareButton(lightButton, "Switch to Light", scope, light, Token(light, palette.OnAccent));

                GameObject toggle = AddControl(root.transform, UiStyleAssetType.Toggle, light, roles, 440f, 36f);
                ConfigureChildText(toggle, Token(light, palette.Text), TextAlignmentOptions.MidlineLeft);
                ConfigureChildImages(toggle, Token(light, palette.Accent));
                GameObject slider = AddControl(root.transform, UiStyleAssetType.Slider, light, roles, 440f, 32f);
                GameObject progress = AddControl(root.transform, UiStyleAssetType.ProgressBar, light, roles, 440f, 28f);
                ConfigureChildText(progress, Token(light, palette.OnAccent));
                UnityEventTools.AddPersistentListener(slider.GetComponent<UiSlider>().onValueChanged,
                    progress.GetComponent<UiProgressBar>().SetValue);
                GameObject input = AddControl(root.transform, UiStyleAssetType.InputField, light, roles, 440f, 44f);
                ConfigureChildText(input, Token(light, palette.Text), TextAlignmentOptions.MidlineLeft);
                if (input.GetComponent<UiInputField>().placeholder is UiText placeholder)
                {
                    placeholder.LocalStyle.color = Token(light, palette.Muted);
                    placeholder.RefreshStyle();
                }
                GameObject dropdown = AddControl(root.transform, UiStyleAssetType.Dropdown, light, roles, 440f, 44f);
                ConfigureChildImages(dropdown, Token(light, palette.Text));
                GameObject image = AddControl(root.transform, UiStyleAssetType.Image, light, roles, 42f, 42f);
                image.name = "Accent Sample";

                Selectable[] controls =
                {
                    darkButton.GetComponent<UiButton>(), lightButton.GetComponent<UiButton>(),
                    toggle.GetComponent<UiToggle>(), slider.GetComponent<UiSlider>(),
                    input.GetComponent<UiInputField>(), dropdown.GetComponent<UiDropdown>()
                };
                for (int i = 0; i < controls.Length; i++)
                {
                    var navigation = new Navigation
                    {
                        mode = Navigation.Mode.Explicit,
                        selectOnUp = controls[(i + controls.Length - 1) % controls.Length],
                        selectOnDown = controls[(i + 1) % controls.Length]
                    };
                    controls[i].navigation = navigation;
                }

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                return GPUIEditorCompatibility.SavePrefab(root, path);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static GameObject AddControl(Transform parent, UiStyleAssetType type, UiTheme theme,
            Dictionary<UiStyleAssetType, UiStyleRole> roles, float width, float height)
        {
            GameObject control = GPUIPrefabTemplateUtility.CreateControlObject(type);
            control.transform.SetParent(parent, false);
            var sizing = control.AddComponent<LayoutElement>();
            sizing.minWidth = sizing.preferredWidth = width;
            sizing.minHeight = sizing.preferredHeight = height;
            foreach (UiBaseStyle style in theme.Styles)
            {
                if (style.Role != roles[type])
                    continue;
                foreach (MonoBehaviour behaviour in control.GetComponents<MonoBehaviour>())
                {
                    if (behaviour is IUiStyledElement)
                    {
                        SetAuthoredStyle(behaviour, style);
                        break;
                    }
                }
                break;
            }
            return control;
        }

        private static void ConfigureChildText(GameObject control, UiColorReference color, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            foreach (UiText label in control.GetComponentsInChildren<UiText>(true))
            {
                label.LocalStyle.color = color;
                label.LocalStyle.alignment = alignment;
                label.RefreshThemeScope();
                label.RefreshStyle();
            }
        }

        private static void ConfigureChildImages(GameObject control, UiColorReference tint)
        {
            foreach (UiImage image in control.GetComponentsInChildren<UiImage>(true))
            {
                image.LocalStyle.tint = tint;
                image.RefreshThemeScope();
                image.RefreshStyle();
            }
        }

        private static void PrepareButton(GameObject control, string labelText, UiThemeScope scope, UiTheme target, UiColorReference labelColor)
        {
            UiButton button = control.GetComponent<UiButton>();
            button.transition = Selectable.Transition.None;
            UiText label = control.GetComponentInChildren<UiText>();
            label.text = labelText;
            ConfigureChildText(control, labelColor);
            UnityEventTools.AddObjectPersistentListener(button.onClick, scope.SetTheme, target);
        }

        private static T FindStyle<T>(UiTheme theme, Dictionary<UiStyleAssetType, UiStyleRole> roles, UiStyleAssetType type)
            where T : UiBaseStyle
        {
            theme.TryGetStyle(roles[type], out T style);
            return style;
        }

        internal static void SetAuthoredStyle(MonoBehaviour component, UiBaseStyle style)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty("authoredStyle").objectReferenceValue = style;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            if (component is IUiStyledElement styled)
            {
                styled.RefreshThemeScope();
                styled.RefreshStyle();
            }
        }

        private sealed class Palette
        {
            public readonly UiColorToken Surface, Field, Text, Muted, Accent, Hover, Pressed, Disabled, OnAccent;
            public readonly UiSpacingToken Gap;

            public Palette(string folder)
            {
                Surface = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/Surface.asset");
                Field = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/Field.asset");
                Text = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/Text.asset");
                Muted = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/Muted.asset");
                Accent = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/Accent.asset");
                Hover = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/Hover.asset");
                Pressed = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/Pressed.asset");
                Disabled = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/Disabled.asset");
                OnAccent = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>($"{folder}/On Accent.asset");
                Gap = GPUIThemeStudioAssetUtility.CreateToken<UiSpacingToken>($"{folder}/Gap.asset");
            }
        }
    }

    public sealed class GPUIStarterKitAssets
    {
        public UiTheme Light { get; }
        public UiTheme Dark { get; }
        public GameObject Gallery { get; }

        internal GPUIStarterKitAssets(UiTheme light, UiTheme dark, GameObject gallery)
        {
            Light = light;
            Dark = dark;
            Gallery = gallery;
        }
    }
}
