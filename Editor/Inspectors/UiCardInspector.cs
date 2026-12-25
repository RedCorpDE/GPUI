using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiCard))]
    public sealed class UiCardInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            UiCard card = (UiCard)target;
            if (!card.HasValidRegions)
            {
                EditorGUILayout.HelpBox("Assign three distinct direct children in Header, Content, Footer order. Content needs a LayoutElement. Use the Card creation menu for a ready-to-edit hierarchy.", MessageType.Warning);
                return;
            }

            bool next = EditorGUILayout.Toggle("Footer at bottom", card.FooterBottom);
            if (next != card.FooterBottom)
            {
                LayoutElement sizing = card.Content.GetComponent<LayoutElement>();
                Undo.RecordObject(sizing, "Change GPUI Card Footer Alignment");
                card.SetFooterBottom(next);
                PrefabUtility.RecordPrefabInstancePropertyModifications(sizing);
            }
        }
    }
}
