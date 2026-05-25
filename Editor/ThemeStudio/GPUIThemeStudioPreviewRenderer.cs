using System;
using RedCorp.GPUI;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.ThemeStudio.Editor
{
    public sealed class GPUIThemeStudioPreviewRenderer : IDisposable
    {
        private readonly GameObject root;
        private readonly Camera camera;
        private readonly Canvas canvas;

        public GPUIThemeStudioPreviewRenderer()
        {
            root = new GameObject("GPUI Theme Studio Preview")
            {
                hideFlags = HideFlags.HideAndDontSave
            };

            GameObject cameraObject = new GameObject("Preview Camera")
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            cameraObject.transform.SetParent(root.transform, false);

            camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            camera.orthographic = true;
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 200f;
            camera.transform.localPosition = new Vector3(0f, 0f, -100f);

            GameObject canvasObject = new GameObject("Preview Canvas")
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            canvasObject.transform.SetParent(root.transform, false);

            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            canvas.pixelPerfect = true;
            canvasObject.AddComponent<CanvasScaler>();
        }

        public Texture2D RenderSkin(GPUIPalette palette, GPUISkin skin, GPUIThemeStudioPreviewState state, Vector2Int size)
        {
            int width = Mathf.Max(64, size.x);
            int height = Mathf.Max(64, size.y);
            camera.orthographicSize = height * 0.5f;

            RectTransform canvasRect = (RectTransform)canvas.transform;
            canvasRect.sizeDelta = new Vector2(width, height);
            canvasRect.localPosition = Vector3.zero;

            ClearCanvas();
            BuildSkinPreview(palette, skin, state, canvasRect);

            RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;

            camera.targetTexture = renderTexture;
            RenderTexture.active = renderTexture;
            GL.Clear(true, true, Color.clear);
            Canvas.ForceUpdateCanvases();
            camera.Render();

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
            texture.Apply();

            camera.targetTexture = previousTarget;
            RenderTexture.active = previousActive;
            RenderTexture.ReleaseTemporary(renderTexture);

            return texture;
        }

        public void Dispose()
        {
            if (root != null)
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private void BuildSkinPreview(GPUIPalette palette, GPUISkin skin, GPUIThemeStudioPreviewState state, RectTransform parent)
        {
            GameObject shapeObject = new GameObject("Preview Shape")
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            shapeObject.transform.SetParent(parent, false);

            RectTransform rectTransform = shapeObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            float shapeWidth = Mathf.Clamp(parent.rect.width - 80f, 180f, 420f);
            float shapeHeight = Mathf.Clamp(parent.rect.height * 0.16f, 72f, 140f);
            rectTransform.sizeDelta = new Vector2(shapeWidth, shapeHeight);
            rectTransform.anchoredPosition = Vector2.zero;

            GPUIShapeRect shape = shapeObject.AddComponent<GPUIShapeRect>();
            shape.ApplyAppearance(GetPreviewAppearance(palette, skin, state), palette);

            GameObject labelObject = new GameObject("Preview Label")
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            labelObject.transform.SetParent(parent, false);

            RectTransform labelTransform = labelObject.AddComponent<RectTransform>();
            labelTransform.anchorMin = new Vector2(0.5f, 0.5f);
            labelTransform.anchorMax = new Vector2(0.5f, 0.5f);
            labelTransform.pivot = new Vector2(0.5f, 0.5f);
            labelTransform.sizeDelta = new Vector2(Mathf.Max(120f, shapeWidth - 32f), 44f);
            labelTransform.anchoredPosition = Vector2.zero;

            Text label = labelObject.AddComponent<Text>();
            label.text = skin != null ? skin.name : "Palette Preview";
            label.alignment = TextAnchor.MiddleCenter;
            label.color = ResolvePreviewTextColor(palette);
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (label.font == null)
            {
                label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            label.fontSize = 18;
        }

        private void ClearCanvas()
        {
            Transform canvasTransform = canvas.transform;
            for (int i = canvasTransform.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.DestroyImmediate(canvasTransform.GetChild(i).gameObject);
            }
        }

        private static GPUIVisualAppearanceData GetPreviewAppearance(GPUIPalette palette, GPUISkin skin, GPUIThemeStudioPreviewState state)
        {
            GPUIVisualAppearanceData appearance = default;

            if (skin is GPUISelectableSkin selectableSkin)
            {
                appearance = GPUISkinEditingTools.GetSelectableState(selectableSkin.States, state);
            }
            else if (skin is GPUISurfaceSkin surfaceSkin)
            {
                appearance = surfaceSkin.Appearance;
            }

            Color fill = appearance.Background.Fill.Resolve(palette);
            if (fill.a > 0f)
            {
                return appearance;
            }

            return CreateFallbackAppearance();
        }

        private static GPUIVisualAppearanceData CreateFallbackAppearance()
        {
            return new GPUIVisualAppearanceData
            {
                Background = new GPUIBackgroundAppearance
                {
                    Fill = new GPUIColorValue
                    {
                        Source = GPUITokenValueSource.PaletteToken,
                        Token = GPUIColorToken.SurfaceRaised,
                        Literal = new Color32(44, 48, 56, 255)
                    }
                },
                Shape = new GPUIShapeAppearance
                {
                    Radius = new GPUIFloatValue
                    {
                        Source = GPUITokenValueSource.PaletteToken,
                        Token = GPUIFloatToken.RadiusMedium,
                        Literal = 8f
                    },
                    CornerSegments = new GPUIFloatValue
                    {
                        Source = GPUITokenValueSource.Literal,
                        Literal = 8f
                    }
                },
                Outline = new GPUIOutlineAppearance
                {
                    Enabled = true,
                    Thickness = new GPUIFloatValue
                    {
                        Source = GPUITokenValueSource.PaletteToken,
                        Token = GPUIFloatToken.BorderThin,
                        Literal = 1f
                    },
                    Color = new GPUIColorValue
                    {
                        Source = GPUITokenValueSource.PaletteToken,
                        Token = GPUIColorToken.BorderSubtle,
                        Literal = new Color32(72, 78, 88, 255)
                    },
                    Placement = GPUIOutlinePlacement.Inside
                },
                Shadow = new GPUIShadowAppearance
                {
                    Enabled = true,
                    Token = GPUIShadowToken.Raised,
                    Literal = new GPUIShadowDefinition
                    {
                        Enabled = true,
                        Color = new Color32(0, 0, 0, 80),
                        Offset = new Vector2(0f, -3f),
                        Size = 8f,
                        Softness = 5f
                    }
                }
            };
        }

        private static Color ResolvePreviewTextColor(GPUIPalette palette)
        {
            if (GPUIPaletteResolver.TryResolveColor(palette, GPUIColorToken.TextPrimary, out Color color))
            {
                return color;
            }

            return Color.white;
        }
    }

    public enum GPUIThemeStudioPreviewState
    {
        Normal,
        Highlighted,
        Pressed,
        Selected,
        Disabled
    }

    public enum GPUIThemeStudioPreviewSize
    {
        PhonePortrait,
        PhoneLandscape,
        Tablet,
        Desktop,
        Wide
    }
}
