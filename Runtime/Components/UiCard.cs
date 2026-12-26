using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    /// <summary>
    /// A composed surface with explicit, editable native layout slots. The
    /// existing Panel and Auto Layout components own appearance and spacing.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform), typeof(UiPanel), typeof(UiAutoLayout))]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Display/Card")]
    public sealed class UiCard : MonoBehaviour
    {
        [SerializeField] private RectTransform header;
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform footer;

        public RectTransform Header => header;
        public RectTransform Content => content;
        public RectTransform Footer => footer;

        public bool HasValidRegions => IsDirectChild(header) && IsDirectChild(content) &&
            IsDirectChild(footer) && header != content && header != footer && content != footer &&
            header.GetSiblingIndex() < content.GetSiblingIndex() && content.GetSiblingIndex() < footer.GetSiblingIndex() &&
            content.GetComponent<LayoutElement>() != null;

        /// <summary>
        /// Assign three distinct direct children in header/content/footer
        /// order. No objects are created or moved by this component.
        /// </summary>
        public bool TrySetRegions(RectTransform headerRegion, RectTransform contentRegion, RectTransform footerRegion)
        {
            if (!IsDirectChild(headerRegion) || !IsDirectChild(contentRegion) || !IsDirectChild(footerRegion) ||
                headerRegion.GetSiblingIndex() >= contentRegion.GetSiblingIndex() ||
                contentRegion.GetSiblingIndex() >= footerRegion.GetSiblingIndex() ||
                contentRegion.GetComponent<LayoutElement>() == null)
                return false;

            header = headerRegion;
            content = contentRegion;
            footer = footerRegion;
            return true;
        }

        public bool FooterBottom => HasValidRegions && content.GetComponent<LayoutElement>().flexibleHeight > 0f;

        /// <summary>
        /// The content region's flexible-height value is the single source of
        /// truth. The caller deliberately opts into filling the remaining
        /// height; no serialized duplicate or implicit hierarchy mutation.
        /// </summary>
        public bool SetFooterBottom(bool fillRemainingHeight)
        {
            if (!HasValidRegions)
                return false;

            content.GetComponent<LayoutElement>().flexibleHeight = fillRemainingHeight ? 1f : 0f;
            LayoutRebuilder.MarkLayoutForRebuild((RectTransform)transform);
            return true;
        }

        private bool IsDirectChild(RectTransform region) => region != null && region.parent == transform;
    }
}
