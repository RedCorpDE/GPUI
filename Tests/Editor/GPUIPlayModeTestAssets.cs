using NUnit.Framework;
using UnityEditor;

namespace RedCorp.GPUI.Tests.Editor
{
    // Unity Test Framework reconstructs an iterator over a domain reload; local
    // asset paths and captured variables are not a durable fixture boundary.
    internal static class GPUIPlayModeTestAssets
    {
        internal static string Begin(string key, string name)
        {
            string folder = "Assets/" + name + "_" + System.Guid.NewGuid().ToString("N");
            Assert.IsFalse(AssetDatabase.IsValidFolder(folder));
            SessionState.SetString(key, folder);
            return folder;
        }

        internal static string Resume(string key)
        {
            string folder = SessionState.GetString(key, string.Empty);
            Assert.IsNotEmpty(folder, "Missing GPUI fixture asset folder after domain reload.");
            Assert.IsTrue(AssetDatabase.IsValidFolder(folder), $"Missing GPUI fixture folder: {folder}");
            return folder;
        }

        internal static void Cleanup(string key)
        {
            string folder = SessionState.GetString(key, string.Empty);
            if (!string.IsNullOrEmpty(folder) && AssetDatabase.IsValidFolder(folder))
                AssetDatabase.DeleteAsset(folder);
            SessionState.EraseString(key);
        }
    }
}
