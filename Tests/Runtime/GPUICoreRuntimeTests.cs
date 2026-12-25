using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Runtime
{
    public sealed class GPUICoreRuntimeTests
    {
        [Test]
        public void Theme_ReturnsFallbackForMissingColorToken()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            UiColorToken token = ScriptableObject.CreateInstance<UiColorToken>();

            bool resolved = theme.TryResolve(token, out Color value);

            Assert.False(resolved);
            Assert.AreEqual(UiTokenFallbacks.Color, value);
        }

        [Test]
        public void Theme_SetToken_ResolvesColorToken()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            UiColorToken token = ScriptableObject.CreateInstance<UiColorToken>();
            Color expected = Color.cyan;

            theme.SetToken(token, expected);
            bool resolved = theme.TryResolve(token, out Color value);

            Assert.True(resolved);
            Assert.AreEqual(expected, value);
        }

        [Test]
        public void Theme_SetToken_ResolvesAllTypedTokenApis()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            UiGradientToken gradientToken = ScriptableObject.CreateInstance<UiGradientToken>();
            UiSpacingToken spacingToken = ScriptableObject.CreateInstance<UiSpacingToken>();
            UiCornerRadiusToken radiusToken = ScriptableObject.CreateInstance<UiCornerRadiusToken>();
            UiBorderToken borderToken = ScriptableObject.CreateInstance<UiBorderToken>();
            UiShadowToken shadowToken = ScriptableObject.CreateInstance<UiShadowToken>();
            UiSpriteToken spriteToken = ScriptableObject.CreateInstance<UiSpriteToken>();
            UiMaterialToken materialToken = ScriptableObject.CreateInstance<UiMaterialToken>();
            Sprite sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), Vector2.zero);

            theme.SetToken(gradientToken, UiGradientDefinition.Solid(Color.red));
            theme.SetToken(spacingToken, 12f);
            theme.SetToken(radiusToken, Vector4.one * 4f);
            theme.SetToken(borderToken, new UiBorderDefinition { color = Color.green, width = 2f });
            theme.SetToken(shadowToken, new UiShadowDefinition { color = Color.black, offset = Vector2.one });
            theme.SetToken(spriteToken, sprite);
            theme.SetToken(materialToken, null);

            Assert.True(theme.TryResolve(gradientToken, out _));
            Assert.True(theme.TryResolve(spacingToken, out float spacing));
            Assert.True(theme.TryResolve(radiusToken, out Vector4 radius));
            Assert.True(theme.TryResolve(borderToken, out UiBorderDefinition border));
            Assert.True(theme.TryResolve(shadowToken, out UiShadowDefinition shadow));
            Assert.True(theme.TryResolve(spriteToken, out Sprite resolvedSprite));
            Assert.True(theme.TryResolve(materialToken, out Material resolvedMaterial));
            Assert.AreEqual(12f, spacing);
            Assert.AreEqual(Vector4.one * 4f, radius);
            Assert.AreEqual(2f, border.width);
            Assert.AreEqual(Vector2.one, shadow.offset);
            Assert.AreSame(sprite, resolvedSprite);
            Assert.IsNull(resolvedMaterial);

            Object.DestroyImmediate(sprite);
        }

        [Test]
        public void Theme_RemoveToken_RemovesAllTypedTokenMappings()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            UiColorToken colorToken = ScriptableObject.CreateInstance<UiColorToken>();
            UiGradientToken gradientToken = ScriptableObject.CreateInstance<UiGradientToken>();
            UiSpacingToken spacingToken = ScriptableObject.CreateInstance<UiSpacingToken>();
            UiCornerRadiusToken radiusToken = ScriptableObject.CreateInstance<UiCornerRadiusToken>();
            UiBorderToken borderToken = ScriptableObject.CreateInstance<UiBorderToken>();
            UiShadowToken shadowToken = ScriptableObject.CreateInstance<UiShadowToken>();
            UiSpriteToken spriteToken = ScriptableObject.CreateInstance<UiSpriteToken>();
            UiMaterialToken materialToken = ScriptableObject.CreateInstance<UiMaterialToken>();

            theme.SetToken(colorToken, Color.red);
            theme.SetToken(gradientToken, UiGradientDefinition.Solid(Color.red));
            theme.SetToken(spacingToken, 12f);
            theme.SetToken(radiusToken, Vector4.one);
            theme.SetToken(borderToken, UiBorderDefinition.None);
            theme.SetToken(shadowToken, UiShadowDefinition.None);
            theme.SetToken(spriteToken, null);
            theme.SetToken(materialToken, null);

            Assert.True(theme.RemoveToken(colorToken));
            Assert.True(theme.RemoveToken(gradientToken));
            Assert.True(theme.RemoveToken(spacingToken));
            Assert.True(theme.RemoveToken(radiusToken));
            Assert.True(theme.RemoveToken(borderToken));
            Assert.True(theme.RemoveToken(shadowToken));
            Assert.True(theme.RemoveToken(spriteToken));
            Assert.True(theme.RemoveToken(materialToken));
            Assert.False(theme.TryResolve(colorToken, out _));
            Assert.False(theme.TryResolve(gradientToken, out _));
            Assert.False(theme.TryResolve(spacingToken, out _));
            Assert.False(theme.TryResolve(radiusToken, out _));
            Assert.False(theme.TryResolve(borderToken, out _));
            Assert.False(theme.TryResolve(shadowToken, out _));
            Assert.False(theme.TryResolve(spriteToken, out _));
            Assert.False(theme.TryResolve(materialToken, out _));
        }

        [Test]
        public void StyleResolver_ReplacesAuthoredStyleByRole()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            ButtonStyleRole role = ScriptableObject.CreateInstance<ButtonStyleRole>();
            ButtonUiStyle authored = ScriptableObject.CreateInstance<ButtonUiStyle>();
            ButtonUiStyle replacement = ScriptableObject.CreateInstance<ButtonUiStyle>();
            authored.Role = role;
            replacement.Role = role;
            theme.AddStyle(replacement);

            ButtonUiStyle result = UiStyleResolver.ResolveEffectiveStyle(authored, theme);

            Assert.AreSame(replacement, result);
        }

        [Test]
        public void ThemeValidation_ReportsDuplicateStyleRoles()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            PanelStyleRole role = ScriptableObject.CreateInstance<PanelStyleRole>();
            PanelUiStyle first = ScriptableObject.CreateInstance<PanelUiStyle>();
            PanelUiStyle second = ScriptableObject.CreateInstance<PanelUiStyle>();
            first.Role = role;
            second.Role = role;
            theme.AddStyle(first);
            theme.AddStyle(second);

            Assert.That(theme.Validate(), Has.Count.EqualTo(1));
        }

        [Test]
        public void Panel_LocalStyle_IsInlineSerializableData()
        {
            GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(UiPanel));
            UiPanel panel = go.GetComponent<UiPanel>();

            panel.LocalStyle.cornerRadius = Vector4.one * 9f;

            Assert.AreEqual(Vector4.one * 9f, panel.LocalStyle.cornerRadius);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void Panel_ConflictingGraphic_DoesNotThrowOrRetryEveryRefresh()
        {
            GameObject root = new GameObject("Panel with existing graphic", typeof(RectTransform));
            root.SetActive(false);
            try
            {
                Assert.NotNull(root.AddComponent<UiImage>());
                UiPanel panel = root.AddComponent<UiPanel>();
                Assert.NotNull(panel);
                LogAssert.Expect(LogType.Warning, "GPUI Panel requires an available UiRectShape background. Assign a background on a separate child if this object already owns another Graphic.");
                Assert.DoesNotThrow(panel.RefreshStyle);
                Assert.DoesNotThrow(panel.RefreshStyle);
                Assert.IsNull(panel.Background);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void NewControls_LocalStyles_AreInlineSerializableData()
        {
            GameObject root = new GameObject("Controls", typeof(RectTransform));
            root.SetActive(false);
            try
            {
                UiToggle toggle = AddControl<UiToggle>(root.transform);
                UiProgressBar progress = AddControl<UiProgressBar>(root.transform);
                UiSlider slider = AddControl<UiSlider>(root.transform);
                UiInputField input = AddControl<UiInputField>(root.transform);
                UiDropdown dropdown = AddControl<UiDropdown>(root.transform);

                toggle.LocalStyle.onAlpha = 0.75f;
                progress.LocalStyle.showLabel = false;
                slider.LocalStyle.handlePressedScale = 1.2f;
                input.LocalStyle.caretColor = UiColorReference.Literal(Color.green);
                dropdown.LocalStyle.caption.fontSize = 21f;

                Assert.AreEqual(0.75f, toggle.LocalStyle.onAlpha);
                Assert.False(progress.LocalStyle.showLabel);
                Assert.AreEqual(1.2f, slider.LocalStyle.handlePressedScale);
                Assert.AreEqual(Color.green, input.LocalStyle.caretColor.Resolve(null));
                Assert.AreEqual(21f, dropdown.LocalStyle.caption.fontSize);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void StyleResolver_ReplacesExpandedControlStylesByRole()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            ToggleStyleRole role = ScriptableObject.CreateInstance<ToggleStyleRole>();
            ToggleUiStyle authored = ScriptableObject.CreateInstance<ToggleUiStyle>();
            ToggleUiStyle replacement = ScriptableObject.CreateInstance<ToggleUiStyle>();
            authored.Role = role;
            replacement.Role = role;
            theme.AddStyle(replacement);

            ToggleUiStyle result = UiStyleResolver.ResolveEffectiveStyle(authored, theme);

            Assert.AreSame(replacement, result);
        }

        [Test]
        public void Theme_SetStyle_ReplacesSameTypedRole()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            SliderStyleRole role = ScriptableObject.CreateInstance<SliderStyleRole>();
            SliderUiStyle first = ScriptableObject.CreateInstance<SliderUiStyle>();
            SliderUiStyle second = ScriptableObject.CreateInstance<SliderUiStyle>();
            first.Role = role;
            second.Role = role;

            bool firstReplaced = theme.SetStyle(first);
            bool secondReplaced = theme.SetStyle(second);

            Assert.False(firstReplaced);
            Assert.True(secondReplaced);
            Assert.AreEqual(1, theme.Styles.Count);
            Assert.AreSame(second, theme.Styles[0]);
            Assert.True(theme.RemoveStyle<SliderUiStyle>(role));
            Assert.AreEqual(0, theme.Styles.Count);
        }

        [Test]
        public void ProgressBar_SetValue_ClampsValue()
        {
            GameObject root = new GameObject("Progress", typeof(RectTransform), typeof(UiProgressBar));
            UiProgressBar progress = root.GetComponent<UiProgressBar>();

            progress.SetValue(2f);

            Assert.AreEqual(1f, progress.Value);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void ThemeValidation_UsesReferenceComparisonWithoutObjectIds()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            UiColorToken token = ScriptableObject.CreateInstance<UiColorToken>();

            theme.SetToken(token, Color.red);
            theme.SetToken(token, Color.blue);

            Assert.That(theme.ColorTokens, Has.Count.EqualTo(1));
            Assert.That(theme.Validate(), Is.Empty);
        }

        [Test]
        public void ThemeScope_SetTheme_RefreshesChildStyledElements()
        {
            GameObject root = new GameObject("Theme Scope Root");
            GameObject child = new GameObject("Styled Child");
            child.transform.SetParent(root.transform);
            UiThemeScope scope = root.AddComponent<UiThemeScope>();
            TestStyledElement element = child.AddComponent<TestStyledElement>();
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();

            scope.SetTheme(theme);

            Assert.AreEqual(1, element.ScopeRefreshCount);
            Assert.AreEqual(1, element.StyleRefreshCount);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void ThemeScope_SetTheme_RefreshesExpandedStyledComponents()
        {
            GameObject root = new GameObject("Theme Scope Root", typeof(RectTransform));
            root.SetActive(false);
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            try
            {
                UiPanel panel = AddControl<UiPanel>(root.transform);
                AddControl<UiText>(root.transform);
                AddControl<UiImage>(root.transform);
                AddControl<UiButton>(root.transform);
                AddControl<UiToggle>(root.transform);
                AddControl<UiProgressBar>(root.transform);
                AddControl<UiSlider>(root.transform);
                AddControl<UiInputField>(root.transform);
                AddControl<UiDropdown>(root.transform);
                AddControl<UiAutoLayout>(root.transform);
                UiThemeScope scope = root.AddComponent<UiThemeScope>();

                Assert.DoesNotThrow(() => scope.SetTheme(theme));
                Assert.AreSame(theme, scope.Theme);
                Assert.NotNull(panel.Background);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(theme);
            }
        }

        private static T AddControl<T>(Transform parent) where T : Component
        {
            GameObject child = new GameObject(typeof(T).Name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            T control = child.AddComponent<T>();
            Assert.NotNull(control, $"Expected a valid {typeof(T).Name} component.");
            return control;
        }

        [Test]
        public void AutoLayout_PlacesChildrenWithGap()
        {
            GameObject root = new GameObject("Layout", typeof(RectTransform), typeof(UiAutoLayout));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(300f, 100f);
            UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
            layout.padding = new RectOffset(0, 0, 0, 0);

            RectTransform first = CreateLayoutChild(root.transform, "First", 40f, 20f);
            RectTransform second = CreateLayoutChild(root.transform, "Second", 40f, 20f);

            LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);

            Assert.Less(first.anchoredPosition.x, second.anchoredPosition.x);
            Assert.GreaterOrEqual(Mathf.Abs(second.anchoredPosition.x - first.anchoredPosition.x), 40f);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void AutoLayout_WrapsChildrenOntoNextRow()
        {
            GameObject root = new GameObject("Wrapped Layout", typeof(RectTransform), typeof(UiAutoLayout));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(90f, 100f);
            UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.LocalStyle.direction = UiAutoLayoutDirection.HorizontalWrap;
            layout.LocalStyle.gap = UiFloatReference.Literal(0f);
            layout.RefreshStyle();

            RectTransform first = CreateLayoutChild(root.transform, "First", 50f, 20f);
            RectTransform second = CreateLayoutChild(root.transform, "Second", 50f, 20f);

            LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);

            Assert.Greater(Mathf.Abs(second.anchoredPosition.y - first.anchoredPosition.y), 0.1f);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void AutoLayout_PaddingAndExactWrapBoundaryReportRealMetrics()
        {
            GameObject root = new GameObject("Padded Layout", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rootRect = root.GetComponent<RectTransform>();
                rootRect.sizeDelta = new Vector2(108f, 100f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.padding = new RectOffset(10, 10, 6, 6);
                layout.LocalStyle.direction = UiAutoLayoutDirection.HorizontalWrap;
                layout.LocalStyle.gap = UiFloatReference.Literal(8f);
                layout.RefreshStyle();

                RectTransform first = CreateLayoutChild(root.transform, "First", 40f, 20f);
                RectTransform second = CreateLayoutChild(root.transform, "Second", 40f, 20f);
                first.GetComponent<LayoutElement>().minWidth = 20f;
                second.GetComponent<LayoutElement>().minWidth = 20f;

                LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);
                Assert.AreEqual(40f, layout.minWidth, 0.001f);
                Assert.AreEqual(108f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(32f, layout.preferredHeight, 0.001f);
                Assert.AreEqual(first.anchoredPosition.y, second.anchoredPosition.y, 0.001f);
                Assert.AreEqual(48f, second.anchoredPosition.x - first.anchoredPosition.x, 0.001f);

                rootRect.sizeDelta = new Vector2(107f, 100f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);
                Assert.AreEqual(60f, layout.preferredHeight, 0.001f);
                Assert.AreEqual(28f, first.anchoredPosition.y - second.anchoredPosition.y, 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void AutoLayout_NestedPreferredSizeAndFlexibleDistribution()
        {
            GameObject parent = new GameObject("Parent Layout", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform parentRect = parent.GetComponent<RectTransform>();
                parentRect.sizeDelta = new Vector2(160f, 100f);
                UiAutoLayout outer = parent.GetComponent<UiAutoLayout>();
                outer.LocalStyle.gap = UiFloatReference.Literal(10f);
                outer.LocalStyle.childAlignment = TextAnchor.MiddleCenter;
                outer.RefreshStyle();

                GameObject nested = new GameObject("Nested Layout", typeof(RectTransform), typeof(UiAutoLayout));
                nested.transform.SetParent(parent.transform, false);
                UiAutoLayout inner = nested.GetComponent<UiAutoLayout>();
                inner.padding = new RectOffset(5, 5, 0, 0);
                inner.LocalStyle.gap = UiFloatReference.Literal(4f);
                inner.RefreshStyle();

                RectTransform first = CreateLayoutChild(nested.transform, "First", 20f, 30f);
                RectTransform second = CreateLayoutChild(nested.transform, "Second", 20f, 30f);
                first.GetComponent<LayoutElement>().minWidth = 10f;
                second.GetComponent<LayoutElement>().minWidth = 10f;
                RectTransform flexible = CreateLayoutChild(parent.transform, "Flexible", 30f, 20f);
                flexible.GetComponent<LayoutElement>().flexibleWidth = 1f;

                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
                Assert.AreEqual(54f, inner.preferredWidth, 0.001f);
                Assert.AreEqual(94f, outer.preferredWidth, 0.001f);
                Assert.AreEqual(30f, outer.preferredHeight, 0.001f);
                Assert.AreEqual(54f, nested.GetComponent<RectTransform>().rect.width, 0.001f);
                Assert.AreEqual(96f, flexible.rect.width, 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void AutoLayout_ContentSizeFitterUsesNativePreferredMetrics()
        {
            GameObject root = new GameObject("Fitted Layout", typeof(RectTransform), typeof(UiAutoLayout), typeof(ContentSizeFitter));
            try
            {
                RectTransform rootRect = root.GetComponent<RectTransform>();
                rootRect.sizeDelta = new Vector2(500f, 500f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.padding = new RectOffset(4, 6, 8, 2);
                layout.LocalStyle.direction = UiAutoLayoutDirection.Vertical;
                layout.LocalStyle.gap = UiFloatReference.Literal(5f);
                layout.RefreshStyle();
                CreateLayoutChild(root.transform, "First", 40f, 20f);
                CreateLayoutChild(root.transform, "Second", 50f, 30f);
                RectTransform ignored = CreateLayoutChild(root.transform, "Ignored", 200f, 200f);
                ignored.GetComponent<LayoutElement>().ignoreLayout = true;
                ContentSizeFitter fitter = root.GetComponent<ContentSizeFitter>();
                fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);
                Assert.AreEqual(60f, rootRect.rect.width, 0.001f);
                Assert.AreEqual(65f, rootRect.rect.height, 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void AutoLayout_VerticalWrapHonorsPaddingAndAlignment()
        {
            GameObject root = new GameObject("Vertical Wrap", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rootRect = root.GetComponent<RectTransform>();
                rootRect.sizeDelta = new Vector2(120f, 108f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.padding = new RectOffset(6, 6, 10, 10);
                layout.LocalStyle.direction = UiAutoLayoutDirection.VerticalWrap;
                layout.LocalStyle.gap = UiFloatReference.Literal(8f);
                layout.LocalStyle.childAlignment = TextAnchor.MiddleRight;
                layout.RefreshStyle();

                RectTransform first = CreateLayoutChild(root.transform, "First", 20f, 40f);
                RectTransform second = CreateLayoutChild(root.transform, "Second", 20f, 40f);

                LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);
                Assert.AreEqual(32f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(first.anchoredPosition.x, second.anchoredPosition.x, 0.001f);
                Assert.AreEqual(48f, first.anchoredPosition.y - second.anchoredPosition.y, 0.001f);
                Assert.AreEqual(120f - 6f, first.anchoredPosition.x + first.rect.width * (1f - first.pivot.x), 0.001f);

                rootRect.sizeDelta = new Vector2(120f, 107f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);
                Assert.AreEqual(60f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(28f, second.anchoredPosition.x - first.anchoredPosition.x, 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [UnityTest]
        public IEnumerator ThemeScope_DisableEnableAndMovePlainAncestorInPlayMode()
        {
            yield return new EnterPlayMode();

            GameObject left = new GameObject("Left Scope", typeof(UiThemeScope));
            GameObject right = new GameObject("Right Scope", typeof(UiThemeScope));
            GameObject plainAncestor = new GameObject("Plain Ancestor", typeof(RectTransform));
            plainAncestor.transform.SetParent(left.transform, false);
            GameObject nestedObject = new GameObject("Nested Scope", typeof(UiThemeScope));
            nestedObject.transform.SetParent(plainAncestor.transform, false);
            GameObject leaf = new GameObject("Leaf", typeof(RectTransform), typeof(UiRectShape), typeof(UiPanel));
            leaf.transform.SetParent(nestedObject.transform, false);

            UiTheme first = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme second = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme nestedTheme = ScriptableObject.CreateInstance<UiTheme>();
            UiColorToken token = ScriptableObject.CreateInstance<UiColorToken>();
            first.SetToken(token, Color.red);
            second.SetToken(token, Color.blue);
            nestedTheme.SetToken(token, Color.green);

            left.GetComponent<UiThemeScope>().SetTheme(first);
            right.GetComponent<UiThemeScope>().SetTheme(second);
            UiThemeScope nested = nestedObject.GetComponent<UiThemeScope>();
            nested.SetTheme(nestedTheme);

            UiPanel panel = leaf.GetComponent<UiPanel>();
            panel.LocalStyle.fillColor = new UiColorReference { useToken = true, token = token };
            panel.RefreshThemeScope();
            panel.RefreshStyle();
            UiRectShape shape = leaf.GetComponent<UiRectShape>();
            Assert.AreEqual(Color.green, shape.color);

            nested.enabled = false;
            Assert.AreEqual(Color.red, shape.color);
            plainAncestor.transform.SetParent(right.transform, false);
            Assert.AreEqual(Color.blue, shape.color);

            nested.enabled = true;
            Assert.AreEqual(Color.green, shape.color);
            plainAncestor.transform.SetParent(left.transform, false);
            Assert.AreEqual(Color.green, shape.color);
            nested.enabled = false;
            Assert.AreEqual(Color.red, shape.color);

            Object.Destroy(left);
            Object.Destroy(right);
            Object.Destroy(first);
            Object.Destroy(second);
            Object.Destroy(nestedTheme);
            Object.Destroy(token);
            yield return new ExitPlayMode();
        }

        [Test]
        public void RectShape_ContainsLocalPoint_ExcludesRoundedCorners()
        {
            GameObject root = new GameObject("Shape", typeof(RectTransform), typeof(UiRectShape));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100f, 100f);
            UiRectShape shape = root.GetComponent<UiRectShape>();
            shape.CornerRadius = Vector4.one * 50f;

            Assert.True(shape.ContainsLocalPoint(Vector2.zero));
            Assert.True(shape.ContainsLocalPoint(new Vector2(0f, 49f)));
            Assert.False(shape.ContainsLocalPoint(new Vector2(-49f, 49f)));
            Object.DestroyImmediate(root);
        }

        [Test]
        public void RectShape_CornerRadius_AppliesOnlyToSelectedCorner()
        {
            GameObject root = new GameObject("Shape", typeof(RectTransform), typeof(UiRectShape));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100f, 100f);
            UiRectShape shape = root.GetComponent<UiRectShape>();
            shape.CornerRadius = new Vector4(30f, 0f, 0f, 0f);

            Assert.False(shape.ContainsLocalPoint(new Vector2(-49f, 49f)));
            Assert.True(shape.ContainsLocalPoint(new Vector2(49f, 49f)));
            Assert.True(shape.ContainsLocalPoint(new Vector2(49f, -49f)));
            Assert.True(shape.ContainsLocalPoint(new Vector2(-49f, -49f)));
            Object.DestroyImmediate(root);
        }

        [Test]
        public void RectShape_RoundedOutline_DoesNotSelfIntersect()
        {
            GameObject root = new GameObject("Shape", typeof(RectTransform), typeof(UiRectShape));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(260f, 70f);
            UiRectShape shape = root.GetComponent<UiRectShape>();
            shape.CornerRadius = Vector4.one * 35f;

            List<Vector2> points = shape.BuildPreviewOutlinePoints();

            Assert.False(HasNonAdjacentIntersections(points));
            Object.DestroyImmediate(root);
        }

        [Test]
        public void RectShape_BorderPreview_UsesMatchingInnerAndOuterPaths()
        {
            GameObject root = new GameObject("Shape", typeof(RectTransform), typeof(UiRectShape));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(120f, 80f);
            UiRectShape shape = root.GetComponent<UiRectShape>();
            shape.CornerRadius = new Vector4(24f, 0f, 12f, 0f);
            shape.Border = new UiBorderDefinition
            {
                color = Color.white,
                width = 8f,
                placement = UiShapeOutlinePlacement.Center
            };

            List<Vector2> outer = shape.BuildPreviewBorderOuterPoints();
            List<Vector2> inner = shape.BuildPreviewBorderInnerPoints();

            Assert.AreEqual(outer.Count, inner.Count);
            Assert.False(HasNonAdjacentIntersections(outer));
            Assert.False(HasNonAdjacentIntersections(inner));
            Assert.Greater(MaxX(outer), MaxX(inner));
            Assert.Less(MinX(outer), MinX(inner));
            Object.DestroyImmediate(root);
        }

        [Test]
        public void RectShape_BorderPreview_RespectsInsideAndOutsidePlacement()
        {
            GameObject root = new GameObject("Shape", typeof(RectTransform), typeof(UiRectShape));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100f, 100f);
            UiRectShape shape = root.GetComponent<UiRectShape>();
            shape.CornerRadius = Vector4.one * 10f;
            shape.Border = new UiBorderDefinition
            {
                color = Color.white,
                width = 6f,
                placement = UiShapeOutlinePlacement.Inside
            };

            List<Vector2> insideOuter = shape.BuildPreviewBorderOuterPoints();
            List<Vector2> insideInner = shape.BuildPreviewBorderInnerPoints();
            shape.Border = new UiBorderDefinition
            {
                color = Color.white,
                width = 6f,
                placement = UiShapeOutlinePlacement.Outside
            };
            List<Vector2> outsideOuter = shape.BuildPreviewBorderOuterPoints();
            List<Vector2> outsideInner = shape.BuildPreviewBorderInnerPoints();

            Assert.AreEqual(50f, MaxX(insideOuter), 0.01f);
            Assert.Less(MaxX(insideInner), MaxX(insideOuter));
            Assert.Greater(MaxX(outsideOuter), 50f);
            Assert.AreEqual(50f, MaxX(outsideInner), 0.01f);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void ProgressBar_SetValue_UpdatesFillAnchor()
        {
            GameObject root = new GameObject("Progress", typeof(RectTransform), typeof(UiProgressBar));
            GameObject fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(root.transform, false);
            UiProgressBar progress = root.GetComponent<UiProgressBar>();
            progress.SetFillRect(fill.GetComponent<RectTransform>());

            progress.SetValue(0.25f);

            Assert.AreEqual(0.25f, progress.FillRect.anchorMax.x);
            Assert.AreEqual(1f, progress.FillRect.anchorMax.y);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void VisibilityController_HideAndShow_UpdateInteractionAndLayoutState()
        {
            GameObject root = new GameObject("Visibility", typeof(UiVisibilityController));
            UiVisibilityController visibility = root.GetComponent<UiVisibilityController>();

            visibility.Hide();

            CanvasGroup group = root.GetComponent<CanvasGroup>();
            LayoutElement element = root.GetComponent<LayoutElement>();
            Assert.True(visibility.Hidden);
            Assert.False(group.interactable);
            Assert.False(group.blocksRaycasts);
            Assert.True(element.ignoreLayout);

            visibility.Show();

            Assert.False(visibility.Hidden);
            Assert.True(group.interactable);
            Assert.True(group.blocksRaycasts);
            Assert.False(element.ignoreLayout);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void TweenRunner_EditModeAppliesImmediatelyWithoutCreatingRunner()
        {
            GameObject root = new GameObject("Tween", typeof(CanvasGroup));
            try
            {
                CanvasGroup group = root.GetComponent<CanvasGroup>();
                UiTweenRunner.PlayAlpha(group, 0.25f, 1f, null);
                Assert.AreEqual(0.25f, group.alpha);
                Assert.IsNull(root.GetComponent<UiTweenRunner>());
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [UnityTest]
        public IEnumerator TweenRunner_LatestRequestWinsInPlayMode()
        {
            yield return new EnterPlayMode();

            GameObject root = new GameObject("Tween", typeof(RectTransform), typeof(CanvasGroup));
            CanvasGroup group = root.GetComponent<CanvasGroup>();
            RectTransform rect = root.GetComponent<RectTransform>();
            group.alpha = 1f;
            UiTweenRunner.PlayAlpha(group, 0f, 2f, null);
            UiTweenRunner.PlayAlpha(group, 0.75f, 0.01f, null);
            UiTweenRunner.PlayScale(rect, Vector3.one * 2f, 0.01f, null);

            // Give the newer transition time to complete while the old one would still be active.
            yield return new WaitForSecondsRealtime(0.1f);

            Assert.AreEqual(0.75f, group.alpha, 0.001f);
            Assert.AreEqual(Vector3.one * 2f, rect.localScale);
            Assert.AreEqual(1, root.GetComponents<UiTweenRunner>().Length);

            UiTweenRunner.PlayAlpha(group, 0f, 5f, null);
            root.SetActive(false);
            root.SetActive(true);
            Assert.AreEqual(0f, group.alpha, 0.001f);
            UiTweenRunner.PlayAlpha(group, 1f, 0f, null);
            yield return null;
            Assert.AreEqual(1f, group.alpha, 0.001f);

            Object.Destroy(root);
            yield return new ExitPlayMode();
        }

        private static RectTransform CreateLayoutChild(Transform parent, string name, float width, float height)
        {
            GameObject child = new GameObject(name, typeof(RectTransform), typeof(LayoutElement));
            child.transform.SetParent(parent, false);
            LayoutElement element = child.GetComponent<LayoutElement>();
            element.preferredWidth = width;
            element.preferredHeight = height;
            return child.GetComponent<RectTransform>();
        }

        private static bool HasNonAdjacentIntersections(IReadOnlyList<Vector2> points)
        {
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Count];
                for (int j = i + 1; j < points.Count; j++)
                {
                    if (Mathf.Abs(i - j) <= 1 || i == 0 && j == points.Count - 1)
                        continue;

                    Vector2 c = points[j];
                    Vector2 d = points[(j + 1) % points.Count];
                    if (SegmentsIntersect(a, b, c, d))
                        return true;
                }
            }

            return false;
        }

        private static float MaxX(IReadOnlyList<Vector2> points)
        {
            float value = float.MinValue;
            for (int i = 0; i < points.Count; i++)
                value = Mathf.Max(value, points[i].x);
            return value;
        }

        private static float MinX(IReadOnlyList<Vector2> points)
        {
            float value = float.MaxValue;
            for (int i = 0; i < points.Count; i++)
                value = Mathf.Min(value, points[i].x);
            return value;
        }

        private static bool SegmentsIntersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            float abC = Cross(b - a, c - a);
            float abD = Cross(b - a, d - a);
            float cdA = Cross(d - c, a - c);
            float cdB = Cross(d - c, b - c);
            return abC * abD < 0f && cdA * cdB < 0f;
        }

        private static float Cross(Vector2 left, Vector2 right)
        {
            return left.x * right.y - left.y * right.x;
        }

        private sealed class TestStyledElement : MonoBehaviour, IUiStyledElement
        {
            public int ScopeRefreshCount { get; private set; }
            public int StyleRefreshCount { get; private set; }

            public void RefreshThemeScope()
            {
                ScopeRefreshCount++;
            }

            public void RefreshStyle()
            {
                StyleRefreshCount++;
            }
        }
    }
}
