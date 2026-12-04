using PasswordGenerator.Core.Storage;

namespace PasswordGenerator.UI;

public partial class SettingsPanel : UserControl, IThemeable
{
    private bool _loading;
    private ThemePalette _palette = ThemePalette.Get(AppTheme.Light);

    public SettingsPanel()
    {
        InitializeComponent();
        LayoutContent();
        Resize += (_, _) => LayoutContent();
        cmbTheme.SelectedIndexChanged += (_, _) => { if (!_loading) ThemeChanged?.Invoke(this, cmbTheme.SelectedIndex == 1 ? AppTheme.Dark : AppTheme.Light); };
        cmbTheme.DrawItem += DrawThemeItem;
        chkRemember.CheckedChanged += (_, _) => { if (!_loading) PreferencesChanged?.Invoke(this, EventArgs.Empty); };
        chkHideByDefault.CheckedChanged += (_, _) => { if (!_loading) PreferencesChanged?.Invoke(this, EventArgs.Empty); };
        btnReset.Click += (_, _) =>
        {
            if (MessageBox.Show(this, "Reset all preferences to their default values?", "SEN201 - Password Generator", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ResetRequested?.Invoke(this, EventArgs.Empty);
        };
        ApplyTheme(_palette);
    }

    public event EventHandler<AppTheme>? ThemeChanged;
    public event EventHandler? ResetRequested;
    public event EventHandler? PreferencesChanged;
    public bool RememberPreferences => chkRemember.Checked;
    public bool HideByDefault => chkHideByDefault.Checked;

    public void LoadPreferences(UserPreferences preferences)
    {
        _loading = true;
        try
        {
            cmbTheme.SelectedIndex = preferences.Theme == "Dark" ? 1 : 0;
            chkRemember.Checked = preferences.RememberPreferences;
            chkHideByDefault.Checked = preferences.HideByDefault;
        }
        finally { _loading = false; }
    }

    public void ApplyTheme(ThemePalette palette)
    {
        _palette = palette;
        BackColor = palette.Content;
        ForeColor = palette.Text;
        foreach (var card in new[] { cardAppearance, cardPreferences, cardInformation }) card.ApplyTheme(palette);
        foreach (var label in new[] { lblTitle, lblAppearanceTitle, lblThemeTitle, lblPreferencesTitle, lblInformationTitle, lblVersionName, lblVersionValue, lblFrameworkName, lblFrameworkValue }) label.ForeColor = palette.Text;
        foreach (var label in new[] { lblSubtitle, lblThemeDescription, lblRememberDescription, lblHideDescription }) label.ForeColor = palette.MutedText;
        foreach (var box in new[] { chkRemember, chkHideByDefault }) box.ApplyTheme(palette);
        cmbTheme.BackColor = palette.Input;
        cmbTheme.ForeColor = palette.Text;
        btnReset.ApplyTheme(palette);
        Invalidate(true);
    }

    private void DrawIcon(object? sender, PaintEventArgs e)
    {
        Icons.Draw(e.Graphics, IconKind.Gear, new Rectangle(28, 24, 28, 28), _palette.MutedText);
    }

    private void DrawThemeItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        using var background = new SolidBrush(_palette.Input);
        e.Graphics.FillRectangle(background, e.Bounds);
        var icon = e.Index == 1 ? IconKind.EyeOff : IconKind.Monitor;
        Icons.Draw(e.Graphics, icon, new Rectangle(e.Bounds.X + 10, e.Bounds.Y + 5, 17, 17), _palette.Text);
        TextRenderer.DrawText(e.Graphics, cmbTheme.Items[e.Index]?.ToString() ?? string.Empty, cmbTheme.Font,
            new Rectangle(e.Bounds.X + 35, e.Bounds.Y, e.Bounds.Width - 40, e.Bounds.Height), _palette.Text,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    }

    private void LayoutContent()
    {
        var width = Math.Max(680, ClientSize.Width - 56);
        AutoScrollMinSize = new Size(0, 715);
        lblTitle.Bounds = new Rectangle(76, 26, width - 100, 50);
        lblSubtitle.Bounds = new Rectangle(76, 78, width - 100, 30);
        cardAppearance.Bounds = new Rectangle(28, 140, width, 130);
        cardPreferences.Bounds = new Rectangle(28, 286, width, 188);
        cardInformation.Bounds = new Rectangle(28, 490, width, 126);
        btnReset.Bounds = new Rectangle(28, 630, 260, 48);
        lblThemeTitle.Bounds = new Rectangle(22, 66, 350, 30);
        lblThemeDescription.Bounds = new Rectangle(22, 98, width - 44, 24);
        cmbTheme.Bounds = new Rectangle(width - 290, 66, 260, 34);
        chkRemember.Bounds = new Rectangle(22, 64, width - 44, 36);
        lblRememberDescription.Bounds = new Rectangle(52, 98, width - 70, 24);
        chkHideByDefault.Bounds = new Rectangle(22, 126, width - 44, 36);
        lblHideDescription.Bounds = new Rectangle(52, 158, width - 70, 24);
        lblVersionName.Bounds = new Rectangle(22, 64, 350, 26);
        lblVersionValue.Bounds = new Rectangle(width - 270, 64, 240, 26);
        lblFrameworkName.Bounds = new Rectangle(22, 94, 350, 26);
        lblFrameworkValue.Bounds = new Rectangle(width - 270, 94, 240, 26);
        Invalidate(true);
    }
}
