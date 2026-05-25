using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Layout/Layout Preset", fileName = "GPUILayoutPreset")]
    public sealed class GPUILayoutPreset : ScriptableObject
    {
        [SerializeField] private GPUILayoutMode mode = GPUILayoutMode.Vertical;
        [SerializeField] private GPUILayoutAlignment crossAlignment = GPUILayoutAlignment.Stretch;
        [SerializeField] private GPUIPaddingValue padding = new GPUIPaddingValue
        {
            Source = GPUITokenValueSource.Literal,
            Literal = new RectOffset(0, 0, 0, 0)
        };
        [SerializeField] private GPUIFloatValue horizontalSpacing = new GPUIFloatValue
        {
            Source = GPUITokenValueSource.Literal,
            Literal = 8f
        };
        [SerializeField] private GPUIFloatValue verticalSpacing = new GPUIFloatValue
        {
            Source = GPUITokenValueSource.Literal,
            Literal = 8f
        };
        [SerializeField] private GPUIFloatValue cellWidth = new GPUIFloatValue
        {
            Source = GPUITokenValueSource.Literal,
            Literal = 100f
        };
        [SerializeField] private GPUIFloatValue cellHeight = new GPUIFloatValue
        {
            Source = GPUITokenValueSource.Literal,
            Literal = 40f
        };

        public GPUILayoutMode Mode
        {
            get => mode;
            set => mode = value;
        }

        public GPUILayoutAlignment CrossAlignment
        {
            get => crossAlignment;
            set => crossAlignment = value;
        }

        public GPUIPaddingValue Padding
        {
            get => padding;
            set => padding = value;
        }

        public GPUIFloatValue HorizontalSpacing
        {
            get => horizontalSpacing;
            set => horizontalSpacing = value;
        }

        public GPUIFloatValue VerticalSpacing
        {
            get => verticalSpacing;
            set => verticalSpacing = value;
        }

        public GPUIFloatValue CellWidth
        {
            get => cellWidth;
            set => cellWidth = value;
        }

        public GPUIFloatValue CellHeight
        {
            get => cellHeight;
            set => cellHeight = value;
        }

        public Vector2 ResolveSpacing(GPUIPalette palette)
        {
            return new Vector2(
                Mathf.Max(0f, horizontalSpacing.Resolve(palette)),
                Mathf.Max(0f, verticalSpacing.Resolve(palette)));
        }

        public Vector2 ResolveCellSize(GPUIPalette palette)
        {
            return new Vector2(
                Mathf.Max(0f, cellWidth.Resolve(palette)),
                Mathf.Max(0f, cellHeight.Resolve(palette)));
        }

        public RectOffset ResolvePadding(GPUIPalette palette)
        {
            RectOffset resolved = padding.Resolve(palette);
            if (resolved == null)
                return new RectOffset(0, 0, 0, 0);

            return new RectOffset(resolved.left, resolved.right, resolved.top, resolved.bottom);
        }

        public void ApplyTo(GPUILayoutGroup layoutGroup, GPUIPalette palette = null)
        {
            if (layoutGroup == null)
                return;

            layoutGroup.Mode = mode;
            layoutGroup.CrossAlignment = crossAlignment;
            layoutGroup.padding = ResolvePadding(palette);
            layoutGroup.Spacing = ResolveSpacing(palette);
            layoutGroup.CellSize = ResolveCellSize(palette);
        }
    }
}
