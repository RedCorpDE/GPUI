using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIThemePropagationEditorTests
    {
        [Test]
        public void SameRoleReplacement_PersistsRetiredStyleOwnerForUnscopedReferences()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIThemePropagationTest");
            UiFrameworkProjectSettings previous = UiThemeLookup.ProjectSettingsOverride;
            try
            {
                AssetDatabase.CreateFolder("Assets", folder.Substring("Assets/".Length));
                string themePath = $"{folder}/Theme.asset";
                UiTheme theme = GPUIThemeStudioAssetUtility.CreateTheme(themePath);
                UiStyleRole role = GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Button, $"{folder}/Role.asset");
                ButtonUiStyle retired = ScriptableObject.CreateInstance<ButtonUiStyle>();
                retired.name = "Retired";
                retired.Role = role;
                ButtonUiStyle replacement = ScriptableObject.CreateInstance<ButtonUiStyle>();
                replacement.name = "Replacement";
                replacement.Role = role;

                GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(theme, retired, themePath);
                GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(theme, replacement, themePath);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(themePath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);

                UiTheme reloaded = AssetDatabase.LoadAssetAtPath<UiTheme>(themePath);
                ButtonUiStyle oldReference = null;
                ButtonUiStyle currentStyle = null;
                foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(themePath))
                {
                    if (asset is ButtonUiStyle style)
                    {
                        if (style.name == "Retired")
                            oldReference = style;
                        if (style.name == "Replacement")
                            currentStyle = style;
                    }
                }

                Assert.NotNull(oldReference);
                Assert.NotNull(currentStyle);
                Assert.AreEqual(1, reloaded.Styles.Count);
                Assert.AreSame(currentStyle, reloaded.Styles[0]);
                Assert.AreSame(reloaded, oldReference.OwnerTheme);
                UiThemeLookup.ProjectSettingsOverride = null;
                UiTheme fallback = UiThemeLookup.FindActiveTheme(null, oldReference);
                Assert.AreSame(reloaded, fallback);
                Assert.AreSame(currentStyle, UiStyleResolver.ResolveEffectiveStyle(oldReference, fallback));
            }
            finally
            {
                UiThemeLookup.ProjectSettingsOverride = previous;
                AssetDatabase.DeleteAsset(folder);
            }
        }
    }
}
