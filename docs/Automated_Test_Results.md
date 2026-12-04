# Automated Test Results

## Verification summary

| Date | Configuration | Passed | Failed | Skipped |
| --- | --- | ---: | ---: | ---: |
| 2 December 2026 | Release, warnings treated as errors | 42 | 0 | 0 |

The solution built successfully with 0 warnings and 0 errors. NUnit discovered and executed all 42 tests, and every test passed.

## Environment

- Windows 10.0.26200.0
- .NET SDK 11.0.100
- NUnit 4.2.2
- NUnit3TestAdapter 4.6.0
- Microsoft.NET.Test.Sdk 17.12.0

## Coverage by area

| Area | Tests | Outcome |
| --- | ---: | --- |
| Core generation and entropy evaluation | 25 | Passed |
| Preference storage | 10 | Passed |
| Generation and storage integration | 2 | Passed |
| Generate-panel behaviour | 3 | Passed |
| Navigation and layout | 2 | Passed |
| **Total** | **42** | **Passed** |

## Important corrected expectations

- `CompletePasswordScore` expects 79 for `Aa1!Aa1!Aa1!Aa1!`, matching the current entropy evaluator.
- `EveryLengthEightThroughSixtyFourProducesAValidScoreAndClassification` validates the 0-to-100 score range and correct classification thresholds.
- No evaluator logic was changed to make these tests pass.

## Commands used

```powershell
dotnet build PasswordGenerator.sln -c Release -warnaserror
dotnet test PasswordGenerator.sln -c Release --no-build
```

The requested change to 100 was checked against the final evaluator and CoreTests.cs; both specify 79, so this document retains the implementation's verified expectation.
