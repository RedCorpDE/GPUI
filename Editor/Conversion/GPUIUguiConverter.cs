using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIUguiConverter
    {
        public static GPUIUguiConversionReport Analyze(GameObject root, bool includeInactive = true)
        {
            GPUIUguiConversionReport report = new GPUIUguiConversionReport();
            if (root == null)
                return report;

            Component[] components = root.GetComponentsInChildren<Component>(includeInactive);
            for (int i = 0; i < components.Length; i++)
            {
                Component component = components[i];
                if (component == null || component is IGPUIElement || component is GPUILayoutGroup)
                    continue;

                Type targetType = GetTargetType(component);
                if (targetType == null)
                    continue;

                report.Add(new GPUIUguiConversionEntry(
                    component.gameObject,
                    component.GetType().Name,
                    targetType.Name,
                    GPUIUguiConversionStatus.Supported,
                    "Supported for GPUI conversion preview."));
            }

            return report;
        }

        public static GPUIUguiConversionReport Convert(GameObject root, bool includeInactive = true)
        {
            GPUIUguiConversionReport report = new GPUIUguiConversionReport();
            if (root == null)
                return report;

            Component[] components = root.GetComponentsInChildren<Component>(includeInactive);
            for (int i = 0; i < components.Length; i++)
            {
                Component component = components[i];
                if (component == null || component is IGPUIElement || component is GPUILayoutGroup)
                    continue;

                ConvertComponent(component, report);
            }

            return report;
        }

        private static void ConvertComponent(Component source, GPUIUguiConversionReport report)
        {
            if (source is Button button)
            {
                ConvertButton(button, report);
            }
            else if (source is Toggle toggle)
            {
                ConvertToggle(toggle, report);
            }
            else if (source is Slider slider)
            {
                ConvertSlider(slider, report);
            }
            else if (source is TMP_InputField inputField)
            {
                ConvertInputField(inputField, report);
            }
            else if (source is TMP_Dropdown dropdown)
            {
                ConvertDropdown(dropdown, report);
            }
            else if (source is ScrollRect scrollRect)
            {
                ConvertScrollView(scrollRect, report);
            }
            else if (source is TextMeshProUGUI text)
            {
                ConvertText(text, report);
            }
            else if (source is Image image)
            {
                ConvertImage(image, report);
            }
            else if (source is HorizontalLayoutGroup horizontal)
            {
                ConvertLayout(horizontal, GPUILayoutMode.Horizontal, report);
            }
            else if (source is VerticalLayoutGroup vertical)
            {
                ConvertLayout(vertical, GPUILayoutMode.Vertical, report);
            }
        }

        private static void ConvertImage(Image source, GPUIUguiConversionReport report)
        {
            GPUIImage target = AddOrGet<GPUIImage>(source.gameObject, report, source, nameof(GPUIImage));
            if (target == null)
                return;

            target.sprite = source.sprite;
            target.overrideSprite = source.overrideSprite;
            target.type = source.type;
            target.preserveAspect = source.preserveAspect;
            target.fillCenter = source.fillCenter;
            target.fillMethod = source.fillMethod;
            target.fillAmount = source.fillAmount;
            target.fillClockwise = source.fillClockwise;
            target.fillOrigin = source.fillOrigin;
            CopyGraphic(source, target);
            AddConverted(report, source, target, "Copied image sprite, material, raycast, color, and fill settings.");
        }

        private static void ConvertText(TextMeshProUGUI source, GPUIUguiConversionReport report)
        {
            GPUIText target = AddOrGet<GPUIText>(source.gameObject, report, source, nameof(GPUIText));
            if (target == null)
                return;

            target.text = source.text;
            target.font = source.font;
            target.fontSize = source.fontSize;
            target.fontStyle = source.fontStyle;
            target.alignment = source.alignment;
            target.enableWordWrapping = source.enableWordWrapping;
            target.overflowMode = source.overflowMode;
            target.color = source.color;
            target.raycastTarget = source.raycastTarget;
            AddConverted(report, source, target, "Copied TMP text content, font, alignment, wrapping, raycast, and color settings.");
        }

        private static void ConvertButton(Button source, GPUIUguiConversionReport report)
        {
            GPUIButton target = AddOrGet<GPUIButton>(source.gameObject, report, source, nameof(GPUIButton));
            if (target == null)
                return;

            CopySelectable(source, target);
            target.onClick = source.onClick;
            AddConverted(report, source, target, "Copied selectable settings, target graphic, navigation, interactability, and click event.");
        }

        private static void ConvertToggle(Toggle source, GPUIUguiConversionReport report)
        {
            GPUIToggle target = AddOrGet<GPUIToggle>(source.gameObject, report, source, nameof(GPUIToggle));
            if (target == null)
                return;

            CopySelectable(source, target);
            target.isOn = source.isOn;
            target.toggleTransition = source.toggleTransition;
            target.graphic = source.graphic;
            target.group = source.group;
            target.onValueChanged = source.onValueChanged;
            AddConverted(report, source, target, "Copied selectable settings, toggle state, graphic, group, and value-changed event.");
        }

        private static void ConvertSlider(Slider source, GPUIUguiConversionReport report)
        {
            GPUISlider target = AddOrGet<GPUISlider>(source.gameObject, report, source, nameof(GPUISlider));
            if (target == null)
                return;

            CopySelectable(source, target);
            target.direction = source.direction;
            target.minValue = source.minValue;
            target.maxValue = source.maxValue;
            target.wholeNumbers = source.wholeNumbers;
            target.value = source.value;
            target.fillRect = source.fillRect;
            target.handleRect = source.handleRect;
            target.onValueChanged = source.onValueChanged;
            AddConverted(report, source, target, "Copied selectable settings, range, value, fill/handle rects, and value-changed event.");
        }

        private static void ConvertInputField(TMP_InputField source, GPUIUguiConversionReport report)
        {
            GPUIInputField target = AddOrGet<GPUIInputField>(source.gameObject, report, source, nameof(GPUIInputField));
            if (target == null)
                return;

            CopySelectable(source, target);
            target.text = source.text;
            target.textComponent = source.textComponent;
            target.placeholder = source.placeholder;
            target.characterLimit = source.characterLimit;
            target.contentType = source.contentType;
            target.lineType = source.lineType;
            target.inputType = source.inputType;
            target.keyboardType = source.keyboardType;
            target.onValueChanged = source.onValueChanged;
            target.onSubmit = source.onSubmit;
            target.onEndEdit = source.onEndEdit;
            AddConverted(report, source, target, "Copied selectable settings, TMP field references, text constraints, and edit events.");
        }

        private static void ConvertDropdown(TMP_Dropdown source, GPUIUguiConversionReport report)
        {
            GPUIDropdown target = AddOrGet<GPUIDropdown>(source.gameObject, report, source, nameof(GPUIDropdown));
            if (target == null)
                return;

            CopySelectable(source, target);
            target.template = source.template;
            target.captionText = source.captionText;
            target.captionImage = source.captionImage;
            target.itemText = source.itemText;
            target.itemImage = source.itemImage;
            target.options = new List<TMP_Dropdown.OptionData>(source.options);
            target.value = source.value;
            target.onValueChanged = source.onValueChanged;
            AddConverted(report, source, target, "Copied selectable settings, TMP dropdown references, options, value, and value-changed event.");
        }

        private static void ConvertScrollView(ScrollRect source, GPUIUguiConversionReport report)
        {
            GPUIScrollView target = AddOrGet<GPUIScrollView>(source.gameObject, report, source, nameof(GPUIScrollView));
            if (target == null)
                return;

            target.content = source.content;
            target.viewport = source.viewport;
            target.horizontal = source.horizontal;
            target.vertical = source.vertical;
            target.movementType = source.movementType;
            target.elasticity = source.elasticity;
            target.inertia = source.inertia;
            target.decelerationRate = source.decelerationRate;
            target.scrollSensitivity = source.scrollSensitivity;
            target.horizontalScrollbar = source.horizontalScrollbar;
            target.verticalScrollbar = source.verticalScrollbar;
            target.horizontalScrollbarVisibility = source.horizontalScrollbarVisibility;
            target.verticalScrollbarVisibility = source.verticalScrollbarVisibility;
            target.horizontalScrollbarSpacing = source.horizontalScrollbarSpacing;
            target.verticalScrollbarSpacing = source.verticalScrollbarSpacing;
            target.onValueChanged = source.onValueChanged;
            AddConverted(report, source, target, "Copied scroll references, axes, movement, scrollbar settings, and value-changed event.");
        }

        private static void ConvertLayout(HorizontalOrVerticalLayoutGroup source, GPUILayoutMode mode, GPUIUguiConversionReport report)
        {
            GPUILayoutGroup target = AddOrGet<GPUILayoutGroup>(source.gameObject, report, source, nameof(GPUILayoutGroup));
            if (target == null)
                return;

            target.Mode = mode;
            target.padding = new RectOffset(source.padding.left, source.padding.right, source.padding.top, source.padding.bottom);
            float gap = source.spacing;
            target.Spacing = new Vector2(gap, gap);
            target.childAlignment = source.childAlignment;
            AddConverted(report, source, target, "Copied padding, spacing, alignment, and mapped orientation.");
        }

        private static T AddOrGet<T>(GameObject gameObject, GPUIUguiConversionReport report, Component source, string targetName)
            where T : Component
        {
            T existing = gameObject.GetComponent<T>();
            if (existing != null)
            {
                report.Add(new GPUIUguiConversionEntry(
                    gameObject,
                    source.GetType().Name,
                    targetName,
                    GPUIUguiConversionStatus.Skipped,
                    "Target GPUI component already exists.",
                    existing));
                return null;
            }

            return Undo.AddComponent<T>(gameObject);
        }

        private static void CopyGraphic(Graphic source, Graphic target)
        {
            target.color = source.color;
            target.material = source.material;
            target.raycastTarget = source.raycastTarget;
            target.raycastPadding = source.raycastPadding;
            if (source is MaskableGraphic sourceMaskable && target is MaskableGraphic targetMaskable)
                targetMaskable.maskable = sourceMaskable.maskable;
        }

        private static void CopySelectable(Selectable source, Selectable target)
        {
            target.interactable = source.interactable;
            target.transition = source.transition;
            target.colors = source.colors;
            target.spriteState = source.spriteState;
            target.animationTriggers = source.animationTriggers;
            target.navigation = source.navigation;
            target.targetGraphic = source.targetGraphic;
        }

        private static Type GetTargetType(Component component)
        {
            if (component is Button)
                return typeof(GPUIButton);
            if (component is Toggle)
                return typeof(GPUIToggle);
            if (component is Slider)
                return typeof(GPUISlider);
            if (component is TMP_InputField)
                return typeof(GPUIInputField);
            if (component is TMP_Dropdown)
                return typeof(GPUIDropdown);
            if (component is ScrollRect)
                return typeof(GPUIScrollView);
            if (component is TextMeshProUGUI)
                return typeof(GPUIText);
            if (component is Image)
                return typeof(GPUIImage);
            if (component is HorizontalLayoutGroup || component is VerticalLayoutGroup)
                return typeof(GPUILayoutGroup);

            return null;
        }

        private static void AddConverted(GPUIUguiConversionReport report, Component source, Component target, string message)
        {
            report.Add(new GPUIUguiConversionEntry(
                source.gameObject,
                source.GetType().Name,
                target.GetType().Name,
                GPUIUguiConversionStatus.Converted,
                message,
                target));
        }
    }

    public sealed class GPUIUguiConversionReport
    {
        private readonly List<GPUIUguiConversionEntry> entries = new List<GPUIUguiConversionEntry>();

        public IReadOnlyList<GPUIUguiConversionEntry> Entries => entries;
        public int SupportedCount { get; private set; }
        public int ConvertedCount { get; private set; }
        public int SkippedCount { get; private set; }

        public void Add(GPUIUguiConversionEntry entry)
        {
            entries.Add(entry);
            switch (entry.Status)
            {
                case GPUIUguiConversionStatus.Converted:
                    ConvertedCount++;
                    break;
                case GPUIUguiConversionStatus.Skipped:
                    SkippedCount++;
                    break;
                case GPUIUguiConversionStatus.Supported:
                    SupportedCount++;
                    break;
            }
        }
    }

    public readonly struct GPUIUguiConversionEntry
    {
        public GPUIUguiConversionEntry(
            GameObject gameObject,
            string sourceType,
            string targetType,
            GPUIUguiConversionStatus status,
            string message,
            Component convertedComponent = null)
        {
            GameObject = gameObject;
            SourceType = sourceType;
            TargetType = targetType;
            Status = status;
            Message = message;
            ConvertedComponent = convertedComponent;
        }

        public GameObject GameObject { get; }
        public string SourceType { get; }
        public string TargetType { get; }
        public GPUIUguiConversionStatus Status { get; }
        public string Message { get; }
        public Component ConvertedComponent { get; }
    }

    public enum GPUIUguiConversionStatus
    {
        Supported,
        Converted,
        Skipped
    }
}
