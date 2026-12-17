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

## Phase 2 — Login screen redesign

**Commit:** `feat(auth-ui): redesign login screen`

### What and why

The login view now matches the reference image: orb, "Welcome Back!", email field, password field with eye toggle, "Remember me", "Forgot Password?", the lime "Sign in" button with the wand icon, the "Or continue with" divider, Google/Apple buttons, and the footer link.

### Files modified

| File | Change |
|------|--------|
| `Views/AuthenticationPage.xaml` | New login layout. The old sign-up grid stays for now and is replaced in phase 3. |
| `Views/AuthenticationPage.xaml.cs` | Eye toggle now sets the correct icon. |
| `ViewModels/AuthenticationViewModel.cs` | `UsernameLogin` renamed to `EmailLogin`; added `RememberMe`, `GoBackCommand`, `SocialLoginCommand`. Empty-field check before login. |
| `Services/AuthenticationService.cs` | `LoginAsync` takes an email **or** a username. If the text contains `@`, it looks up by email; otherwise by username. |

### How it works

**Email or username login.**
```csharp
var account = identifier.Contains('@')
    ? await _accountRepository.GetAccountByEmailAsync(identifier)
    : await _accountRepository.GetAccountByUsernameAsync(identifier);
```
This keeps old accounts usable while the screen asks for an email address.

**Eye toggle.**
```csharp
PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
EyeImage.Source = PasswordEntry.IsPassword ? "eye_slash.svg" : "eye_show.svg";
```
When the password is hidden the slashed eye shows. This is the reverse of the old code, which had the icons swapped.

**Social buttons.** Google and Apple have no OAuth backend yet. `SocialLoginCommand` shows a toast: "Google sign-in is coming soon." Nothing fake is logged in.

**Back button.** `GoBackCommand` runs `GoToAsync("//WelcomePage")`.

### Build result

- `dotnet build SWT_project_advance_mobapp.csproj -f net10.0-android`: **Build succeeded**, 0 errors.
- Not run on an emulator. Login with a real account was not tested here.

---

## Phase 3 — Registration screen redesign

**Commit:** `feat(auth-ui): redesign registration screen`

### What and why

The sign-up view inside `AuthenticationPage` now matches the reference: "Create Your Account?", Full Name, Email, Password with eye toggle, lime "Register" button, Google/Apple buttons, and the "Already have an account? Sign In" footer. The processing popups were also changed to the dark theme so they do not flash a white box.

### Files created or modified

| File | Change |
|------|--------|
| `Views/AuthenticationPage.xaml` | New sign-up layout. |
| `Views/AuthenticationPage.xaml.cs` | Added `OnEyeSignUpTapped` for the sign-up password eye. |
| `ViewModels/AuthenticationViewModel.cs` | Sign-up border colors now use `NormalBoxColor` / `ErrorBoxColor` instead of `Transparent` / `Red`. All validation and `SignUpAsync` logic is unchanged. |
| `Converters/StringNotEmptyConverter.cs` | New converter used to hide empty validation messages. |
| `Views/SignUpProcessingPopup.xaml`, `Views/ProcessingPopup.xaml` | Dark theme colors and shared lime button style. |

### How it works

**Full Name maps to Username.** The database column and ViewModel property are still `UsernameSignUp`. Only the label and placeholder changed. This keeps Supabase, the repository, and validation working with no schema change.

**Validation stays the same.** Typing in a field runs the existing `On...Changed` methods. They set the error text and the border color. The border uses:

```xml
<Border Style="{StaticResource AuthInputBorder}"
        Stroke="{Binding UsernameSignUpBox}">
```

and the message uses the converter:

```xml
<Label Text="{Binding UsernameSignUpMessage}"
       IsVisible="{Binding UsernameSignUpMessage, Converter={StaticResource StringNotEmpty}}" />
```

So an empty message takes no space.

**Old popup logic.** `SignUpProcessingPopup` still shows `IsBusy` while the account is created. On "Continue" it calls `ShowLoginCommand` when sign-up worked, or `ShowSignUpCommand` when it failed.

### Build result

- `dotnet build SWT_project_advance_mobapp.csproj -f net10.0-android`: **Build succeeded**, 0 errors.
- Not run on an emulator. Sign-up against Supabase was not tested here.

---

## Phase 4 — Forgot password redesign

**Commit:** `feat(auth-ui): redesign forgot password screen`

### What and why

The Forgot Password screen now matches the reference: "Forgot Password?", subtitle, email field and the lime "Send Code" button. The other two steps of the same flow (verification code and new password) use the same look so the flow feels like one product.

### Files modified

| File | Change |
|------|--------|
| `Views/ForgotPasswordPages/ForgotPasswordPage.xaml` | New design with orb, back bar and lime "Send Code" that runs the existing `SubmitEmailCommand`. |
| `Views/ForgotPasswordPages/EmailVerificationPage.xaml` | Same dark design for the code step. Keeps resend link and countdown bindings. |
| `Views/ForgotPasswordPages/ChangePasswordPage.xaml(.cs)` | Same dark design for the new-password step, with eye toggles for both fields. |
| `ViewModels/ForgotPasswordViewModel.cs` | Added `GoBackCommand` and `GoToLoginCommand`. Code is now 5 digits to match the on-screen text. |

