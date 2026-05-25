using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public enum GPUIAtomicElementKind
    {
        Panel,
        Text,
        Image,
        Button,
        Toggle,
        ProgressBar
    }

    public static class GPUIAtomicElementFactory
    {
        public static GameObject Create(GPUIAtomicElementKind kind, Transform parent = null)
        {
            switch (kind)
            {
                case GPUIAtomicElementKind.Text:
                    return CreateText(parent);
                case GPUIAtomicElementKind.Image:
                    return CreateImage(parent);
                case GPUIAtomicElementKind.Button:
                    return CreateButton(parent);
                case GPUIAtomicElementKind.Toggle:
                    return CreateToggle(parent);
                case GPUIAtomicElementKind.ProgressBar:
                    return CreateProgressBar(parent);
                default:
                    return CreatePanel(parent);
            }
        }

        public static GameObject CreatePanel(Transform parent = null)
        {
            GameObject root = CreateRoot("GPUI Panel", parent, new Vector2(240f, 120f));
            GPUIShapeRect shape = root.AddComponent<GPUIShapeRect>();
            shape.ApplyAppearance(Surface(new Color32(42, 46, 56, 255), 8f), null);
            GPUIPanel panel = root.AddComponent<GPUIPanel>();
            SetPrivate(panel, "localAppearance", Surface(new Color32(42, 46, 56, 255), 8f));
            panel.RefreshAppearance(null);
            return root;
        }

        public static GameObject CreateText(Transform parent = null)
        {
            GameObject root = CreateRoot("GPUI Text", parent, new Vector2(180f, 32f));
            GPUIText text = root.AddComponent<GPUIText>();
            text.text = "GPUI Text";
            text.fontSize = 18f;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.color = new Color32(244, 246, 251, 255);
            SetPrivate(text, "localAppearance", Detail(new Color32(244, 246, 251, 255)));
            text.RefreshAppearance(null);
            return root;
        }

        public static GameObject CreateImage(Transform parent = null)
        {
            GameObject root = CreateRoot("GPUI Image", parent, new Vector2(96f, 96f));
            GPUIImage image = root.AddComponent<GPUIImage>();
            image.color = new Color32(84, 132, 255, 255);
            SetPrivate(image, "localAppearance", Background(new Color32(84, 132, 255, 255)));
            image.RefreshAppearance(null);
            return root;
        }

        public static GameObject CreateButton(Transform parent = null)
        {
            GameObject root = CreateRoot("GPUI Button", parent, new Vector2(160f, 44f));
            GPUIShapeRect background = root.AddComponent<GPUIShapeRect>();
            GPUIButton button = root.AddComponent<GPUIButton>();
            TMP_Text label = CreateLabel("Label", root.transform, "Button", TextAlignmentOptions.Center);

            GPUISelectableAppearanceData states = Selectable(new Color32(63, 100, 230, 255), new Color32(255, 255, 255, 255), 8f);
            background.ApplyAppearance(states.Normal, null);
            button.Background = background;
            button.Label = label;
            button.targetGraphic = background;
            SetPrivate(button, "localAppearance", states);
            button.RefreshAppearance(null);
            return root;
        }

        public static GameObject CreateToggle(Transform parent = null)
        {
            GameObject root = CreateRoot("GPUI Toggle", parent, new Vector2(180f, 36f));
            GPUIShapeRect background = root.AddComponent<GPUIShapeRect>();
            GPUIToggle toggle = root.AddComponent<GPUIToggle>();
            GameObject checkObject = CreateRoot("Checkmark", root.transform, new Vector2(18f, 18f));
            GPUIShapeRect checkmark = checkObject.AddComponent<GPUIShapeRect>();
            TMP_Text label = CreateLabel("Label", root.transform, "Toggle", TextAlignmentOptions.MidlineLeft);
            RectTransform labelRect = (RectTransform)label.transform;
            labelRect.anchorMin = new Vector2(0f, 0f);
            labelRect.anchorMax = new Vector2(1f, 1f);
            labelRect.offsetMin = new Vector2(32f, 0f);
            labelRect.offsetMax = Vector2.zero;

            GPUISelectableAppearanceData states = Selectable(new Color32(44, 48, 56, 255), new Color32(244, 246, 251, 255), 6f);
            GPUIVisualAppearanceData checkAppearance = Surface(new Color32(84, 132, 255, 255), 4f);
            background.ApplyAppearance(states.Normal, null);
            checkmark.ApplyAppearance(checkAppearance, null);
            toggle.Background = background;
            toggle.Checkmark = checkmark;
            toggle.Label = label;
            toggle.targetGraphic = background;
            toggle.graphic = checkmark;
            SetPrivate(toggle, "localAppearance", states);
            SetPrivate(toggle, "localCheckmarkAppearance", checkAppearance);
            toggle.RefreshAppearance(null);
            return root;
        }

        public static GameObject CreateProgressBar(Transform parent = null)
        {
            GameObject root = CreateRoot("GPUI Progress Bar", parent, new Vector2(220f, 18f));
            GPUIShapeRect track = root.AddComponent<GPUIShapeRect>();
            GameObject fillObject = CreateRoot("Fill", root.transform, new Vector2(220f, 18f));
            GPUIShapeRect fill = fillObject.AddComponent<GPUIShapeRect>();
            GPUIProgressBar progress = root.AddComponent<GPUIProgressBar>();
            GPUIVisualAppearanceData trackAppearance = Surface(new Color32(34, 37, 45, 255), 9f);
            GPUIVisualAppearanceData fillAppearance = Surface(new Color32(84, 132, 255, 255), 9f);
            track.ApplyAppearance(trackAppearance, null);
            fill.ApplyAppearance(fillAppearance, null);
            progress.Track = track;
            progress.Fill = fill;
            progress.Value = 0.5f;
            SetPrivate(progress, "localTrackAppearance", trackAppearance);
            SetPrivate(progress, "localFillAppearance", fillAppearance);
            progress.RefreshAppearance(null);
            return root;
        }

        private static TMP_Text CreateLabel(string name, Transform parent, string text, TextAlignmentOptions alignment)
        {
            GameObject labelObject = CreateRoot(name, parent, Vector2.zero);
            RectTransform rect = (RectTransform)labelObject.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            TMP_Text label = labelObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = 16f;
            label.color = Color.white;
            label.alignment = alignment;
            label.raycastTarget = false;
            return label;
        }

        private static GameObject CreateRoot(string name, Transform parent, Vector2 size)
        {
            GameObject root = new GameObject(name, typeof(RectTransform));
            RectTransform rect = (RectTransform)root.transform;
            rect.sizeDelta = size;
            if (parent != null)
                rect.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(root, "Create " + name);
            return root;
        }

        private static GPUISelectableAppearanceData Selectable(Color fill, Color detail, float radius)
        {
            GPUIVisualAppearanceData normal = Surface(fill, radius);
            normal.Details = Detail(detail);

            GPUISelectableAppearanceData states = new GPUISelectableAppearanceData
            {
                Normal = normal,
                Highlighted = Surface(Color.Lerp(fill, Color.white, 0.08f), radius),
                Pressed = Surface(Color.Lerp(fill, Color.black, 0.12f), radius),
                Selected = Surface(Color.Lerp(fill, Color.white, 0.14f), radius),
                Disabled = Surface(new Color(fill.r, fill.g, fill.b, 0.45f), radius)
            };
            states.Highlighted.Details = Detail(detail);
            states.Pressed.Details = Detail(detail);
            states.Selected.Details = Detail(detail);
            states.Disabled.Details = Detail(new Color(detail.r, detail.g, detail.b, 0.45f));
            return states;
        }

        private static GPUIVisualAppearanceData Surface(Color fill, float radius)
        {
            return new GPUIVisualAppearanceData
            {
                Background = Background(fill),
                Shape = new GPUIShapeAppearance
                {
                    Radius = Literal(radius),
                    CornerSegments = Literal(8f)
                }
            };
        }

        private static GPUIBackgroundAppearance Background(Color fill)
        {
            return new GPUIBackgroundAppearance
            {
                Fill = new GPUIColorValue
                {
                    Source = GPUITokenValueSource.Literal,
                    Literal = fill
                }
            };
        }

        private static GPUIDetailAppearance Detail(Color color)
        {
            GPUIColorValue value = new GPUIColorValue
            {
                Source = GPUITokenValueSource.Literal,
                Literal = color
            };
            return new GPUIDetailAppearance
            {
                Detail = value,
                Text = value,
                Icon = value,
                Typography = GPUITypographyToken.Body
            };
        }

        private static GPUIFloatValue Literal(float value)
        {
            return new GPUIFloatValue
            {
                Source = GPUITokenValueSource.Literal,
                Literal = value
            };
        }

        private static void SetPrivate(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field?.SetValue(target, value);
            if (target is Object unityObject)
                EditorUtility.SetDirty(unityObject);
        }
    }
}
