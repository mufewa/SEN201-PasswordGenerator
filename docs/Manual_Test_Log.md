# Manual Test Log

TC030-TC035 below record actual results supplied by the project owner on 04 December 2026. Earlier blank cases remain unverified in this log.

| Test ID | Area | Steps | Expected Result | Actual Result | Status |
| --- | --- | --- | --- | --- | --- |
| TC001 | Launch | Start the application. | The main window opens on Generate without an error. |  |  |
| TC002 | Navigation | Open Generate, Settings, and About in sequence. | Each selected panel appears and navigation remains responsive. |  |  |
| TC003 | Generate | Generate with the default options. | A 16-character password is created. |  |  |
| TC004 | Length | Set length to 4 and generate. | A 4-character password is created. |  |  |
| TC005 | Length | Set length to 64 and generate. | A 64-character password is created. |  |  |
| TC006 | Slider | Move the length slider. | The number control shows the same value. |  |  |
| TC007 | Number control | Change the number control. | The slider moves to the same value. |  |  |
| TC008 | Character options | Select uppercase only and generate. | The password contains uppercase letters only. |  |  |
| TC009 | Character options | Select lowercase only and generate. | The password contains lowercase letters only. |  |  |
| TC010 | Character options | Select numbers only and generate. | The password contains digits only. |  |  |
| TC011 | Character options | Select special characters only and generate. | The password contains approved special characters only. |  |  |
| TC012 | Validation | Clear every character option and click Generate. | A clear prompt asks for at least one character type. |  |  |
| TC013 | Masking | Generate with mask-by-default enabled. | The generated password initially appears masked. |  |  |
| TC014 | Reveal | Click the reveal control after generation. | The actual password becomes visible. |  |  |
| TC015 | Reveal | Click the reveal control again. | The password becomes masked again. |  |  |
| TC016 | Copy | Generate, click Copy, and paste into a text field. | The actual password, not bullet characters, is pasted. |  |  |
| TC017 | Clear | Generate and click Clear. | The output clears and reveal, copy, and clear become disabled. |  |  |
| TC018 | Strength | Generate a short single-category password. | A low score and appropriate strength classification appear. |  |  |
| TC019 | Strength | Generate a long all-category password. | A high score and appropriate strength classification appear. |  |  |
| TC020 | Strength styling | Compare the strength label, bar, and callout. | Their colours consistently match the evaluated strength. |  |  |
| TC021 | Theme | Switch from Light to Dark in Settings. | Every panel remains readable with dark-theme colours. |  |  |
| TC022 | Theme | Switch from Dark to Light in Settings. | Every panel remains readable with light-theme colours. |  |  |
| TC023 | Preferences | Change theme, length, and character options with remembering enabled, then restart. | Saved preferences are restored. |  |  |
| TC024 | Reset | Change preferences, click Reset Preferences, and confirm. | Default theme and password options are restored. |  |  |
| TC025 | About | Open About. | App title, version, technology, purpose, and team details are visible. |  |  |
| TC026 | Resize | Resize the main window to its minimum size. | Controls remain usable with no important content clipped. |  |  |
| TC027 | Keyboard | Navigate the Generate screen using Tab and activate controls with the keyboard. | Focus order is logical and controls are operable. |  |  |
| TC028 | Performance | Generate five 64-character passwords with all categories. | Each password appears without noticeable delay or a crash. |  |  |


## Owner-reported final verification

| Test ID | Actual Result | Status | Date |
| --- | --- | --- | --- |
| TC030 | Clicked Copy after generating. Pasted into Notepad; actual password appeared not bullets. | Pass | 04 December 2026 |
| TC031 | Switched Dark then Light in Settings; all controls legible in both themes. | Pass | 04 December 2026 |
| TC032 | Changed theme and length, clicked Reset, confirmed; defaults restored. | Pass | 04 December 2026 |
| TC033 | Generated at length 64 five times; each completed immediately. | Pass | 04 December 2026 |
| TC034 | Set Dark theme and length 32, closed, reopened; settings restored on launch. | Pass | 04 December 2026 |
| TC035 | Tabbed through Generate page controls; focus moved in logical order. | Pass | 04 December 2026 |
