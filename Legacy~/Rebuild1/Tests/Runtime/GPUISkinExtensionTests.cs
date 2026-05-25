using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUISkinExtensionTests
    {
        [Test]
        public void Button_WithBaseComponentSkin_AppliesBackgroundAndContentColor()
        {
            GameObject root = new GameObject("Button", typeof(RectTransform));
            GameObject labelObject = new GameObject("Label", typeof(RectTransform));

            try
            {
                labelObject.transform.SetParent(root.transform);
                GPUIShapeRect background = root.AddComponent<GPUIShapeRect>();
                TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
                GPUIButton button = root.AddComponent<GPUIButton>();
                SetField(button, "background", background);
                SetField(button, "label", label);

                GPUIComponentSkin skin = ScriptableObject.CreateInstance<GPUIComponentSkin>();
                skin.backgroundShape = Shape(Color.red);
                skin.contentColors = Colors(Color.green);
                button.SkinAsset = skin;

                button.ApplySkin();

                Assert.AreEqual(Color.red, background.FillColor);
                Assert.AreEqual(Color.green, label.color);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ButtonSkin_InheritsBaseContentButOverridesTextColor()
        {
            GPUIComponentSkin parent = ScriptableObject.CreateInstance<GPUIComponentSkin>();
            parent.contentColors = Colors(Color.yellow);

            GPUIButtonSkin button = ScriptableObject.CreateInstance<GPUIButtonSkin>();
            button.inheritsFrom = parent;
            button.overrideContentColors = false;
            button.overrideTextColors = true;
            button.textColors = Colors(Color.blue);

            Assert.AreEqual(Color.yellow, button.GetContentColor(GPUIState.Normal));
            Assert.AreEqual(Color.blue, button.GetTextColor(GPUIState.Normal));
        }

        [Test]
        public void InputSkin_InheritsBaseBackgroundAndAppliesTextFields()
        {
            GameObject root = new GameObject("Input", typeof(RectTransform));
            GameObject textObject = new GameObject("Text", typeof(RectTransform));
            GameObject placeholderObject = new GameObject("Placeholder", typeof(RectTransform));

            try
            {
                textObject.transform.SetParent(root.transform);
                placeholderObject.transform.SetParent(root.transform);
                GPUIShapeRect background = root.AddComponent<GPUIShapeRect>();
                TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
                TextMeshProUGUI placeholder = placeholderObject.AddComponent<TextMeshProUGUI>();
                GPUIInputField input = root.AddComponent<GPUIInputField>();
                SetField(input, "background", background);
                SetField(input, "text", text);
                SetField(input, "placeholder", placeholder);

                GPUIComponentSkin parent = ScriptableObject.CreateInstance<GPUIComponentSkin>();
                parent.backgroundShape = Shape(Color.red);
                GPUITextSkin textSkin = ScriptableObject.CreateInstance<GPUITextSkin>();
                textSkin.color = Color.cyan;
                textSkin.size = 22f;
                GPUIInputSkin skin = ScriptableObject.CreateInstance<GPUIInputSkin>();
                skin.inheritsFrom = parent;
                skin.text = textSkin;
                skin.placeholderColor = Color.magenta;
                input.SkinAsset = skin;

                input.ApplySkin();

                Assert.AreEqual(Color.red, background.FillColor);
                Assert.AreEqual(Color.cyan, text.color);
                Assert.AreEqual(Color.magenta, placeholder.color);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void WindowSkin_InheritsBaseBackgroundAndAppliesWindowExtras()
        {
            GameObject root = new GameObject("Window", typeof(RectTransform));
            GameObject titleObject = new GameObject("Title", typeof(RectTransform));
            GameObject backdropObject = new GameObject("Backdrop", typeof(RectTransform));

            try
            {
                titleObject.transform.SetParent(root.transform);
                backdropObject.transform.SetParent(root.transform);
                GPUIShapeRect background = root.AddComponent<GPUIShapeRect>();
                GPUIShapeRect backdrop = backdropObject.AddComponent<GPUIShapeRect>();
                TextMeshProUGUI title = titleObject.AddComponent<TextMeshProUGUI>();
                GPUIWindow window = root.AddComponent<GPUIWindow>();
                SetField(window, "background", background);
                SetField(window, "titleLabel", title);
                SetField(window, "backdrop", backdrop);

                GPUIComponentSkin parent = ScriptableObject.CreateInstance<GPUIComponentSkin>();
                parent.backgroundShape = Shape(Color.red);
                GPUITextSkin titleSkin = ScriptableObject.CreateInstance<GPUITextSkin>();
                titleSkin.color = Color.green;
                titleSkin.size = 30f;
                GPUIWindowSkin skin = ScriptableObject.CreateInstance<GPUIWindowSkin>();
                skin.inheritsFrom = parent;
                skin.titleText = titleSkin;
                skin.backdropShape = Shape(Color.black);
                window.SkinAsset = skin;

                window.ApplySkin();

                Assert.AreEqual(Color.red, background.FillColor);
                Assert.AreEqual(Color.green, title.color);
                Assert.AreEqual(Color.black, backdrop.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static GPUIShapeStyle Shape(Color color)
        {
            GPUIShapeStyle shape = ScriptableObject.CreateInstance<GPUIShapeStyle>();
            shape.fillColors = Colors(color);
            return shape;
        }

        private static GPUIStateColorSet Colors(Color color)
        {
            return new GPUIStateColorSet
            {
                normal = color,
                hover = color,
                pressed = color,
                selected = color,
                focused = color,
                disabled = color,
                loading = color,
                error = color,
                success = color,
                warning = color
            };
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = null;
            System.Type type = target.GetType();
            while (type != null && field == null)
            {
                field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
                type = type.BaseType;
            }

            Assert.IsNotNull(field, fieldName);
            field.SetValue(target, value);
        }
    }
}
