# UI Redesign Walkthrough

This file explains each phase of the redesign. It is written so that you can follow the work as if you wrote it yourself.

---

## Phase 1 — Design foundation and Welcome page

**Commit:** `feat(ui): add design foundation and welcome page`

### What and why

The reference image shows a dark, calm screen with one bright lime action. To match it, the app needs shared colors, shared styles, and small reusable parts before any screen is rebuilt. Doing this first prevents copied colors and duplicated XAML.

### Files created or modified

| File | Purpose |
|------|---------|
| `Resources/Styles/AppTheme.xaml` | Added design color tokens for the dark screens. |
| `Resources/Styles/AuthStyles.xaml` | New reusable styles for titles, input boxes, buttons, links and dividers. |
| `App.xaml` | Merged `AuthStyles.xaml` into the app resources. |
| `Resources/Images/orb_logo.svg` | The glowing green sphere from the reference. |
| `Resources/Images/icon_back.svg` | Back arrow for screens. |
| `Resources/Images/icon_wand.svg` | Wand icon for the lime action button. |
| `Resources/Images/icon_google.svg` | Google icon. |
| `Resources/Images/icon_apple.svg` | Apple icon. |
| `Resources/Images/icon_brand.svg` | Small round brand mark (top right corner). |
| `Resources/Images/eye_show.svg`, `eye_slash.svg` | Eye icons updated to a light color so they show on dark. |
| `Controls/AuthTopBar.xaml(.cs)` | Reusable top bar with a back button. |
| `Views/WelcomePage.xaml(.cs)` | New first screen. |
| `AppShell.xaml` | Welcome page added as the first route. |

### How it works

**Color tokens.** All new screens use `StaticResource` keys such as `AuthAccent` (the lime color) and `AuthSurface` (the input box color). The design is dark only, so these colors are fixed and do not change with the phone theme.

**Reusable styles.** A screen only sets a style, for example:

```xml
<Entry Style="{StaticResource AuthEntry}" />
<Button Text="Sign in" Style="{StaticResource AuthPrimaryButton}" />
```

If the lime changes later, it changes in one place.

**AuthTopBar.** A small `ContentView` that shows the round back button. A page passes a command to it with `BackCommand`.

**Welcome page flow.** `AppShell.xaml` lists `WelcomePage` first, so it opens when the app starts. Both buttons navigate with:

```csharp
await Shell.Current.GoToAsync("//AuthenticationPage");
```

The `//` prefix means an absolute route. It replaces the whole stack, so the back button on Android will not return to the welcome page after login starts.

`FlyoutBehavior="Disabled"` and `Shell.TabBarIsVisible="False"` keep the Shell from showing a flyout or tab bar.

### Build result

- `dotnet build SWT_project_advance_mobapp.csproj -f net10.0-android`: **Build succeeded**, 0 errors, 3 old warnings (in files not changed in this phase).
- Not run on an emulator in this phase. The visual result could not be checked here.

### Debug / fixes

- First draft of `WelcomePage.xaml` had a leftover behavior on a `BoxView`. It was removed and replaced with a `LinearGradientBrush` background for the top glow.

---
