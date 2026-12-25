using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Player
{
    public sealed class GPUICompositionPlayerTests
    {
        [Test]
        public void Card_FlexibleBodyActuallyPlacesFooterAtBottomAndRejectsForeignRegion()
        {
            GameObject root = new GameObject("Card", typeof(RectTransform), typeof(UiCard));
            GameObject foreign = new GameObject("Foreign", typeof(RectTransform));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(300f, 200f);
                UiCard card = root.GetComponent<UiCard>();
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.direction = UiAutoLayoutDirection.Vertical;
                layout.LocalStyle.gap = UiFloatReference.Literal(10f);
                layout.RefreshStyle();
                RectTransform header = Region(root.transform, "Header", 30f);
                RectTransform content = Region(root.transform, "Content", 40f);
                RectTransform footer = Region(root.transform, "Footer", 30f);
                Assert.True(card.TrySetRegions(header, content, footer));
                Assert.False(card.TrySetRegions(foreign.GetComponent<RectTransform>(), content, footer));
                Assert.AreSame(header, card.Header);
                Assert.True(card.SetFooterBottom(true));
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(120f, content.rect.height, 0.001f);
                Assert.True(card.SetFooterBottom(false));
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(40f, content.rect.height, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
                Object.Destroy(foreign);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Toolbar_ExplicitButtonOrderSkipsDisabledButtonsAndRetainsHostVerticalNavigation(bool mixedNativeButtons)
        {
            GameObject root = new GameObject("Toolbar", typeof(RectTransform), typeof(UiToolbar));
            GameObject host = new GameObject("Host", typeof(RectTransform), typeof(Button));
            try
            {
                UiToolbar toolbar = root.GetComponent<UiToolbar>();
                RectTransform leading = Region(root.transform, "Leading", 40f);
                RectTransform spacer = Region(root.transform, "Spacer", 0f);
                RectTransform trailing = Region(root.transform, "Trailing", 40f);
                Assert.True(toolbar.TrySetRegions(leading, spacer, trailing));
                Button first = mixedNativeButtons ? NativeAction(leading) : Action(leading);
                Button disabled = Action(leading);
                Button last = mixedNativeButtons ? NativeAction(trailing) : Action(trailing);
                Assert.AreEqual(1, first.GetComponents<Selectable>().Length);
                Assert.AreEqual(1, last.GetComponents<Selectable>().Length);
                Button exit = host.GetComponent<Button>();
                Navigation existing = first.navigation;
                existing.selectOnUp = exit;
                first.navigation = existing;
                disabled.interactable = false;
                Assert.False(toolbar.ConfigureNavigation(new[] { first, first, last }));
                Assert.True(toolbar.ConfigureNavigation(new[] { first, disabled, last }, exit));
                Assert.AreSame(last, first.navigation.selectOnRight);
                Assert.AreSame(first, toolbar.Actions[0]);
                Assert.AreSame(disabled, toolbar.Actions[1]);
                Assert.AreSame(last, toolbar.Actions[2]);
                Assert.AreSame(last, first.FindSelectableOnRight());
                Assert.AreSame(first, last.navigation.selectOnLeft);
                Assert.AreSame(exit, first.navigation.selectOnLeft);
                Assert.AreSame(exit, first.navigation.selectOnUp);
                Assert.IsNull(last.navigation.selectOnRight);
                disabled.interactable = true;
                Assert.True(toolbar.RebuildNavigation());
                Assert.AreSame(disabled, first.navigation.selectOnRight);
                Assert.AreSame(last, disabled.navigation.selectOnRight);
                Assert.AreSame(disabled, last.navigation.selectOnLeft);
            }
            finally
            {
                root.SetActive(false);
                host.SetActive(false);
                Object.Destroy(root);
                Object.Destroy(host);
            }
        }

        private static RectTransform Region(Transform parent, string name, float height)
        {
            GameObject child = new GameObject(name, typeof(RectTransform), typeof(LayoutElement));
            child.transform.SetParent(parent, false);
            var sizing = child.GetComponent<LayoutElement>();
            sizing.minHeight = sizing.preferredHeight = height;
            sizing.flexibleWidth = 1f;
            return child.GetComponent<RectTransform>();
        }

        private static Button NativeAction(Transform parent)
        {
            GameObject child = new GameObject("Native Action", typeof(RectTransform), typeof(Image), typeof(Button));
            child.transform.SetParent(parent, false);
            return child.GetComponent<Button>();
        }

        private static UiButton Action(Transform parent)
        {
            GameObject child = new GameObject("Action", typeof(RectTransform), typeof(UiRectShape), typeof(UiButton));
            child.transform.SetParent(parent, false);
            return child.GetComponent<UiButton>();
        }
    }
}
