using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;

namespace RedCorp.GPUI.Tests.Player
{
    public sealed class GPUIThemePropagationPlayerTests
    {
        [Test]
        public void EmptyNestedScope_InheritsOuterThemeRefreshAndAncestorMove()
        {
            UiColorToken token = ScriptableObject.CreateInstance<UiColorToken>();
            UiTheme first = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme second = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme third = ScriptableObject.CreateInstance<UiTheme>();
            first.SetToken(token, Color.red);
            second.SetToken(token, Color.green);
            third.SetToken(token, Color.blue);
            GameObject left = new GameObject("Left Scope", typeof(UiThemeScope));
            GameObject right = new GameObject("Right Scope", typeof(UiThemeScope));
            try
            {
                UiThemeScope outer = left.GetComponent<UiThemeScope>();
                outer.SetTheme(first);
                right.GetComponent<UiThemeScope>().SetTheme(second);
                GameObject nestedRoot = new GameObject("Initially Empty Scope", typeof(UiThemeScope));
                nestedRoot.transform.SetParent(left.transform, false);
                UiThemeScope nested = nestedRoot.GetComponent<UiThemeScope>();

                GameObject panelObject = new GameObject("Panel", typeof(RectTransform), typeof(UiPanel));
                panelObject.transform.SetParent(nestedRoot.transform, false);
                UiPanel panel = panelObject.GetComponent<UiPanel>();
                panel.LocalStyle.fillColor = new UiColorReference { useToken = true, token = token, value = Color.magenta };
                panel.RefreshThemeScope();
                panel.RefreshStyle();

                Assert.AreEqual(Color.red, panel.Background.color);
                outer.SetTheme(second);
                Assert.AreEqual(Color.green, panel.Background.color);
                nested.SetTheme(third);
                Assert.AreEqual(Color.blue, panel.Background.color);
                outer.SetTheme(first);
                Assert.AreEqual(Color.blue, panel.Background.color);
                nested.SetTheme(null);
                Assert.AreEqual(Color.red, panel.Background.color);
                nestedRoot.transform.SetParent(right.transform, false);
                Assert.AreEqual(Color.green, panel.Background.color);
            }
            finally
            {
                left.SetActive(false);
                right.SetActive(false);
                Object.Destroy(left);
                Object.Destroy(right);
                Object.Destroy(first);
                Object.Destroy(second);
                Object.Destroy(third);
                Object.Destroy(token);
            }
        }

