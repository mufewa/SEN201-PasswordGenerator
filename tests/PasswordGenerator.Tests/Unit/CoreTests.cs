using NUnit.Framework;
using PasswordGenerator.Core;

namespace PasswordGenerator.Tests.Unit;

[TestFixture]
public class CoreTests
{
    private readonly PasswordGeneratorService _generator = new();
    [Test] public void Defaults() { var o = new PasswordOptions(); Assert.Multiple(() => { Assert.That(o.Length, Is.EqualTo(16)); Assert.That(o.IncludeUppercase, Is.True); Assert.That(o.IncludeLowercase, Is.True); Assert.That(o.IncludeNumbers, Is.True); Assert.That(o.IncludeSpecialChars, Is.True); }); }
    [Test] public void MinimumLength() => Assert.That(PasswordOptions.MinLength, Is.EqualTo(4));
    [Test] public void MaximumLength() => Assert.That(PasswordOptions.MaxLength, Is.EqualTo(64));
    [Test] public void AnySelectedSet() { for (var i = 0; i < 4; i++) { var o = new PasswordOptions { IncludeUppercase = i == 0, IncludeLowercase = i == 1, IncludeNumbers = i == 2, IncludeSpecialChars = i == 3 }; Assert.That(o.HasAnyCharacterSet, Is.True); } }
    [Test] public void NoSelectedSet() => Assert.That(new PasswordOptions { IncludeUppercase = false, IncludeLowercase = false, IncludeNumbers = false, IncludeSpecialChars = false }.HasAnyCharacterSet, Is.False);
    [Test] public void SelectedSetsInOrder() { var o = new PasswordOptions(); Assert.That(o.GetSelectedSets(), Is.EqualTo(new[] { CharacterSets.Uppercase, CharacterSets.Lowercase, CharacterSets.Digits, CharacterSets.Special })); o.IncludeLowercase = false; o.IncludeSpecialChars = false; Assert.That(o.GetSelectedSets(), Is.EqualTo(new[] { CharacterSets.Uppercase, CharacterSets.Digits })); }
    [Test] public void UppercaseAlphabet() => Assert.That(CharacterSets.Uppercase, Is.EqualTo("ABCDEFGHIJKLMNOPQRSTUVWXYZ"));
    [Test] public void LowercaseAlphabet() => Assert.That(CharacterSets.Lowercase, Is.EqualTo("abcdefghijklmnopqrstuvwxyz"));
    [Test] public void DecimalDigits() => Assert.That(CharacterSets.Digits, Is.EqualTo("0123456789"));
    [Test] public void SpecialCharacters() => Assert.That(CharacterSets.Special, Is.EqualTo("!@#$%^&*"));
    [Test] public void EmptyScore() => Assert.That(PasswordStrengthEvaluator.GetScore(""), Is.Zero);
    [Test] public void WeakSingleCharacter() => Assert.That(PasswordStrengthEvaluator.Evaluate("a"), Is.EqualTo(PasswordStrength.Weak));
    [Test] public void CompletePasswordScore() { const string p = "Aa1!Aa1!Aa1!Aa1!"; Assert.Multiple(() => { Assert.That(PasswordStrengthEvaluator.GetScore(p), Is.EqualTo(79)); Assert.That(PasswordStrengthEvaluator.Evaluate(p), Is.EqualTo(PasswordStrength.VeryStrong)); }); }
    [Test] public void StrengthDescriptions() { Assert.Multiple(() => { Assert.That(PasswordStrengthEvaluator.GetDescription(PasswordStrength.Weak), Is.EqualTo("This password can be guessed quickly. Increase the length and use more character types.")); Assert.That(PasswordStrengthEvaluator.GetDescription(PasswordStrength.Fair), Is.EqualTo("This password offers moderate protection. A longer password with more character types will improve it.")); Assert.That(PasswordStrengthEvaluator.GetDescription(PasswordStrength.Strong), Is.EqualTo("This password is strong. It has good entropy and would take significant effort to brute-force.")); Assert.That(PasswordStrengthEvaluator.GetDescription(PasswordStrength.VeryStrong), Is.EqualTo("This password is highly secure. Its entropy makes it resistant to brute-force attacks.")); }); }
    [Test] public void LengthFour() => Assert.That(_generator.GeneratePassword(new PasswordOptions { Length = 4 }), Has.Length.EqualTo(4));
    [Test] public void LengthSixtyFour() => Assert.That(_generator.GeneratePassword(new PasswordOptions { Length = 64 }), Has.Length.EqualTo(64));
    [Test] public void UppercaseOnly() => Assert.That(_generator.GeneratePassword(new PasswordOptions { IncludeLowercase = false, IncludeNumbers = false, IncludeSpecialChars = false }).All(CharacterSets.Uppercase.Contains), Is.True);
    [Test] public void LowercaseOnly() => Assert.That(_generator.GeneratePassword(new PasswordOptions { IncludeUppercase = false, IncludeNumbers = false, IncludeSpecialChars = false }).All(CharacterSets.Lowercase.Contains), Is.True);
    [Test] public void DigitsOnly() => Assert.That(_generator.GeneratePassword(new PasswordOptions { IncludeUppercase = false, IncludeLowercase = false, IncludeSpecialChars = false }).All(CharacterSets.Digits.Contains), Is.True);
    [Test] public void SpecialOnly() => Assert.That(_generator.GeneratePassword(new PasswordOptions { IncludeUppercase = false, IncludeLowercase = false, IncludeNumbers = false }).All(CharacterSets.Special.Contains), Is.True);
    [Test] public void AllCategoriesAtTwenty() { var p = _generator.GeneratePassword(new PasswordOptions { Length = 20 }); Assert.Multiple(() => { Assert.That(p.Any(CharacterSets.Uppercase.Contains), Is.True); Assert.That(p.Any(CharacterSets.Lowercase.Contains), Is.True); Assert.That(p.Any(CharacterSets.Digits.Contains), Is.True); Assert.That(p.Any(CharacterSets.Special.Contains), Is.True); }); }
    [Test] public void NullOptions() => Assert.Throws<ArgumentNullException>(() => _generator.GeneratePassword(null!));
    [Test] public void NoSets() => Assert.Throws<ArgumentException>(() => _generator.GeneratePassword(new PasswordOptions { IncludeUppercase = false, IncludeLowercase = false, IncludeNumbers = false, IncludeSpecialChars = false }));
    [Test] public void LengthThree() => Assert.Throws<ArgumentOutOfRangeException>(() => _generator.GeneratePassword(new PasswordOptions { Length = 3 }));
    [Test] public void LengthSixtyFive() => Assert.Throws<ArgumentOutOfRangeException>(() => _generator.GeneratePassword(new PasswordOptions { Length = 65 }));
}
