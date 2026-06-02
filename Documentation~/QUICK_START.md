# RedCorp GPUI Quick Start

1. Create a `UiTheme` asset with `Assets > Create > RedCorp GPUI > Theme`.
2. Create token assets, such as `UiColorToken`, from the `RedCorp GPUI/Tokens` create menu.
3. Create role assets, such as `ButtonStyleRole`, from the `RedCorp GPUI/Roles` create menu.
4. Open `Window > RedCorp GPUI > Theme Studio`.
5. Select the theme, create or assign color/spacing token assets, set or remove token mappings, create matching roles, create or replace starter styles, choose a preview state, and review validation messages.
6. Add `UiThemeScope` to a Canvas or UI subtree and assign the theme.
7. Create UI objects from `GameObject > UI > RedCorp GPUI`.
8. Switch the scope theme at runtime with `UiThemeScope.SetTheme(nextTheme)`.

The pre-RC build intentionally focuses on the first complete authoring loop. Toggle, Progress Bar, Slider, Input Field, and Dropdown are included as the first expanded controls, while windows, dialogs, tabs, CSS import, Input System, Localization, and final sample polish remain deferred.
