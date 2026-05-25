using UnityEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIConversionTools
    {
        [MenuItem("CONTEXT/HorizontalLayoutGroup/Convert to GPUI Flex Layout")]
        public static void ConvertHorizontal(MenuCommand command)
        {
            ConvertLayout(command.context as HorizontalLayoutGroup, GPUIFlexDirection.Row);
        }

        [MenuItem("CONTEXT/VerticalLayoutGroup/Convert to GPUI Flex Layout")]
        public static void ConvertVertical(MenuCommand command)
        {
            ConvertLayout(command.context as VerticalLayoutGroup, GPUIFlexDirection.Column);
        }

        private static void ConvertLayout(HorizontalOrVerticalLayoutGroup source, GPUIFlexDirection direction)
        {
            if (source == null)
                return;

            GameObject go = source.gameObject;
            Undo.RegisterCompleteObjectUndo(go, "Convert to GPUI Flex Layout");

            RectOffset oldPadding = new RectOffset(source.padding.left, source.padding.right, source.padding.top, source.padding.bottom);
            float spacing = source.spacing;

            Object.DestroyImmediate(source);
            GPUIFlexLayoutGroup flex = Undo.AddComponent<GPUIFlexLayoutGroup>(go);
            flex.Direction = direction;
            flex.MainGap = spacing;
            flex.padding = oldPadding;
            EditorUtility.SetDirty(go);
        }

        [MenuItem("CONTEXT/Button/Convert to GPUI Button")]
        public static void ConvertButton(MenuCommand command)
        {
            Button source = command.context as Button;
            if (source == null)
                return;

            GameObject go = source.gameObject;
            Undo.RegisterCompleteObjectUndo(go, "Convert to GPUI Button");

            Graphic targetGraphic = source.targetGraphic;
            Object.DestroyImmediate(source);
            GPUIShapeRect shape = go.GetComponent<GPUIShapeRect>();
            if (shape == null)
                shape = Undo.AddComponent<GPUIShapeRect>(go);

            GPUIButton button = Undo.AddComponent<GPUIButton>(go);
            button.targetGraphic = shape != null ? shape : targetGraphic;
            EditorUtility.SetDirty(go);
        }

        [MenuItem("CONTEXT/Image/Convert to GPUI Shape Rect")]
        public static void ConvertImage(MenuCommand command)
        {
            Image source = command.context as Image;
            if (source == null)
                return;

            GameObject go = source.gameObject;
            Color color = source.color;
            Undo.RegisterCompleteObjectUndo(go, "Convert to GPUI Shape Rect");
            Object.DestroyImmediate(source);
            GPUIShapeRect shape = Undo.AddComponent<GPUIShapeRect>(go);
            shape.FillColor = color;
            EditorUtility.SetDirty(go);
        }

        [MenuItem("CONTEXT/TextMeshProUGUI/Convert to GPUI Text")]
        public static void ConvertText(MenuCommand command)
        {
            TextMeshProUGUI source = command.context as TextMeshProUGUI;
            if (source == null)
                return;

            GameObject go = source.gameObject;
            Undo.RegisterCompleteObjectUndo(go, "Convert to GPUI Text");
            GPUIText gpuiText = go.GetComponent<GPUIText>();
            if (gpuiText == null)
                gpuiText = Undo.AddComponent<GPUIText>(go);
            gpuiText.TextTarget = source;
            gpuiText.Value = source.text;
            EditorUtility.SetDirty(go);
        }
    }
}
