using UnityEngine;

namespace RedCorp.GPUI
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Safe Area Panel")]
    public sealed class GPUISafeAreaPanel : MonoBehaviour
    {
        [SerializeField] private RectTransform target;
        [SerializeField] private bool applyOnEnable = true;

        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;

        private void Reset()
        {
            target = transform as RectTransform;
        }

        private void OnEnable()
        {
            if (applyOnEnable)
                Apply();
        }

        private void Update()
        {
            if (lastSafeArea != Screen.safeArea || lastScreenSize.x != Screen.width || lastScreenSize.y != Screen.height)
                Apply();
        }

        public void Apply()
        {
            if (target == null)
                target = transform as RectTransform;
            if (target == null || Screen.width <= 0 || Screen.height <= 0)
                return;

            Rect safeArea = Screen.safeArea;
            Vector2 anchorMin = safeArea.position;
            Vector2 anchorMax = safeArea.position + safeArea.size;
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            target.anchorMin = anchorMin;
            target.anchorMax = anchorMax;
            target.offsetMin = Vector2.zero;
            target.offsetMax = Vector2.zero;

            lastSafeArea = safeArea;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        }
    }
}
