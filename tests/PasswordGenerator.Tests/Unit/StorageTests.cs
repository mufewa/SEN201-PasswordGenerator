using NUnit.Framework;
using PasswordGenerator.Core.Storage;

namespace PasswordGenerator.Tests.Unit;

[TestFixture]
public class StorageTests
{
    private string _path = null!;
    [SetUp] public void SetUp() => _path = Path.Combine(Path.GetTempPath(), "SEN201-tests", Guid.NewGuid().ToString("N"), "preferences.json");
    [TearDown] public void TearDown() { if (File.Exists(_path)) File.Delete(_path); var directory = Path.GetDirectoryName(_path)!; if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    private static void AssertDefaults(UserPreferences p) { Assert.Multiple(() => { Assert.That(p.Length, Is.EqualTo(16)); Assert.That(p.IncludeUppercase, Is.True); Assert.That(p.IncludeLowercase, Is.True); Assert.That(p.IncludeNumbers, Is.True); Assert.That(p.IncludeSpecialChars, Is.True); Assert.That(p.Theme, Is.EqualTo("Light")); Assert.That(p.HideByDefault, Is.True); Assert.That(p.RememberPreferences, Is.True); }); }
    [Test] public void MissingFileLoadsDefaults() => AssertDefaults(new PreferencesStore(_path).Load());
    [Test] public void SaveLoadRoundTripsEveryField() { var s = new PreferencesStore(_path); var p = new UserPreferences { Length = 31, IncludeUppercase = false, IncludeLowercase = false, IncludeNumbers = false, IncludeSpecialChars = false, Theme = "Dark", HideByDefault = false, RememberPreferences = true }; Assert.That(s.Save(p), Is.True); var r = s.Load(); Assert.Multiple(() => { Assert.That(r.Length, Is.EqualTo(p.Length)); Assert.That(r.IncludeUppercase, Is.EqualTo(p.IncludeUppercase)); Assert.That(r.IncludeLowercase, Is.EqualTo(p.IncludeLowercase)); Assert.That(r.IncludeNumbers, Is.EqualTo(p.IncludeNumbers)); Assert.That(r.IncludeSpecialChars, Is.EqualTo(p.IncludeSpecialChars)); Assert.That(r.Theme, Is.EqualTo(p.Theme)); Assert.That(r.HideByDefault, Is.EqualTo(p.HideByDefault)); Assert.That(r.RememberPreferences, Is.EqualTo(p.RememberPreferences)); }); }
    [Test] public void CorruptJsonLoadsDefaults() { Directory.CreateDirectory(Path.GetDirectoryName(_path)!); File.WriteAllText(_path, "{"); AssertDefaults(new PreferencesStore(_path).Load()); }
    [Test] public void LengthTwoClampsToFour() { WriteJson("{\"Length\":2}"); Assert.That(new PreferencesStore(_path).Load().Length, Is.EqualTo(4)); }
    [Test] public void LengthNinetyNineClampsToSixtyFour() { WriteJson("{\"Length\":99}"); Assert.That(new PreferencesStore(_path).Load().Length, Is.EqualTo(64)); }
    [Test] public void UnknownThemeNormalizesToLight() { WriteJson("{\"Theme\":\"Blue\"}"); Assert.That(new PreferencesStore(_path).Load().Theme, Is.EqualTo("Light")); }
    [Test] public void DarkThemeRemainsDark() { WriteJson("{\"Theme\":\"Dark\"}"); Assert.That(new PreferencesStore(_path).Load().Theme, Is.EqualTo("Dark")); }
    [Test] public void SaveCreatesMissingDirectory() { Assert.That(new PreferencesStore(_path).Save(new UserPreferences()), Is.True); Assert.That(Directory.Exists(Path.GetDirectoryName(_path)), Is.True); }
    [Test] public void SaveReturnsTrueOnSuccess() => Assert.That(new PreferencesStore(_path).Save(new UserPreferences()), Is.True);
    [Test] public void RememberOffSavesOnlyGlobalSettings() { var s = new PreferencesStore(_path); Assert.That(s.Save(new UserPreferences { Length = 31, IncludeUppercase = false, IncludeLowercase = false, IncludeNumbers = false, IncludeSpecialChars = false, Theme = "Dark", HideByDefault = false, RememberPreferences = false }), Is.True); var r = s.Load(); Assert.Multiple(() => { Assert.That(r.Length, Is.EqualTo(16)); Assert.That(r.IncludeUppercase, Is.True); Assert.That(r.IncludeLowercase, Is.True); Assert.That(r.IncludeNumbers, Is.True); Assert.That(r.IncludeSpecialChars, Is.True); Assert.That(r.Theme, Is.EqualTo("Dark")); Assert.That(r.HideByDefault, Is.False); Assert.That(r.RememberPreferences, Is.False); }); }
    private void WriteJson(string json) { Directory.CreateDirectory(Path.GetDirectoryName(_path)!); File.WriteAllText(_path, json); }
}
