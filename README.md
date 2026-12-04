# SEN201 Password Generator

A Windows desktop password generator developed by SEN201 Group 9 at Pan-Atlantic University. The application generates cryptographically secure passwords, evaluates password strength using entropy, stores user preferences, and provides accessible light and dark themes.

## Features

- Password lengths from 4 to 64 characters
- Uppercase, lowercase, number, and special-character options
- Cryptographically secure random generation
- Entropy-based score and Weak, Fair, Strong, or Very Strong classification
- Mask, reveal, copy, and clear controls
- Saved preferences with optional remember-settings behaviour
- Light and dark themes
- Responsive Generate, Settings, and About screens

## Screenshots

| Light theme | Dark theme |
| --- | --- |
| ![Generate screen in light theme](docs/screenshots/generate-light.png) | ![Generate screen in dark theme](docs/screenshots/generate-dark.png) |
| ![Settings screen in light theme](docs/screenshots/settings-light.png) | ![Settings screen in dark theme](docs/screenshots/settings-dark.png) |
| ![About screen in light theme](docs/screenshots/about-light.png) | ![About screen in dark theme](docs/screenshots/about-dark.png) |

## Technology

- C# and .NET 11
- Windows Forms
- NUnit 4.2.2
- NUnit3TestAdapter 4.6.0
- Microsoft.NET.Test.Sdk 17.12.0

## Prerequisites

- Windows 10 or later
- .NET SDK 11.0.100 or a compatible .NET 11 SDK

## Team

| Name | Matriculation Number | Role |
| --- | --- | --- |
| Adekoya Oluwamufewa | 25120111001 | Team Lead and Core Developer |
| Agbroko Oghenegare | 25120111004 | UI Developer and System Modeller |
| Okeowo Ayodele | 25120111041 | Quality Assurance and Documentation |

## Build and run

From the repository root:

```powershell
dotnet restore PasswordGenerator.sln
dotnet build PasswordGenerator.sln -c Release -warnaserror
dotnet run --project src\PasswordGenerator\PasswordGenerator.csproj
```

## Test

```powershell
dotnet test PasswordGenerator.sln -c Release
```

The verified integrated result is 42 passed, 0 failed, and 0 skipped. See [Automated Test Results](docs/Automated_Test_Results.md) and [Manual Test Log](docs/Manual_Test_Log.md).

## Project structure

```text
src/
  PasswordGenerator.Core/   Generation, scoring, models, and preference storage
  PasswordGenerator/        Windows Forms application and UI panels
tests/
  PasswordGenerator.Tests/  Unit, integration, and UI tests
docs/
  screenshots/              Application screenshots
```

## Architecture

The solution separates the reusable core logic from the Windows Forms interface. `PasswordGenerator.Core` owns generation, entropy scoring, options, and preference persistence. `PasswordGenerator` owns presentation and navigation. `PasswordGenerator.Tests` exercises the core, storage, integration pipeline, and key UI behaviour.

## Acknowledgements

Developed for SEN201 Software Engineering at Pan-Atlantic University. Repository: [mufewa/SEN201-PasswordGenerator](https://github.com/mufewa/SEN201-PasswordGenerator).
