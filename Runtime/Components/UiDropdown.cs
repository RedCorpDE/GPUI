using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Controls/Dropdown")]
    public sealed class UiDropdown : TMP_Dropdown, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private DropdownUiStyle authoredStyle;
        [SerializeField] private UiDropdownStyleData localStyle = new UiDropdownStyleData();
        [SerializeField] private UiRectShape background;
        [SerializeField] private UiImage arrow;
        [SerializeField] private UiRectShape itemBackground;
        [SerializeField, HideInInspector] private UiTextStyleBinding captionBinding = new UiTextStyleBinding();
        [SerializeField, HideInInspector] private UiTextStyleBinding itemBinding = new UiTextStyleBinding();
        private UiTheme activeTheme;
        private UiDropdownStyleData effectiveStyle;
        private DropdownItem authoredItem;
        private GameObject retiringList;
        private GameObject retiringBlocker;
        private readonly List<LiveItem> liveItems = new List<LiveItem>();
        private readonly HashSet<UiText> liveOwnedText = new HashSet<UiText>();

        public UiDropdownStyleData LocalStyle => localStyle ?? (localStyle = new UiDropdownStyleData());

        protected override void OnEnable()
        {
            base.OnEnable();
            RefreshThemeScope();
            RefreshStyle();
        }

        protected override void OnDisable()
        {
            try
            {
                base.OnDisable();
            }
            finally
            {
                // TMP requests deferred Destroy in its native teardown hooks.
                // Retire those exact objects after TMP clears its internal list,
                // blocker and coroutine. Re-enabling this host in the same frame
                // must not reactivate old options or an interaction blocker.
                GameObject list = retiringList;
                GameObject blocker = retiringBlocker;
                retiringList = null;
                retiringBlocker = null;
                ClearLiveItems();
                if (list != null)
                    list.SetActive(false);
                if (blocker != null)
                    blocker.SetActive(false);
            }
        }

        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
            {
                UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);
                return;
            }
#endif
            RefreshThemeScope();
            RefreshStyle();
        }

        public void RefreshThemeScope()
        {
            activeTheme = UiThemeLookup.FindActiveTheme(this, authoredStyle);
        }

        internal bool OwnsText(UiText text) =>
            captionText == text || itemText == text || liveOwnedText.Contains(text);

        internal bool OwnsImage(UiImage image) => arrow == image;

        public void RefreshStyle()
        {
            DropdownUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            effectiveStyle = style != null ? style.Data : LocalStyle;
            ApplyDropdownStyle(effectiveStyle, activeTheme);
        }

        private void ApplyDropdownStyle(UiDropdownStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            if (background != null)
                background.Apply(style.background, theme);
            UiTextStyleUtility.Apply(captionText, style.caption, theme, captionBinding ?? (captionBinding = new UiTextStyleBinding()));
            UiTextStyleUtility.Apply(itemText, style.itemText, theme, itemBinding ?? (itemBinding = new UiTextStyleBinding()));
            if (arrow != null)
                arrow.ApplyImageStyle(style.arrow, theme);
            if (itemBackground != null)
                itemBackground.Apply(style.itemBackground, theme);

            // TMP clones the item template when opening its native popup. A
            // theme change must update those actual options, not only the
            // inactive authored template used by the next opening.
            for (int i = liveItems.Count - 1; i >= 0; i--)
            {
                LiveItem live = liveItems[i];
                if (live.Item == null)
                {
                    liveOwnedText.Remove(live.OwnedText);
                    liveItems.RemoveAt(i);
                }
                else
                    ApplyLiveItem(live, style, theme);
            }
        }

        protected override GameObject CreateDropdownList(GameObject sourceTemplate)
        {
            ClearLiveItems();
            // The native SetupTemplate has already installed DropdownItem on
            // the authored option root when this hook is called.
            authoredItem = sourceTemplate.GetComponentInChildren<DropdownItem>(true);
            return base.CreateDropdownList(sourceTemplate);
        }

        protected override DropdownItem CreateItem(DropdownItem itemTemplate)
        {
            DropdownItem item = base.CreateItem(itemTemplate);
            if (item == null)
                return item;

            UiRectShape clonedBackground = null;
            if (authoredItem != null && itemBackground != null &&
                (itemBackground.transform == authoredItem.transform || itemBackground.transform.IsChildOf(authoredItem.transform)))
            {
                // Use the corresponding child within this exact item. Do not
                // assume a custom template's background is its targetGraphic
                // or recolor unrelated decorative graphics.
                Transform clone = FindCorrespondingChild(authoredItem.transform, item.transform, itemBackground.transform);
                if (clone != null)
                    clonedBackground = clone.GetComponent<UiRectShape>();
            }

            var live = new LiveItem(item, clonedBackground, itemBinding?.CopyFor(item.text) ?? new UiTextStyleBinding());
            liveItems.Add(live);
            if (live.OwnedText != null)
                liveOwnedText.Add(live.OwnedText);
            ApplyLiveItem(live, effectiveStyle ?? LocalStyle, activeTheme);
            return item;
        }

        protected override void DestroyDropdownList(GameObject dropdownList)
        {
            // Both native versions destroy individual items with the list.
            // Clear once, rather than doing quadratic removal per item.
            retiringList = dropdownList;
            ClearLiveItems();
            base.DestroyDropdownList(dropdownList);
        }

        protected override void DestroyBlocker(GameObject blocker)
        {
            // Hide can request destruction before the host disables; keep the
            // latest native blocker until that disable or deferred destruction.
            retiringBlocker = blocker;
            base.DestroyBlocker(blocker);
        }

        private void ClearLiveItems()
        {
            liveItems.Clear();
            liveOwnedText.Clear();
            authoredItem = null;
        }

        private static void ApplyLiveItem(LiveItem live, UiDropdownStyleData style, UiTheme theme)
        {
            UiTextStyleUtility.Apply(live.Item.text, style.itemText, theme, live.TextBinding);
            if (live.Background != null)
                live.Background.Apply(style.itemBackground, theme);
        }

        private static Transform FindCorrespondingChild(Transform originalRoot, Transform cloneRoot, Transform original)
        {
            if (original == null)
                return null;
            if (original == originalRoot)
                return cloneRoot;

            Transform clonedParent = FindCorrespondingChild(originalRoot, cloneRoot, original.parent);
            int index = original.GetSiblingIndex();
            return clonedParent != null && index < clonedParent.childCount ? clonedParent.GetChild(index) : null;
        }

        private readonly struct LiveItem
        {
            public readonly DropdownItem Item;
            public readonly UiRectShape Background;
            public readonly UiText OwnedText;
            public readonly UiTextStyleBinding TextBinding;

            public LiveItem(DropdownItem item, UiRectShape background, UiTextStyleBinding binding)
            {
                Item = item;
                Background = background;
                OwnedText = item.text as UiText;
                TextBinding = binding;
            }
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);
        }

        private void RefreshEditorStyle()
        {
            if (!Application.IsPlaying(gameObject))
            {
                RefreshThemeScope();
                RefreshStyle();
            }
        }
#endif
    }
}
