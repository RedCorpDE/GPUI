using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIAdvancedComponentTests
    {
        [Test]
        public void ProgressBar_ValueUpdatesFillAnchorsAndFallsBackToPrimarySkin()
        {
            GameObject root = new GameObject("Progress", typeof(RectTransform));
            GameObject fillObject = new GameObject("Fill", typeof(RectTransform));

            try
            {
                fillObject.transform.SetParent(root.transform);
                GPUIShapeRect track = root.AddComponent<GPUIShapeRect>();
                GPUIShapeRect fill = fillObject.AddComponent<GPUIShapeRect>();
                GPUIProgressBar progress = root.AddComponent<GPUIProgressBar>();
                GPUIComponentSkin skin = ComponentSkin(Color.red);
                progress.SkinAsset = skin;
                SetField(progress, "track", track);
                SetField(progress, "fill", fill);
                SetField(progress, "fillTransform", fillObject.GetComponent<RectTransform>());

                progress.Value = 0.35f;
                progress.ApplySkin();

                Assert.AreEqual(0.35f, fillObject.GetComponent<RectTransform>().anchorMax.x, 0.001f);
                Assert.AreEqual(Color.red, track.FillColor);
                Assert.AreEqual(Color.red, fill.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Slider_UsesPrimarySkinForTrackAndFillWhenSecondarySkinsAreMissing()
        {
            GameObject root = new GameObject("Slider", typeof(RectTransform));
            GameObject fillObject = new GameObject("Fill", typeof(RectTransform));

            try
            {
                fillObject.transform.SetParent(root.transform);
                Slider slider = root.AddComponent<Slider>();
                GPUIShapeRect track = root.AddComponent<GPUIShapeRect>();
                GPUIShapeRect fill = fillObject.AddComponent<GPUIShapeRect>();
                GPUISlider gpuiSlider = root.AddComponent<GPUISlider>();
                gpuiSlider.SkinAsset = ComponentSkin(Color.blue);
                SetField(gpuiSlider, "slider", slider);
                SetField(gpuiSlider, "track", track);
                SetField(gpuiSlider, "fill", fill);

                gpuiSlider.ApplySkin();

                Assert.AreSame(track, slider.targetGraphic);
                Assert.AreEqual(Color.blue, track.FillColor);
                Assert.AreEqual(Color.blue, fill.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Tabs_SelectsPanelAndUpdatesSelectedIndex()
        {
            GameObject root = new GameObject("Tabs", typeof(RectTransform));

            try
            {
                GPUTabs tabs = root.AddComponent<GPUTabs>();
                GPUTab first = CreateTab(root, "One");
                GPUTab second = CreateTab(root, "Two");
                GameObject firstPanel = new GameObject("Panel One");
                GameObject secondPanel = new GameObject("Panel Two");
                SetField(first, "panel", firstPanel);
                SetField(second, "panel", secondPanel);
                SetField(first, "tabs", tabs);
                SetField(second, "tabs", tabs);
                SetField(tabs, "tabs", new[] { first, second });

                tabs.Select(1);

                Assert.AreEqual(1, tabs.SelectedIndex);
                Assert.IsFalse(firstPanel.activeSelf);
                Assert.IsTrue(secondPanel.activeSelf);
                Object.DestroyImmediate(firstPanel);
                Object.DestroyImmediate(secondPanel);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void WindowTooltipToastAndContextMenu_ShowHideWithoutHierarchyChanges()
        {
            GameObject root = new GameObject("Visibility", typeof(RectTransform));

            try
            {
                CanvasGroup windowGroup = root.AddComponent<CanvasGroup>();
                GPUIWindow window = root.AddComponent<GPUIWindow>();
                SetField(window, "canvasGroup", windowGroup);

                window.Open();
                Assert.IsTrue(window.IsOpen);
                window.Close();
                Assert.AreEqual(0f, windowGroup.alpha);

                AssertVisibilityComponent<GPUTooltip>(root, tooltip => tooltip.Show("Tip"), tooltip => tooltip.Hide());
                AssertVisibilityComponent<GPUIToast>(root, toast => toast.Show("Toast", 0f), toast => toast.Hide());
                AssertVisibilityComponent<GPUIContextMenu>(root, menu => menu.ShowAt(Vector2.one), menu => menu.Hide());
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void SafeAreaPanel_ApplyDoesNotThrow()
        {
            GameObject root = new GameObject("Safe Area", typeof(RectTransform));
            try
            {
                GPUISafeAreaPanel safeArea = root.AddComponent<GPUISafeAreaPanel>();
                SetField(safeArea, "target", root.GetComponent<RectTransform>());
                Assert.DoesNotThrow(safeArea.Apply);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static void AssertVisibilityComponent<T>(GameObject parent, System.Action<T> show, System.Action<T> hide)
            where T : Component
        {
            GameObject go = new GameObject(typeof(T).Name, typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(parent.transform);
            T component = go.AddComponent<T>();
            SetField(component, "canvasGroup", go.GetComponent<CanvasGroup>());

            show(component);
            Assert.AreEqual(1f, go.GetComponent<CanvasGroup>().alpha);
            hide(component);
            Assert.AreEqual(0f, go.GetComponent<CanvasGroup>().alpha);
        }

        private static GPUTab CreateTab(GameObject parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent.transform);
            return go.AddComponent<GPUTab>();
        }

        private static GPUIComponentSkin ComponentSkin(Color color)
        {
            GPUIShapeStyle shape = ScriptableObject.CreateInstance<GPUIShapeStyle>();
            shape.fillColors = Colors(color);
            GPUIComponentSkin skin = ScriptableObject.CreateInstance<GPUIComponentSkin>();
            skin.backgroundShape = shape;
            skin.contentColors = Colors(Color.white);
            return skin;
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
