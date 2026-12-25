# GPUI 1.0.0 release candidate
The package is a source candidate, not a verified commercial release. The license remains an internal-evaluation placeholder. Do not tag or distribute until the maintainer approves licensing/provenance and the runtime matrix passes.

## Supported-platform rehearsal
| Editor | Native UI package | Required test |
|---|---|---|
| 6000.5.11f1 | 2.5.x bundled uGUI/TMP | Compatibility-floor import; EditMode and PlayMode; Mono and IL2CPP desktop players |
| 6000.7.1f1 | 2.7.x bundled uGUI/TMP | Intended LTS production baseline; same checks; IL2CPP target(s) used by the product |
| 6000.7.1f1 | same | Separate experimental CoreCLR desktop Player on supported Windows/macOS/Linux host |

Unity 6.5 is a compatibility floor, not the current LTS recommendation. Unity 6.7's CoreCLR backend is experimental and desktop-Player-only; the Editor still uses Mono. Use .NET Standard 2.1 to keep the runtime API portable. No .NET 10-only API or CoreCLR-specific dependency is required. Do not present an experimental backend or an untested device as supported production deployment.

uGUI 2.6 changed custom LayoutGroup/ILayoutElement maximum-size contracts. GPUI uses the documented Unity version define and the matching overload for the editor-bundled uGUI package. Run both branches: [6.5 native source](https://github.com/Unity-Technologies/uGUI/blob/6000.5/com.unity.ugui/Runtime/UGUI/UI/Core/Layout/LayoutGroup.cs), [6.7 native source](https://github.com/Unity-Technologies/uGUI/blob/6000.7/com.unity.ugui/Runtime/UGUI/UI/Core/Layout/LayoutGroup.cs). Do not pin an incompatible older uGUI package into a newer editor. Known Unity issue [UUM-168088](https://unity.com/releases/editor/whats-new/6000.7.1f1) reinforces the need for actual compilation. See [CoreCLR](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/coreclr).

## Clean project and actual entry point
1. Create a disposable clean project on each exact editor version. Install GPUI through Package Manager using `https://github.com/RedCorpDE/GPUI.git#<reviewed-commit>` (substitute the actual reviewed commit). Use permitted repository access. Do not mistake a moving branch for a release artifact.
2. Verify package resolution and assembly compilation without separate TMP. Setup Diagnostics must identify the installed uGUI and TMP assembly; set up the default TMP font explicitly if missing.
3. Create the Starter Kit twice; verify user-owned theme/token/style assets and prefab references remain unchanged. Generate a gallery and exercise the [quick start](QUICK_START.md). Confirm existing canvas/input infrastructure is not replaced. Edit theme tokens and a style, Undo them, then save/reimport the scene and prefab. Check explicit project default/preloading and [legacy asset identities](ASSET_UPGRADE.md).
4. With keyboard/controller and mouse/touch, exercise selection, dropdown selection, slider, toggle, input, and Light/Dark. Hide a selected subtree with and without a focus destination. Check authored non-unit button/slider scale, hidden interaction restoration, and re-enable/focus state.
5. Create the Settings Panel Reference, exercise theme events and slider/meter, save/reimport the Card and Toolbar templates and verify disabled-action navigation and host exits. Rehearse Modal Reference with native pointer and cancel, prior selection restoration, disabled/destroyed focus, host disable, multiple UIs and explicit gameplay input leases; confirm the local background is blocked and no unrelated UI is implicitly owned. Exercise nested layouts, vertical/horizontal/wrapping plus native maximum sizes in 6.7, additive scenes, theme moves, and Enter Play Mode with domain reload both enabled and disabled.

## Automated tests and players
Add `"testables": ["com.redcorp.gpui"]` to the clean project's Packages/manifest.json (preserve other testable entries). Use Window > General > Test Runner to run EditMode and all PlayMode tests. The `RedCorp.GPUI.Tests.Player` assembly has no Editor-only references and is intended for native standalone-player smoke tests.

Select each actual target/backend and API compatibility level **.NET Standard 2.1** in Player settings; for standalone players use the [Test Runner player workflow](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/running-tests/workflow-run-playmode-test-standalone). Run Player smoke tests including layout limits and capped redistribution, tween completion/idle, control scale, visibility focus, and decorative layout. Build a gallery scene without test assemblies in the shipping configuration. Check actual deployment boot, input and rendering. Repeat with CoreCLR only in the experimental 6.7 desktop configuration. Save editor and player build logs, test XML and screenshots; report actual results and failures rather than inferred success.

## Performance and release gates
Profile an example real menu and repeated interactions after warm-up, including layout, shape/shadow rebuilds and tween idle/active frame time. Buffer reuse and sleeping runners reduce avoidable work by inspection; no allocation or timing measurement has been performed. Inspect package import, package upgrade, remove/reinstall and serialized asset/prefab references. Review license, author-owned sample assets and package distribution. All editor/player/IL2CPP/CoreCLR execution and performance gates remain open until evidence is collected.
