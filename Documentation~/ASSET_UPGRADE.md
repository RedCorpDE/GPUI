# Serialized asset upgrade notes (pre-RC)

Unity resolves MonoBehaviour and ScriptableObject script identity through imported MonoScript assets and serialized GUID/file ID references. Unity's [script naming instructions](https://docs.unity3d.com/6000.0/Documentation/Manual/naming-scripts.html) describe ambiguity when a file contains multiple classes and no matching filename.

Earlier GPUI main stored the concrete token and role/style ScriptableObjects together in `Runtime/Tokens/UiTokens.cs` and `Runtime/Styles/UiStyleData.cs`, without a matching primary concrete class. This prevented a reliable per-type script identity from being established by source alone. All 28 concrete token/role/style types now have matching script filenames and unique new metadata, with **unchanged full type names, assembly and serialized field names**. The original source files and their old metadata GUIDs remain. The prior `UiFrameworkProjectSettings` type was the sole concrete UnityEngine.Object-derived type in `UiCoreTypes.cs`: its original GUID `30b916dcfdf7cda4ba012f90218ddb87` follows that type to `UiFrameworkProjectSettings.cs`; the remaining enum/interface/event definitions receive independent metadata.

The exact previous package revision `c31dfe74f7713755d6890597c207a04106ecf0bd` contains no tracked .asset, .prefab or .unity fixtures, so there are no repository-owned persisted references to bulk-migrate. This tells us nothing about external consumer projects. Their contents are not inspected or rewritten.

## Before updating an existing project

1. Commit or back up your project including Assets and meta files. Record the previous working GPUI package revision.
2. Open the previous version and verify any existing token, role, theme, style subasset, settings and prefab references. Export or record authored configuration that cannot be recovered from Inspector fields alone.
3. Install the update in a disposable copy. Reopen Unity and inspect the Console, theme/token assets and all relevant prefab references. Run the package's persistence tests. If any assets show Missing Script, **stop**; do not save over or remove unknown assets.
4. If the previous script importer produced unusable or ambiguous references, restore the previous backup for inspection, create correctly typed replacement assets in the updated copy, and intentionally transfer authored values/reassign references. Do not globally replace script GUIDs in YAML: the ambiguous legacy files can represent different types and local file IDs.
5. Verify the upgraded Light/Dark starter kit, each existing theme, prefab variants, scene references, player settings preloads, builds and reopening the editor before adopting this version in a production project.

The starter kit and project settings creation workflows refuse to overwrite unrelated or unreadable assets. No automatic migration or GUID rewriting is provided for unknown external data. The matching-file fix is source-backed, not proof of actual Unity serialization behavior. Run `EveryConcreteTokenHasItsOwnPersistentScriptIdentity`, `StarterKit_SavesAllRolesStylesTokensAndPreservesEditsOnRepeat`, and the project-settings identity test on the supported minimum and selected current LTS editor. In addition to save/reimport, close and reopen the editor and verify the assets in a clean clone before release.
