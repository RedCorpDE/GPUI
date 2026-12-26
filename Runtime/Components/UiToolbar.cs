using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    /// <summary>
    /// A native action toolbar with two editable groups. It does not own the
    /// host EventSystem, an input action, command semantics, or selection.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform), typeof(UiAutoLayout))]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Layout/Toolbar")]
    public sealed class UiToolbar : MonoBehaviour
    {
        [SerializeField] private RectTransform leading;
        [SerializeField] private RectTransform trailing;
        [SerializeField] private RectTransform spacer;
        [SerializeField] private Button[] actions = new Button[0];
        [SerializeField] private Selectable leftExit;
        [SerializeField] private Selectable rightExit;
        private readonly List<Button> available = new List<Button>();

        public RectTransform Leading => leading;
        public RectTransform Trailing => trailing;
        public RectTransform Spacer => spacer;
        public IReadOnlyList<Button> Actions => actions;
        public Selectable LeftExit => leftExit;
        public Selectable RightExit => rightExit;

        public bool HasValidRegions => IsDirectChild(leading) && IsDirectChild(spacer) &&
            IsDirectChild(trailing) && leading.GetSiblingIndex() < spacer.GetSiblingIndex() &&
            spacer.GetSiblingIndex() < trailing.GetSiblingIndex() && spacer.GetComponent<LayoutElement>() != null;

        public bool TrySetRegions(RectTransform leadingRegion, RectTransform spacerRegion, RectTransform trailingRegion)
        {
            if (!IsDirectChild(leadingRegion) || !IsDirectChild(spacerRegion) || !IsDirectChild(trailingRegion) ||
                leadingRegion.GetSiblingIndex() >= spacerRegion.GetSiblingIndex() ||
                spacerRegion.GetSiblingIndex() >= trailingRegion.GetSiblingIndex() ||
                spacerRegion.GetComponent<LayoutElement>() == null)
                return false;

            leading = leadingRegion;
            spacer = spacerRegion;
            trailing = trailingRegion;
            return true;
        }

        /// <summary>
        /// Explicitly opt discrete native uGUI buttons into left/right navigation.
        /// Inputs, sliders, dropdowns and other controls retain their own
        /// directional behavior. Invalid configuration changes nothing.
        /// </summary>
        public bool ConfigureNavigation(Button[] orderedActions, Selectable exitLeft = null, Selectable exitRight = null)
        {
            if (!HasValidRegions || orderedActions == null || !ValidExit(exitLeft) || !ValidExit(exitRight))
                return false;

            for (int i = 0; i < orderedActions.Length; i++)
            {
                if (!IsToolbarAction(orderedActions[i]))
                    return false;
                for (int j = 0; j < i; j++)
                    if (orderedActions[i] == orderedActions[j])
                        return false;
            }

            actions = new Button[orderedActions.Length];
            orderedActions.CopyTo(actions, 0);
            leftExit = exitLeft;
            rightExit = exitRight;
            return RebuildNavigation();
        }

        /// <summary>
        /// Call after changing toolbar actions' visibility or interactability.
        /// An opt-in rebuild changes horizontal links only, retains authored
        /// vertical links, and never selects a control or modifies a host exit.
        /// </summary>
        public bool RebuildNavigation()
        {
            if (!HasValidRegions || actions == null || !ValidExit(leftExit) || !ValidExit(rightExit))
                return false;

            available.Clear();
            for (int i = 0; i < actions.Length; i++)
            {
                Button action = actions[i];
                if (!IsToolbarAction(action))
                    return false;
                for (int j = 0; j < i; j++)
                    if (actions[j] == action)
                        return false;
                if (action.isActiveAndEnabled && action.IsInteractable())
                    available.Add(action);
            }

            for (int i = 0; i < available.Count; i++)
            {
                Button action = available[i];
                Navigation navigation = action.navigation;
                navigation.mode = Navigation.Mode.Explicit;
                navigation.selectOnLeft = i > 0 ? available[i - 1] : ActiveExit(leftExit);
                navigation.selectOnRight = i + 1 < available.Count ? available[i + 1] : ActiveExit(rightExit);
                action.navigation = navigation;
            }

            return true;
        }

        private bool IsDirectChild(RectTransform region) => region != null && region.parent == transform;

        private bool IsToolbarAction(Button action) => action != null && HasValidRegions &&
            (action.transform.IsChildOf(leading) || action.transform.IsChildOf(trailing)) &&
            action.GetComponentInParent<UiToolbar>(true) == this;

        private bool ValidExit(Selectable exit) => exit == null ||
            (exit.transform != transform && !exit.transform.IsChildOf(transform));

        private static Selectable ActiveExit(Selectable exit) =>
            exit != null && exit.isActiveAndEnabled && exit.IsInteractable() ? exit : null;
    }
}
