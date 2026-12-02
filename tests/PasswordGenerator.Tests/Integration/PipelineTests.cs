using NUnit.Framework;
using PasswordGenerator.Core;
using PasswordGenerator.Core.Storage;

namespace PasswordGenerator.Tests.Integration;

[TestFixture]
public class PipelineTests
{
    private readonly List<string> _directories = new();

    [TearDown]
    public void TearDown()
    {
        foreach (var directory in _directories)
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
    }

    [Test]
    public void SavedOptionsProduceValidScoredPassword()
    {
        var directory = Path.Combine(Path.GetTempPath(), "SEN201-tests", Guid.NewGuid().ToString("N"));
        _directories.Add(directory);
            var store = new PreferencesStore(Path.Combine(directory, "preferences.json"));
            Assert.That(store.Save(new UserPreferences { Length = 24, IncludeNumbers = false }), Is.True);
            var saved = store.Load();
            var options = new PasswordOptions
            {
                Length = saved.Length, IncludeUppercase = saved.IncludeUppercase,
                IncludeLowercase = saved.IncludeLowercase, IncludeNumbers = saved.IncludeNumbers,
                IncludeSpecialChars = saved.IncludeSpecialChars
            };
            var password = new PasswordGeneratorService().GeneratePassword(options);
            Assert.Multiple(() =>
            {
                Assert.That(password, Has.Length.EqualTo(24));
                Assert.That(password.Any(CharacterSets.Digits.Contains), Is.False);
                Assert.That(password.Any(CharacterSets.Uppercase.Contains), Is.True);
                Assert.That(password.Any(CharacterSets.Lowercase.Contains), Is.True);
                Assert.That(password.Any(CharacterSets.Special.Contains), Is.True);
                Assert.That(PasswordStrengthEvaluator.GetScore(password), Is.GreaterThan(0));
            });
    }

    [Test]
    public void EveryLengthEightThroughSixtyFourProducesAValidScoreAndClassification()
    {
        for (var length = 8; length <= 64; length++)
        {
            var password = new PasswordGeneratorService().GeneratePassword(new PasswordOptions { Length = length });
            var score = PasswordStrengthEvaluator.GetScore(password);
            var expectedStrength = score switch
            {
                < 25 => PasswordStrength.Weak,
                < 50 => PasswordStrength.Fair,
                < 75 => PasswordStrength.Strong,
                _ => PasswordStrength.VeryStrong
            };

            Assert.That(score, Is.InRange(0, 100), $"Length {length}");
            Assert.That(PasswordStrengthEvaluator.Evaluate(password), Is.EqualTo(expectedStrength), $"Length {length}");
        }
    }
}

