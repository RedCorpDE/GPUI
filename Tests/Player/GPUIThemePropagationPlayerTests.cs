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
