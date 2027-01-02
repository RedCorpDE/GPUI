using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using TMPro.EditorUtilities;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIInspectorTests
    {
        private static IEnumerable<TestCaseData> Inspectors()
        {
            yield return Styled(typeof(UiButton), typeof(UiButtonInspector), typeof(ButtonEditor),
                new[] { "background", "label", "icon" }, new[] { "m_Interactable", "m_Navigation", "m_OnClick" });
            yield return Styled(typeof(UiToggle), typeof(UiToggleInspector), typeof(ToggleEditor),
                new[] { "background", "checkmark", "label" }, new[] { "m_IsOn", "m_Group", "onValueChanged" });
            yield return Styled(typeof(UiSlider), typeof(UiSliderInspector), typeof(SliderEditor),
                new[] { "trackShape", "fillShape", "handleShape" }, new[] { "m_MinValue", "m_MaxValue", "m_Value", "m_OnValueChanged" });
            yield return Styled(typeof(UiInputField), typeof(UiInputFieldInspector), typeof(TMP_InputFieldEditor),
                new[] { "background" }, new[] { "m_TextComponent", "m_Text", "m_Navigation" });
            yield return Styled(typeof(UiDropdown), typeof(UiDropdownInspector), typeof(TMPro.EditorUtilities.DropdownEditor),
                new[] { "background", "arrow", "itemBackground" }, new[] { "m_Template", "m_Value", "m_Options", "m_OnValueChanged" });
            yield return Styled(typeof(UiText), typeof(UiTextInspector), typeof(TMP_EditorPanelUI),
                Array.Empty<string>(), new[] { "m_text", "m_fontAsset", "m_RaycastTarget" });
            yield return Styled(typeof(UiImage), typeof(UiImageInspector), typeof(ImageEditor),
                Array.Empty<string>(), new[] { "m_Sprite", "m_Type", "m_RaycastTarget" });
            yield return Styled(typeof(UiAutoLayout), typeof(UiAutoLayoutInspector), typeof(UnityEditor.Editor),
                new[] { "controlChildWidth", "controlChildHeight", "direction", "gap", "childForceExpandWidth", "childForceExpandHeight", "childScaleWidth", "childScaleHeight", "reverseArrangement", "localStyle.useSeparateGaps", "localStyle.gridCellSize", "localStyle.gridConstraint" }, new[] { "m_Padding", "m_ChildAlignment" });
            yield return Styled(typeof(UiPanel), typeof(UiPanelInspector), typeof(UnityEditor.Editor),
                new[] { "background" }, Array.Empty<string>());
            yield return Styled(typeof(UiProgressBar), typeof(UiProgressBarInspector), typeof(UnityEditor.Editor),
                new[] { "value", "background", "fill", "fillRect", "label" }, Array.Empty<string>());
            yield return new TestCaseData(typeof(UiRectShape), typeof(UiRectShapeInspector), typeof(GraphicEditor),
                new[] { "fillMode", "gradient", "cornerRadius", "border", "segments", "shadow" },
                new[] { "m_Color", "m_Material", "m_RaycastTarget", "m_Maskable" });
            yield return new TestCaseData(typeof(UiShadow), typeof(UiShadowInspector), typeof(GraphicEditor),
                new[] { "definition.color", "definition.offset", "definition.spread", "definition.softness", "cornerRadius", "segments" },
                new[] { "m_Material", "m_Maskable" });
            yield return new TestCaseData(typeof(UiToastView), typeof(UiToastViewInspector), typeof(UnityEditor.Editor),
                new[] { "title", "description", "toneMarker", "dismissButton", "infoColor", "successColor", "warningColor", "dangerColor" },
                Array.Empty<string>());
            yield return new TestCaseData(typeof(UiTab), typeof(UiTabInspector), typeof(UnityEditor.Editor),
                new[] { "key", "panel", "selectedIndicator" }, Array.Empty<string>());
        }

        private static TestCaseData Styled(Type component, Type inspector, Type native,
            string[] references, string[] nativeProperties)
        {
            var fields = new List<string> { "styleMode", "authoredStyle", "localStyle" };
            fields.AddRange(references);
            return new TestCaseData(component, inspector, native, fields.ToArray(), nativeProperties);
        }

        [TestCaseSource(nameof(Inspectors))]
        public void UnitySelectsAnExactGPUIInspectorAndRetainsNativeProperties(Type component, Type inspectorType,
            Type nativeEditor, string[] gpuiFields, string[] nativeFields)
        {
            GameObject first = new GameObject("Inspector First", typeof(RectTransform));
            GameObject second = new GameObject("Inspector Second", typeof(RectTransform));
            first.SetActive(false);
            second.SetActive(false);
            UnityEditor.Editor single = null;
            UnityEditor.Editor multiple = null;
            try
            {
                Component firstControl = first.AddComponent(component);
                Component secondControl = second.AddComponent(component);
                single = UnityEditor.Editor.CreateEditor(firstControl);
                multiple = UnityEditor.Editor.CreateEditor(new Object[] { firstControl, secondControl });

                Assert.That(single, Is.Not.Null);
                Assert.That(single.GetType(), Is.EqualTo(inspectorType));
                Assert.That(multiple.GetType(), Is.EqualTo(inspectorType));
                Assert.That(nativeEditor.IsAssignableFrom(single.GetType()), Is.True);
                Assert.That(multiple.serializedObject.isEditingMultipleObjects, Is.True);
                Assert.That(inspectorType.GetCustomAttribute<CanEditMultipleObjects>(), Is.Not.Null);
                foreach (string field in gpuiFields)
                    Assert.That(single.serializedObject.FindProperty(field), Is.Not.Null, component.Name + "." + field);
                foreach (string field in nativeFields)
                    Assert.That(multiple.serializedObject.FindProperty(field), Is.Not.Null, component.Name + "." + field);
            }
            finally
            {
                if (multiple != null) Object.DestroyImmediate(multiple);
                if (single != null) Object.DestroyImmediate(single);
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
            }
        }

        [TestCase(typeof(UnityEngine.UI.Button), typeof(ButtonEditor))]
        [TestCase(typeof(UnityEngine.UI.Image), typeof(ImageEditor))]
        [TestCase(typeof(TMPro.TMP_InputField), typeof(TMP_InputFieldEditor))]
        public void PlainUnityControlsKeepTheirOriginalInspector(Type component, Type nativeEditor)
        {
            GameObject root = new GameObject("Native control", typeof(RectTransform));
            root.SetActive(false);
            UnityEditor.Editor editor = null;
            try
            {
                editor = UnityEditor.Editor.CreateEditor(root.AddComponent(component));
                Assert.That(editor.GetType(), Is.EqualTo(nativeEditor));
            }
            finally
            {
                if (editor != null) Object.DestroyImmediate(editor);
                Object.DestroyImmediate(root);
            }
        }

        [UnityTest]
        public IEnumerator ButtonInspector_ChangesLocalStyleOnMultipleControlsWithUndo()
        {
            GameObject first = new GameObject("GPUI Button First", typeof(RectTransform), typeof(UiRectShape), typeof(UiButton));
            GameObject second = new GameObject("GPUI Button Second", typeof(RectTransform), typeof(UiRectShape), typeof(UiButton));
            UiButton one = first.GetComponent<UiButton>();
            UiButton two = second.GetComponent<UiButton>();
            UnityEditor.Editor editor = null;
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            bool reverted = false;
            try
            {
                foreach (UiButton button in new[] { one, two })
                {
                    SerializedObject binding = new SerializedObject(button);
                    binding.FindProperty("background").objectReferenceValue = button.GetComponent<UiRectShape>();
                    binding.ApplyModifiedPropertiesWithoutUndo();
                }
                yield return null;
                Color initialOne = one.LocalStyle.normal.background.fillColor.value;
                Color initialTwo = two.LocalStyle.normal.background.fillColor.value;
                editor = UnityEditor.Editor.CreateEditor(new Object[] { one, two });
                Assert.That(editor, Is.TypeOf<UiButtonInspector>());

                SerializedObject serialized = editor.serializedObject;
                serialized.Update();
                serialized.FindProperty("styleMode").enumValueIndex = (int)UiComponentStyleMode.LocalStyle;
                serialized.FindProperty("localStyle.normal.background.fillColor.useToken").boolValue = false;
                serialized.FindProperty("localStyle.normal.background.fillColor.value").colorValue = Color.cyan;
                Assert.That(serialized.ApplyModifiedProperties(), Is.True);
                Undo.FlushUndoRecordObjects();
                yield return null;
                Assert.That(one.GetComponent<UiRectShape>().color, Is.EqualTo(Color.cyan));
                Assert.That(two.GetComponent<UiRectShape>().color, Is.EqualTo(Color.cyan));
                Undo.RevertAllDownToGroup(group);
                reverted = true;
                yield return null;
                Assert.That(one.LocalStyle.normal.background.fillColor.value, Is.EqualTo(initialOne));
                Assert.That(two.LocalStyle.normal.background.fillColor.value, Is.EqualTo(initialTwo));
            }
            finally
            {
                if (!reverted) Undo.RevertAllDownToGroup(group);
                if (editor != null) Object.DestroyImmediate(editor);
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
            }
        }

        [Test]
        public void ButtonInspector_PrefabInstanceKeepsBothGPUIAndNativeOverrides()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIInspectorPrefabTest");
            AssetDatabase.CreateFolder("Assets", System.IO.Path.GetFileName(folder));
            GameObject root = new GameObject("GPUI Button Prefab", typeof(RectTransform), typeof(UiRectShape), typeof(UiButton));
            GameObject instance = null;
            UnityEditor.Editor editor = null;
            try
            {
                UiButton original = root.GetComponent<UiButton>();
                var binding = new SerializedObject(original);
                binding.FindProperty("background").objectReferenceValue = root.GetComponent<UiRectShape>();
                binding.ApplyModifiedPropertiesWithoutUndo();
                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, folder + "/Button.prefab");
                Assert.That(prefab, Is.Not.Null);
                instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                UiButton button = instance.GetComponent<UiButton>();
                editor = UnityEditor.Editor.CreateEditor(button);
                Assert.That(editor, Is.TypeOf<UiButtonInspector>());

                SerializedObject serialized = editor.serializedObject;
                serialized.Update();
                serialized.FindProperty("styleMode").enumValueIndex = (int)UiComponentStyleMode.LocalStyle;
                serialized.FindProperty("localStyle.normal.background.fillColor.value").colorValue = Color.yellow;
                serialized.FindProperty("m_Interactable").boolValue = false;
                Assert.That(serialized.ApplyModifiedProperties(), Is.True);
                serialized.Update();
                Assert.That(serialized.FindProperty("styleMode").prefabOverride, Is.True);
                Assert.That(serialized.FindProperty("m_Interactable").prefabOverride, Is.True);
                Assert.That(button.LocalStyle.normal.background.fillColor.value, Is.EqualTo(Color.yellow));
                Assert.That(button.interactable, Is.False);
                Assert.That(prefab.GetComponent<UiButton>().interactable, Is.True);
                Assert.That(prefab.GetComponent<UiButton>().LocalStyle.normal.background.fillColor.value, Is.Not.EqualTo(Color.yellow));
            }
            finally
            {
                if (editor != null) Object.DestroyImmediate(editor);
                if (instance != null) Object.DestroyImmediate(instance);
                Object.DestroyImmediate(root);
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [Test]
        public void ShadowInspector_AuthoredOffsetUpdatesNativeRectTransform()
        {
            GameObject root = new GameObject("GPUI shadow", typeof(RectTransform), typeof(UiShadow));
            UnityEditor.Editor editor = null;
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            try
            {
                UiShadow shadow = root.GetComponent<UiShadow>();
                editor = UnityEditor.Editor.CreateEditor(shadow);
                Assert.That(editor, Is.TypeOf<UiShadowInspector>());
                editor.serializedObject.FindProperty("definition.offset").vector2Value = new Vector2(17f, -23f);
                editor.serializedObject.ApplyModifiedProperties();
                MethodInfo sync = typeof(UiShadowInspector).GetMethod("ApplyAuthoredOffset",
                    BindingFlags.Static | BindingFlags.NonPublic);
                Assert.That(sync, Is.Not.Null);
                sync.Invoke(null, new object[] { shadow });
                Assert.That(shadow.rectTransform.anchoredPosition, Is.EqualTo(new Vector2(17f, -23f)));
            }
            finally
            {
                Undo.RevertAllDownToGroup(group);
                if (editor != null) Object.DestroyImmediate(editor);
                Object.DestroyImmediate(root);
            }
        }
    }
}
