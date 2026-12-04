using PasswordGenerator.Core;
using PasswordGenerator.Core.Storage;

namespace PasswordGenerator.UI;

public partial class MainForm : Form
{
    private readonly PreferencesStore _store = PreferencesStore.CreateDefault();
    private UserPreferences _preferences = null!;
    private AppTheme _theme = AppTheme.Light;

    public MainForm()
    {
        InitializeComponent();
        _preferences = _store.Load();
        generatePanel.Options = _preferences.RememberPreferences ? ToOptions(_preferences) : new PasswordOptions();
        generatePanel.MaskByDefault = _preferences.HideByDefault;
        settingsPanel.LoadPreferences(_preferences);
        SetTheme(_preferences.Theme == "Dark" ? AppTheme.Dark : AppTheme.Light);
        generatePanel.OptionsChanged += (_, _) =>
        {
            if (!_preferences.RememberPreferences) return;
            CopyOptions();
            Save();
        };
        settingsPanel.ThemeChanged += (_, theme) =>
        {
            SetTheme(theme);
            _preferences.Theme = theme.ToString();
            Save();
        };
        settingsPanel.PreferencesChanged += (_, _) =>
        {
            _preferences.RememberPreferences = settingsPanel.RememberPreferences;
            _preferences.HideByDefault = settingsPanel.HideByDefault;
            generatePanel.MaskByDefault = _preferences.HideByDefault;
            if (_preferences.RememberPreferences) CopyOptions();
            Save();
        };
        settingsPanel.ResetRequested += (_, _) =>
        {
            _preferences = new UserPreferences();
            generatePanel.Options = ToOptions(_preferences);
            generatePanel.MaskByDefault = _preferences.HideByDefault;
            settingsPanel.LoadPreferences(_preferences);
            SetTheme(AppTheme.Light);
            Save();
        };
        FormClosing += (_, _) =>
        {
            if (_preferences.RememberPreferences) CopyOptions();
            Save();
        };
        btnNavGenerate.Click += (_, _) => ShowPanel(generatePanel);
        btnNavSettings.Click += (_, _) => ShowPanel(settingsPanel);
        btnNavAbout.Click += (_, _) => ShowPanel(aboutPanel);
        ShowPanel(generatePanel);
    }

    public void SetTheme(AppTheme theme)
    {
        _theme = theme;
        var palette = ThemePalette.Get(theme);
        BackColor = palette.Content;
        titleBar.BackColor = palette.Sidebar;
        title.ForeColor = palette.SidebarText;
        sidebar.BackColor = palette.Sidebar;
        brand.ForeColor = palette.SidebarText;
        course.ForeColor = palette.SidebarMuted;
        content.BackColor = palette.Content;
        foreach (var nav in new[] { btnNavGenerate, btnNavSettings, btnNavAbout }) nav.ApplyTheme(palette);
        foreach (var button in new[] { minimize, maximize, close })
        {
            button.BackColor = palette.Sidebar;
            button.ForeColor = palette.SidebarText;
            button.FlatAppearance.BorderSize = 0;
        }
        minimize.Text = "_";
        maximize.Text = "[]";
        close.Text = "X";
        generatePanel.ApplyTheme(palette);
        settingsPanel.ApplyTheme(palette);
        aboutPanel.ApplyTheme(palette);
        titleBar.Invalidate();
        sidebar.Invalidate();
    }

    public void ShowGenerate() => ShowPanel(generatePanel);
    public void ShowSettings() => ShowPanel(settingsPanel);
    public void ShowAbout() => ShowPanel(aboutPanel);
    public GeneratePanel GenerateScreen => generatePanel;

    private void ShowPanel(Control panel)
    {
        foreach (var child in new Control[] { generatePanel, settingsPanel, aboutPanel }) child.Visible = child == panel;
        btnNavGenerate.IsActive = panel == generatePanel;
        btnNavSettings.IsActive = panel == settingsPanel;
        btnNavAbout.IsActive = panel == aboutPanel;
        panel.BringToFront();
        btnNavGenerate.Refresh();
        btnNavSettings.Refresh();
        btnNavAbout.Refresh();
    }

    private static PasswordOptions ToOptions(UserPreferences p) => new()
    {
        Length = p.Length, IncludeUppercase = p.IncludeUppercase, IncludeLowercase = p.IncludeLowercase,
        IncludeNumbers = p.IncludeNumbers, IncludeSpecialChars = p.IncludeSpecialChars
    };

    private void CopyOptions()
    {
        var o = generatePanel.Options;
        _preferences.Length = o.Length;
        _preferences.IncludeUppercase = o.IncludeUppercase;
        _preferences.IncludeLowercase = o.IncludeLowercase;
        _preferences.IncludeNumbers = o.IncludeNumbers;
        _preferences.IncludeSpecialChars = o.IncludeSpecialChars;
    }

    private void Save()
    {
        if (!_store.Save(_preferences))
            MessageBox.Show(this, "Preferences could not be saved. Your changes apply for this session only.", "SEN201 - Password Generator", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        NativeMethods.ReleaseCapture();
        NativeMethods.SendMessage(Handle, 0xA1, 0x2, 0);
    }

    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        internal static extern bool ReleaseCapture();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        internal static extern IntPtr SendMessage(IntPtr window, int message, int wParam, int lParam);
    }
}