### How it works

**Send Code flow is unchanged.** `SubmitEmailCommand` shows `ProcessingPopup`, sends the code by email, then `ContinueAsync` navigates to `EmailVerificationPage`.

**Back button.** `GoBackCommand` calls `GoToAsync("..")`. Shell pops the current page and returns to the previous step. `GoToLoginCommand` uses `//AuthenticationPage` to go straight to login.

**5-digit code.** The old code used 6 digits, but the reference text says "5-digit". The change is one line:

```csharp
var code = Random.Shared.Next(10000, 100000).ToString();
```

### Build result

- `dotnet build SWT_project_advance_mobapp.csproj -f net10.0-android`: **Build succeeded**, 0 errors.
- Not run on an emulator. Sending a real code by email was not tested here.

---

## Phase 5 — Navigation integration

**Commit:** `feat(navigation): integrate authentication flow`

### What and why

All screens now connect into one flow:

```
App launch -> WelcomePage
Welcome "Get Started" / "I have an account" -> AuthenticationPage (login)
Login "Sign up" -> sign-up view (same page, IsSignUpVisible)
Sign-up success -> back to login view
Login "Forgot Password?" -> ForgotPasswordPage -> EmailVerificationPage -> ChangePasswordPage
Change password success -> AuthenticationPage (login)
Login success -> MainPage
MainPage logout -> AuthenticationPage (login)
```

### Files modified

| File | Change |
|------|--------|
| `Views/AuthenticationPage.xaml.cs` | `OnAppearing` resets the page to the login view. |

`AppShell.xaml` (phase 1) starts on `WelcomePage`, and `AppShell.xaml.cs` already registers the three forgot-password routes.

### How it works

When the user logs out or finishes a password change, the app goes to `//AuthenticationPage`. Without a reset, the page could still show the sign-up view from an earlier session. `OnAppearing` fixes this:

```csharp
protected override void OnAppearing()
{
    base.OnAppearing();
    if (BindingContext is ViewModels.AuthenticationViewModel viewModel)
    {
        viewModel.ShowLoginCommand.Execute(null);
    }
}
```

`ShowLoginCommand` only changes `IsLoginVisible` / `IsSignUpVisible`. It does not touch account data.

### Build result

- `dotnet build SWT_project_advance_mobapp.csproj -f net10.0-android`: **Build succeeded**, 0 errors.
- Not run on an emulator. The full click-through flow was not tested here.

---

## Phase 6 — Responsiveness and usability

**Commit:** `fix(ui): refine responsiveness and usability`

### What and why

Small screens, tall screens, and fingers need extra care. This phase fixes layout stiffness and small tap targets.

### Files modified

| File | Change |
|------|--------|
| `Views/WelcomePage.xaml` | Content and buttons now share a `Grid` with `*` / `Auto` rows. The buttons stay at the bottom; the content scrolls if the screen is short. |
| `Views/ForgotPasswordPages/ForgotPasswordPage.xaml` | Removed the fixed `Margin="0,340,0,0"` spacer. The footer is pinned to the bottom row, so it never overlaps or floats in the middle. |
| `Views/AuthenticationPage.xaml`, `Views/ForgotPasswordPages/ChangePasswordPage.xaml` | Eye icons now sit inside a 44x44 grid. The tap area is bigger, the icon stays 20x20. |
| `Views/AuthenticationPage.xaml` | "Forgot Password?" has extra padding so it is easier to tap. |
| `Resources/Images/icon_google.svg`, `icon_apple.svg`, `icon_wand.svg` | Native size set to 20x20 so the icons fit inside buttons. |

### How it works

**Pinned footer with scrolling form.**
```xml
<Grid RowDefinitions="*,Auto">
    <ScrollView Grid.Row="0"> ...form... </ScrollView>
    <HorizontalStackLayout Grid.Row="1"> ...footer... </HorizontalStackLayout>
</Grid>
```
Row `*` takes the free space. Row `Auto` takes only what the footer needs. On a small screen, the form scrolls and the footer stays reachable.

**Tap targets.** The full-width auth screens already use a `MaximumWidthRequest="480"` stack, so on tablets the form does not stretch too wide.

### Build result

- `dotnet build SWT_project_advance_mobapp.csproj -f net10.0-android`: **Build succeeded**, 0 errors.
- Not run on an emulator. Layout on real screen sizes was not viewed here.

---

## Commit log

| Commit | Message |
|--------|---------|
| `1092e3f` | `feat(ui): add design foundation and welcome page` |
| `f1d7cf7` | `feat(auth-ui): redesign login screen` |
| `d9a7444` | `feat(auth-ui): redesign registration screen` |
| `338e29d` | `feat(auth-ui): redesign forgot password screen` |
| `d688895` | `feat(navigation): integrate authentication flow` |
| _(this phase)_ | `fix(ui): refine responsiveness and usability` |

## Notes and limits

- Google/Apple buttons show a "Coming soon" toast. No OAuth backend exists.
- Login accepts an email address or a username. Old accounts still work.
- Verification codes are now 5 digits to match the on-screen text.
- The two old modified files (`Resources/Raw/gmailsettings.json`, `SWT_project_advance_mobapp.csproj`) were not staged.
- No emulator test was done in this session. Please run the app on the Pixel 7 emulator and check each screen.
