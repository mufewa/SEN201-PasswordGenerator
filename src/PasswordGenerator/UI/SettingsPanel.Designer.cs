#pragma warning disable WFO3001, WFO3002, WFO3004, WFO3010
namespace PasswordGenerator.UI;

public partial class SettingsPanel
{
    private readonly CardPanel cardAppearance = new() { HeaderIcon = IconKind.Monitor, Bounds = new Rectangle(28, 100, 604, 92) };
    private readonly CardPanel cardPreferences = new() { HeaderIcon = IconKind.Sliders, Bounds = new Rectangle(28, 204, 604, 136) };
    private readonly CardPanel cardInformation = new() { HeaderIcon = IconKind.Info, Bounds = new Rectangle(28, 352, 604, 104) };
    private readonly Label lblTitle = Label("Settings", 68, 20, 400, 30, 17, true);
    private readonly Label lblSubtitle = Label("Customize your application experience.", 68, 54, 500, 22, 9);
    private readonly Label lblAppearanceTitle = Label("Appearance", 66, 9, 300, 36, 10, true);
    private readonly Label lblThemeTitle = Label("Application Theme", 18, 56, 240, 20, 9.5f, true);
    private readonly Label lblThemeDescription = Label("Choose your preferred interface appearance.", 18, 74, 390, 17, 8.5f);
    private readonly ComboBox cmbTheme = new() { Name = "cmbTheme", Bounds = new Rectangle(420, 56, 164, 26), DropDownStyle = ComboBoxStyle.DropDownList, DrawMode = DrawMode.OwnerDrawFixed, FlatStyle = FlatStyle.Flat, ItemHeight = 26 };
    private readonly Label lblPreferencesTitle = Label("Password Preferences", 66, 9, 300, 36, 10, true);
    private readonly ModernCheckBox chkRemember = new() { Name = "chkRemember", Text = "Remember my preferences", Bounds = new Rectangle(18, 58, 400, 28), Font = FontAt(9.5f, true) };
    private readonly Label lblRememberDescription = Label("Restore selected length and character types when reopening the application.", 46, 82, 530, 18, 8.5f);
    private readonly ModernCheckBox chkHideByDefault = new() { Name = "chkHideByDefault", Text = "Hide passwords by default", Bounds = new Rectangle(18, 101, 400, 28), Font = FontAt(9.5f, true) };
    private readonly Label lblHideDescription = Label("Mask generated passwords until you choose to reveal them.", 46, 121, 530, 17, 8.5f);
    private readonly Label lblInformationTitle = Label("Application Information", 66, 9, 300, 36, 10, true);
    private readonly Label lblVersionName = Label("Application Version", 18, 56, 220, 20, 9.5f);
    private readonly Label lblVersionValue = Label("1.0.0", 400, 56, 186, 20, 9.5f, true, ContentAlignment.MiddleRight);
    private readonly Label lblFrameworkName = Label("Framework", 18, 82, 220, 20, 9.5f);
    private readonly Label lblFrameworkValue = Label("C# / .NET 11", 400, 82, 186, 20, 9.5f, true, ContentAlignment.MiddleRight);
    private readonly ActionButton btnReset = new() { Name = "btnReset", Text = "Reset Preferences", IconKind = IconKind.Refresh, Bounds = new Rectangle(28, 472, 200, 40), Font = FontAt(9.5f, true) };

    private void InitializeComponent()
    {
        Name = "SettingsPanel";
        Size = new Size(660, 540);
        AutoScaleMode = AutoScaleMode.None;
        DoubleBuffered = true;
        cmbTheme.Items.AddRange(["Light", "Dark"]);
        cardAppearance.Controls.AddRange([lblAppearanceTitle, lblThemeTitle, lblThemeDescription, cmbTheme]);
        cardPreferences.Controls.AddRange([lblPreferencesTitle, chkRemember, lblRememberDescription, chkHideByDefault, lblHideDescription]);
        cardInformation.Controls.AddRange([lblInformationTitle, lblVersionName, lblVersionValue, lblFrameworkName, lblFrameworkValue]);
        Controls.AddRange([lblTitle, lblSubtitle, cardAppearance, cardPreferences, cardInformation, btnReset]);
        Paint += DrawIcon;
    }

    private static Font FontAt(float points, bool bold = false) => new("Segoe UI", points, bold ? FontStyle.Bold : FontStyle.Regular);
    private static Label Label(string value, int x, int y, int w, int h, float points, bool bold = false, ContentAlignment alignment = ContentAlignment.MiddleLeft) => new()
    {
        Text = value, Bounds = new Rectangle(x, y, w, h), Font = FontAt(points, bold), TextAlign = alignment
    };
}

