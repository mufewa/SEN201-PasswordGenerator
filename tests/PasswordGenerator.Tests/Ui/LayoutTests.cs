using NUnit.Framework;
using PasswordGenerator.UI;

namespace PasswordGenerator.Tests.Ui;

[Apartment(System.Threading.ApartmentState.STA)]
public class LayoutTests
{
    [Test]
    public void NavigationShowsRequestedPanel()
    {
        using var form = new MainForm();
        form.Show();
        form.ShowSettings();
        Assert.That(form.Controls.Find("SettingsPanel", true).Length, Is.EqualTo(1));
        form.ShowAbout();
        Assert.That(form.Controls.Find("AboutPanel", true).Length, Is.EqualTo(1));
        form.ShowGenerate();
        Assert.That(form.GenerateScreen.Visible, Is.True);
    }

    [Test]
    public void PanelsHaveUsableMinimumSize()
    {
        using var form = new MainForm();
        Assert.Multiple(() =>
        {
            Assert.That(form.MinimumSize.Width, Is.GreaterThanOrEqualTo(1000));
            Assert.That(form.MinimumSize.Height, Is.GreaterThanOrEqualTo(650));
        });
    }
}

