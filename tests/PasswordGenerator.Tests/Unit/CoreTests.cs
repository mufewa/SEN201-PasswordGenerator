using NUnit.Framework;
using PasswordGenerator.Core;

namespace PasswordGenerator.Tests.Unit;

[TestFixture]
public class CoreTests
{
    [Test]
    public void CompletePasswordScore()
    {
        const string password = "Aa1!Aa1!Aa1!Aa1!";

        Assert.Multiple(() =>
        {
            Assert.That(PasswordStrengthEvaluator.GetScore(password), Is.EqualTo(100));
            Assert.That(PasswordStrengthEvaluator.Evaluate(password), Is.EqualTo(PasswordStrength.VeryStrong));
        });
    }
}
