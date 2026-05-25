using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RedCorp.GPUI
{
    public interface IGPUIElementInitializedExtension
    {
        void OnElementInitialized(IGPUIElement element);
    }

    public interface IGPUIAppearanceAppliedExtension
    {
        void OnAppearanceApplied(IGPUIElement element);
    }

    public interface IGPUIStateChangedExtension
    {
        void OnStateChanged(IGPUIElement element, GPUISelectableVisualState state);
    }

    public interface IGPUIInteractionExtension
    {
        void OnPointerEntered(IGPUIElement element);
        void OnPointerExited(IGPUIElement element);
        void OnSubmitted(IGPUIElement element);
        void OnClicked(IGPUIElement element);
    }

    public interface IGPUIValueChangedExtension
    {
        void OnValueChanged(IGPUIElement element, object value);
    }

    public static class GPUIElementExtensions
    {
        private sealed class Cache
        {
            public IGPUIElementInitializedExtension[] Initialized = EmptyInitialized;
            public IGPUIAppearanceAppliedExtension[] Appearance = EmptyAppearance;
            public IGPUIStateChangedExtension[] State = EmptyState;
            public IGPUIInteractionExtension[] Interaction = EmptyInteraction;
            public IGPUIValueChangedExtension[] Value = EmptyValue;
            public bool DidInitialize;
        }

        private static readonly Dictionary<Component, Cache> Caches = new Dictionary<Component, Cache>(ReferenceComponentComparer.Instance);
        private static readonly List<IGPUIElementInitializedExtension> InitializedBuffer = new List<IGPUIElementInitializedExtension>(8);
        private static readonly List<IGPUIAppearanceAppliedExtension> AppearanceBuffer = new List<IGPUIAppearanceAppliedExtension>(8);
        private static readonly List<IGPUIStateChangedExtension> StateBuffer = new List<IGPUIStateChangedExtension>(8);
        private static readonly List<IGPUIInteractionExtension> InteractionBuffer = new List<IGPUIInteractionExtension>(8);
        private static readonly List<IGPUIValueChangedExtension> ValueBuffer = new List<IGPUIValueChangedExtension>(8);
        private static readonly IGPUIElementInitializedExtension[] EmptyInitialized = new IGPUIElementInitializedExtension[0];
        private static readonly IGPUIAppearanceAppliedExtension[] EmptyAppearance = new IGPUIAppearanceAppliedExtension[0];
        private static readonly IGPUIStateChangedExtension[] EmptyState = new IGPUIStateChangedExtension[0];
        private static readonly IGPUIInteractionExtension[] EmptyInteraction = new IGPUIInteractionExtension[0];
        private static readonly IGPUIValueChangedExtension[] EmptyValue = new IGPUIValueChangedExtension[0];

        public static void Register(IGPUIElement element)
        {
            Cache cache = GetOrBuild(element);
            if (cache == null || cache.DidInitialize)
                return;

            cache.DidInitialize = true;
            for (int i = 0; i < cache.Initialized.Length; i++)
                cache.Initialized[i].OnElementInitialized(element);
        }

        public static void RefreshCache(IGPUIElement element)
        {
            Component component = element as Component;
            if (component == null)
                return;

            Caches[component] = Build(component);
        }

        public static void Unregister(IGPUIElement element)
        {
            Component component = element as Component;
            if (component == null)
                return;

            Caches.Remove(component);
        }

        public static void DispatchAppearanceApplied(IGPUIElement element)
        {
            Cache cache = GetOrBuild(element);
            if (cache == null)
                return;

            for (int i = 0; i < cache.Appearance.Length; i++)
                cache.Appearance[i].OnAppearanceApplied(element);
        }

        public static void DispatchStateChanged(IGPUIElement element, GPUISelectableVisualState state)
        {
            Cache cache = GetOrBuild(element);
            if (cache == null)
                return;

            for (int i = 0; i < cache.State.Length; i++)
                cache.State[i].OnStateChanged(element, state);
        }

        public static void DispatchPointerEntered(IGPUIElement element)
        {
            Cache cache = GetOrBuild(element);
            if (cache == null)
                return;

            for (int i = 0; i < cache.Interaction.Length; i++)
                cache.Interaction[i].OnPointerEntered(element);
        }

        public static void DispatchPointerExited(IGPUIElement element)
        {
            Cache cache = GetOrBuild(element);
            if (cache == null)
                return;

            for (int i = 0; i < cache.Interaction.Length; i++)
                cache.Interaction[i].OnPointerExited(element);
        }

        public static void DispatchSubmitted(IGPUIElement element)
        {
            Cache cache = GetOrBuild(element);
            if (cache == null)
                return;

            for (int i = 0; i < cache.Interaction.Length; i++)
                cache.Interaction[i].OnSubmitted(element);
        }

        public static void DispatchClicked(IGPUIElement element)
        {
            Cache cache = GetOrBuild(element);
            if (cache == null)
                return;

            for (int i = 0; i < cache.Interaction.Length; i++)
                cache.Interaction[i].OnClicked(element);
        }

        public static void DispatchValueChanged(IGPUIElement element, object value)
        {
            Cache cache = GetOrBuild(element);
            if (cache == null)
                return;

            for (int i = 0; i < cache.Value.Length; i++)
                cache.Value[i].OnValueChanged(element, value);
        }

        private static Cache GetOrBuild(IGPUIElement element)
        {
            Component component = element as Component;
            if (component == null)
                return null;

            if (Caches.TryGetValue(component, out Cache cache))
                return cache;

            cache = Build(component);
            Caches.Add(component, cache);
            return cache;
        }

        private static Cache Build(Component component)
        {
            InitializedBuffer.Clear();
            AppearanceBuffer.Clear();
            StateBuffer.Clear();
            InteractionBuffer.Clear();
            ValueBuffer.Clear();

            MonoBehaviour[] behaviours = component.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour == null)
                    continue;

                if (behaviour is IGPUIElementInitializedExtension initialized)
                    InitializedBuffer.Add(initialized);
                if (behaviour is IGPUIAppearanceAppliedExtension appearance)
                    AppearanceBuffer.Add(appearance);
                if (behaviour is IGPUIStateChangedExtension state)
                    StateBuffer.Add(state);
                if (behaviour is IGPUIInteractionExtension interaction)
                    InteractionBuffer.Add(interaction);
                if (behaviour is IGPUIValueChangedExtension value)
                    ValueBuffer.Add(value);
            }

            return new Cache
            {
                Initialized = InitializedBuffer.Count == 0 ? EmptyInitialized : InitializedBuffer.ToArray(),
                Appearance = AppearanceBuffer.Count == 0 ? EmptyAppearance : AppearanceBuffer.ToArray(),
                State = StateBuffer.Count == 0 ? EmptyState : StateBuffer.ToArray(),
                Interaction = InteractionBuffer.Count == 0 ? EmptyInteraction : InteractionBuffer.ToArray(),
                Value = ValueBuffer.Count == 0 ? EmptyValue : ValueBuffer.ToArray()
            };
        }

        private sealed class ReferenceComponentComparer : IEqualityComparer<Component>
        {
            public static readonly ReferenceComponentComparer Instance = new ReferenceComponentComparer();

            public bool Equals(Component x, Component y)
            {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(Component obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}