        [Test]
        public void SurfaceTokens_ThemeScopeUpdatesNativeShapeAndKeepsLiteralFallbacks()
        {
            UiGradientToken gradient = ScriptableObject.CreateInstance<UiGradientToken>();
            UiCornerRadiusToken radius = ScriptableObject.CreateInstance<UiCornerRadiusToken>();
            UiBorderToken border = ScriptableObject.CreateInstance<UiBorderToken>();
            UiShadowToken shadow = ScriptableObject.CreateInstance<UiShadowToken>();
            UiTheme first = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme second = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme unmapped = ScriptableObject.CreateInstance<UiTheme>();
            GameObject root = new GameObject("Surface Token Scope", typeof(RectTransform), typeof(UiThemeScope));
            try
            {
                first.SetToken(gradient, UiGradientDefinition.Solid(Color.red));
                first.SetToken(radius, Vector4.one * 4f);
                first.SetToken(border, new UiBorderDefinition { color = Color.green, width = 2f });
                first.SetToken(shadow, new UiShadowDefinition { color = Color.black, offset = new Vector2(3f, -2f), spread = 2f });
                second.SetToken(gradient, UiGradientDefinition.Solid(Color.blue));
                second.SetToken(radius, Vector4.zero);
                second.SetToken(border, UiBorderDefinition.None);
                second.SetToken(shadow, UiShadowDefinition.None);

                GameObject surface = new GameObject("Panel", typeof(RectTransform), typeof(UiPanel));
                surface.transform.SetParent(root.transform, false);
                UiPanel panel = surface.GetComponent<UiPanel>();
                UiPanelStyleData style = panel.LocalStyle;
                style.fillMode = UiFillMode.LinearGradient;
                style.fillColor = UiColorReference.Literal(Color.white);
                style.gradient = UiGradientDefinition.Solid(Color.cyan);
                style.cornerRadius = Vector4.one * 9f;
                style.border = new UiBorderDefinition { color = Color.magenta, width = 6f };
                style.shadow = new UiShadowDefinition { color = Color.gray, offset = new Vector2(1f, 2f), spread = 1f };
                style.gradientToken = gradient;
                style.cornerRadiusToken = radius;
                style.borderToken = border;
                style.shadowToken = shadow;

                UiThemeScope scope = root.GetComponent<UiThemeScope>();
                scope.SetTheme(first);
                UiRectShape shape = panel.Background;
                Assert.NotNull(shape);
                Assert.AreEqual(Color.red, shape.Gradient.startColor);
                Assert.AreEqual(Vector4.one * 4f, shape.CornerRadius);
                Assert.AreEqual(2f, shape.Border.width);
                Assert.AreEqual(Color.green, shape.Border.color);
                Assert.NotNull(shape.Shadow);
                UiShadow existingShadow = shape.Shadow;
                Assert.True(existingShadow.gameObject.activeSelf);
                Assert.AreEqual(Color.black, existingShadow.color);
                Assert.AreEqual(new Vector2(3f, -2f), existingShadow.rectTransform.anchoredPosition);

                scope.SetTheme(second);
                Assert.AreSame(shape, panel.Background);
                Assert.AreEqual(Color.blue, shape.Gradient.startColor);
                Assert.AreEqual(Vector4.zero, shape.CornerRadius);
                Assert.AreEqual(0f, shape.Border.width);
                Assert.AreSame(existingShadow, shape.Shadow);
                Assert.False(existingShadow.gameObject.activeSelf);

                scope.SetTheme(unmapped);
                Assert.AreEqual(Color.cyan, shape.Gradient.startColor);
                Assert.AreEqual(Vector4.one * 9f, shape.CornerRadius);
                Assert.AreEqual(6f, shape.Border.width);
                Assert.AreEqual(Color.magenta, shape.Border.color);
                Assert.AreSame(existingShadow, shape.Shadow);
                Assert.True(existingShadow.gameObject.activeSelf);
                Assert.AreEqual(Color.gray, existingShadow.color);
                Assert.AreEqual(new Vector2(1f, 2f), existingShadow.rectTransform.anchoredPosition);

                scope.SetTheme(first);
                style.cornerRadiusToken = null;
                panel.RefreshStyle();
                Assert.AreEqual(Vector4.one * 9f, shape.CornerRadius);
                Assert.AreEqual(Color.red, shape.Gradient.startColor);
                Assert.AreEqual(Color.cyan, style.gradient.startColor);
                Assert.AreEqual(Vector4.one * 9f, style.cornerRadius);
                Assert.AreEqual(6f, style.border.width);
                Assert.AreEqual(Color.gray, style.shadow.color);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
                Object.Destroy(first);
                Object.Destroy(second);
                Object.Destroy(unmapped);
                Object.Destroy(gradient);
                Object.Destroy(radius);
                Object.Destroy(border);
                Object.Destroy(shadow);
            }
        }

        [Test]
        public void ExplicitSpriteTokenNullClearsPriorThemeSprite_WhileUnsetReferencePreservesNativeSprite()
        {
            UiSpriteToken token = ScriptableObject.CreateInstance<UiSpriteToken>();
            UiTheme first = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme second = ScriptableObject.CreateInstance<UiTheme>();
            Texture2D texture = new Texture2D(1, 1);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), Vector2.one * 0.5f);
            GameObject root = new GameObject("Image", typeof(RectTransform), typeof(UiImage));
            try
            {
                first.SetToken(token, sprite);
                second.SetToken(token, (Sprite)null);
                UiImage image = root.GetComponent<UiImage>();
                image.LocalStyle.sprite = new UiSpriteReference { useToken = true, token = token };
                image.ApplyImageStyle(image.LocalStyle, first);
                Assert.AreSame(sprite, image.sprite);
                image.ApplyImageStyle(image.LocalStyle, second);
                Assert.IsNull(image.sprite);

                image.ApplyImageStyle(image.LocalStyle, first);
                Assert.AreSame(sprite, image.sprite);
                image.LocalStyle.sprite = default;
                image.ApplyImageStyle(image.LocalStyle, second);
                Assert.AreSame(sprite, image.sprite);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
                Object.Destroy(sprite);
                Object.Destroy(texture);
                Object.Destroy(first);
                Object.Destroy(second);
                Object.Destroy(token);
            }
        }
    }
}
