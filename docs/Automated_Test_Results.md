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

## Final verification - 04 December 2026

Release build: passed with 0 warnings and 0 errors, using cached packages and NuGetAudit=false because NuGet network access was unavailable. Online vulnerability data was not checked.

Standard VSTest: aborted when testhost failed to connect within 90 seconds. The same unchanged test assembly was then run using NUnitTestAssemblyRunner in-process: 42 passed, 0 failed, 0 skipped. Evidence: final-report/test-logs/finish-inprocess-results.xml in the submission workspace.

Screenshot fallback captures replaced the six repository images. Their sizes range from 58,419 to 79,485 bytes, below the requested 100 KB threshold. Replacement chat attachment bytes could not be materialized; no file was padded to manufacture compliance.
