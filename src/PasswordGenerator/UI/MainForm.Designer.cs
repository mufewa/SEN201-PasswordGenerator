#pragma warning disable WFO3001, WFO3002, WFO3004, WFO3010
namespace PasswordGenerator.UI;

public partial class MainForm
{
    private readonly Panel titleBar = new() { Dock = DockStyle.Top, Height = 40 };
    private readonly Panel sidebar = new() { Dock = DockStyle.Left, Width = 245 };
    private readonly Panel content = new() { Dock = DockStyle.Fill };
    private readonly Label title = new() { Text = "SEN201 - Password Generator", Bounds = new Rectangle(52, 0, 620, 40), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 20, GraphicsUnit.Pixel) };
    private readonly Label brand = new() { Text = "Password\nGenerator", Bounds = new Rectangle(12, 93, 221, 62), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 25, FontStyle.Bold, GraphicsUnit.Pixel) };
    private readonly Label course = new() { Text = "SEN201", Bounds = new Rectangle(12, 155, 221, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 20, GraphicsUnit.Pixel) };
    private readonly NavButton btnNavGenerate = new() { Text = "Generate", IconKind = IconKind.Home, Bounds = new Rectangle(17, 204, 211, 51) };
    private readonly NavButton btnNavSettings = new() { Text = "Settings", IconKind = IconKind.Gear, Bounds = new Rectangle(17, 261, 211, 51) };
    private readonly NavButton btnNavAbout = new() { Text = "About", IconKind = IconKind.Info, Bounds = new Rectangle(17, 318, 211, 51) };
    private readonly Button minimize = TitleButton("Minimize");
    private readonly Button maximize = TitleButton("Maximize");
    private readonly Button close = TitleButton("Close");
    private readonly GeneratePanel generatePanel = new() { Dock = DockStyle.Fill };
    private readonly SettingsPanel settingsPanel = new() { Dock = DockStyle.Fill };
    private readonly AboutPanel aboutPanel = new() { Dock = DockStyle.Fill };

    private void InitializeComponent()
    {
        Text = "SEN201 - Password Generator";
        FormBorderStyle = FormBorderStyle.None;
        ClientSize = new Size(1375, 768);
        MinimumSize = new Size(1000, 650);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.None;
        Font = new Font("Segoe UI", 14, GraphicsUnit.Pixel);
        DoubleBuffered = true;
        Icon = Icons.CreateAppIcon();
        titleBar.Controls.AddRange([title, minimize, maximize, close]);
        sidebar.Controls.AddRange([brand, course, btnNavGenerate, btnNavSettings, btnNavAbout]);
        content.Controls.AddRange([generatePanel, settingsPanel, aboutPanel]);
        Controls.AddRange([content, sidebar, titleBar]);
        settingsPanel.Visible = false;
        aboutPanel.Visible = false;
        titleBar.Paint += (_, e) => Icons.Draw(e.Graphics, IconKind.Lock, new Rectangle(22, 8, 25, 25), title.ForeColor);
        sidebar.Paint += (_, e) =>
        {
            Icons.Draw(e.Graphics, IconKind.Lock, new Rectangle(101, 38, 43, 47), brand.ForeColor);
            using var pen = new Pen(ThemePalette.Get(_theme).CardBorder);
            e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
        };
        titleBar.MouseDown += DragWindow;
        title.MouseDown += DragWindow;
        minimize.Click += (_, _) => WindowState = FormWindowState.Minimized;
        maximize.Click += (_, _) => WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
        close.Click += (_, _) => Close();
        Resize += (_, _) => PositionTitleButtons();
        PositionTitleButtons();
    }

    private static Button TitleButton(string accessibleName) => new()
    {
        AccessibleName = accessibleName, FlatStyle = FlatStyle.Flat, TabStop = false,
        Font = new Font("Segoe UI Symbol", 19, GraphicsUnit.Pixel), Size = new Size(58, 40), Cursor = Cursors.Hand
    };

    private void PositionTitleButtons()
    {
        close.Location = new Point(titleBar.Width - 58, 0);
        maximize.Location = new Point(titleBar.Width - 116, 0);
        minimize.Location = new Point(titleBar.Width - 174, 0);
    }
}

