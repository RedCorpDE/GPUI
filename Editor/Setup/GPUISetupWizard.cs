using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUISetupWizard : EditorWindow
    {
        private string outputFolder = "Assets/GPUI/Default";

        [MenuItem("Tools/GPUI/Setup Wizard")]
        public static void Open()
        {
            GetWindow<GPUISetupWizard>("GPUI Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("GPUI Setup", EditorStyles.boldLabel);

            if (GUILayout.Button("Create GPUI Canvas"))
                CreateCanvas();

            if (GUILayout.Button("Create EventSystem If Needed"))
                CreateEventSystem();

            EditorGUILayout.Space(8f);
            outputFolder = EditorGUILayout.TextField("Default Assets Folder", outputFolder);
            using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(outputFolder) || !outputFolder.StartsWith("Assets/")))
            {
                if (GUILayout.Button("Create Default Palette Assets"))
                    CreateDefaultAssets(outputFolder);
            }
        }

        private static void CreateCanvas()
        {
            GameObject canvasObject = new GameObject("GPUI Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(GPUICanvasRoot), typeof(GPUIPaletteController));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Undo.RegisterCreatedObjectUndo(canvasObject, "Create GPUI Canvas");
            Selection.activeGameObject = canvasObject;
            CreateEventSystem();
        }

        private static void CreateEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
                return;

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
        }

        private static void CreateDefaultAssets(string folder)
        {
            GPUISkinPalette palette = GPUIDefaultAssetGenerator.CreateDefaultPalette(folder);
            Selection.activeObject = palette;
            EditorGUIUtility.PingObject(palette);

            GPUIPaletteController controller = Object.FindObjectOfType<GPUIPaletteController>();
            if (controller != null)
                controller.ApplyPalette(palette);
        }
    }
}
