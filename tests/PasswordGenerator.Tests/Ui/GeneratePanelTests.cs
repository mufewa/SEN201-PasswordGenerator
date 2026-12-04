// These tests require public test properties on GeneratePanel. See HOW_TO_ADD.md.
using NUnit.Framework;
using PasswordGenerator.Core;
using PasswordGenerator.UI;

namespace PasswordGenerator.Tests.Ui;

[TestFixture]
[Apartment(System.Threading.ApartmentState.STA)]
public class GeneratePanelTests
{
    [Test]
    public void StartsEmptyWithDefaultOptions()
    {
        using var panel = new GeneratePanel();
        Assert.Multiple(() =>
        {
            Assert.That(panel.CurrentPassword, Is.Empty);
            Assert.That(panel.LengthValue, Is.EqualTo(16));
            Assert.That(panel.CopyEnabled, Is.False);
            Assert.That(panel.ShowEnabled, Is.False);
        });
    }

    [Test]
    public void GenerateMaskRevealAndClearWork()
    {
        using var panel = new GeneratePanel { MaskByDefault = true };
        panel.Options = new PasswordOptions { Length = 20 };
        panel.Generate();
        Assert.That(panel.CurrentPassword, Has.Length.EqualTo(20));
        Assert.That(panel.DisplayedPassword, Is.EqualTo(new string('\u2022', 20)));
        panel.Reveal();
        Assert.That(panel.DisplayedPassword, Is.EqualTo(panel.CurrentPassword));
        panel.ClearPassword();
        Assert.Multiple(() =>
        {
            Assert.That(panel.CurrentPassword, Is.Empty);
            Assert.That(panel.CopyEnabled, Is.False);
            Assert.That(panel.ClearEnabled, Is.False);
        });
    }

    [Test]
    public void LengthControlAndSliderStayInSync()
    {
        using var panel = new GeneratePanel();
        panel.Options = new PasswordOptions { Length = 42 };
        Assert.That(panel.SliderValue, Is.EqualTo(panel.LengthValue));
    }
}

