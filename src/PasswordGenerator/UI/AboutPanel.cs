using System.Drawing.Drawing2D;

namespace PasswordGenerator.UI;

public partial class AboutPanel : UserControl, IThemeable
{
    private ThemePalette _palette = ThemePalette.Get(AppTheme.Light);

    public AboutPanel()
    {
        InitializeComponent();
        LayoutContent();
        Resize += (_, _) => LayoutContent();
        Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(_palette.PrimaryButton);
            e.Graphics.FillRoundedRectangle(brush, new RectangleF(28, 24, 64, 64), 12);
            Icons.Draw(e.Graphics, IconKind.Lock, new Rectangle(42, 38, 36, 36), Color.White);
        };
        cardTeam.Paint += DrawTeamDetails;
        cardTechnical.Paint += DrawTechnicalDividers;
        ApplyTheme(_palette);
    }

    public void ApplyTheme(ThemePalette palette)
    {
        _palette = palette;
        BackColor = palette.Content;
        foreach (var card in new[] { cardAbout, cardTeam, cardTechnical }) card.ApplyTheme(palette);
        foreach (var label in new[] { lblAppTitle, lblAboutTitle, lblAboutText, lblTeamTitle, lblTechTitle, member1, member2, member3, value1, value2, value3, value4 }) label.ForeColor = palette.Text;
        foreach (var label in new[] { lblAppSubtitle, detail1, detail2, detail3, key1, key2, key3, key4 }) label.ForeColor = palette.MutedText;
        lblVersionBadge.BackColor = palette.Badge;
        lblVersionBadge.ForeColor = palette.BadgeText;
        pnlFooter.BackColor = palette.Footer;
        lblFooter.BackColor = palette.Footer;
        lblFooter.ForeColor = palette.FooterText;
        Invalidate(true);
    }

    private void LayoutContent()
    {
        var width = Math.Max(680, ClientSize.Width - 56);
        var half = (width - 16) / 2;
        AutoScrollMinSize = new Size(0, 705);
        lblAppTitle.Bounds = new Rectangle(108, 28, width - 120, 54);
        lblAppSubtitle.Bounds = new Rectangle(108, 82, 300, 27);
        lblVersionBadge.Bounds = new Rectangle(108, 112, 140, 29);
        cardAbout.Bounds = new Rectangle(28, 160, width, 135);
        lblAboutText.Bounds = new Rectangle(22, 58, width - 44, 62);
        cardTeam.Bounds = new Rectangle(28, 311, half, 270);
        cardTechnical.Bounds = new Rectangle(44 + half, 311, half, 270);
        foreach (var label in new[] { member1, member2, member3 }) label.Width = half - 92;
        foreach (var label in new[] { detail1, detail2, detail3 }) label.Width = half - 92;
        member1.Bounds = new Rectangle(66, 66, half - 88, 28);
        detail1.Bounds = new Rectangle(66, 92, half - 88, 26);
        member2.Bounds = new Rectangle(66, 130, half - 88, 28);
        detail2.Bounds = new Rectangle(66, 156, half - 88, 26);
        member3.Bounds = new Rectangle(66, 194, half - 88, 28);
        detail3.Bounds = new Rectangle(66, 220, half - 88, 26);
        var valueX = half - 230;
        foreach (var (key, value, y) in new[] { (key1, value1, 70), (key2, value2, 116), (key3, value3, 162), (key4, value4, 208) })
        {
            key.Bounds = new Rectangle(22, y, valueX - 30, 30);
            value.Bounds = new Rectangle(valueX, y, 205, 30);
        }
        pnlFooter.Bounds = new Rectangle(28, 597, width, 54);
        lblFooter.Bounds = new Rectangle(0, 0, width, 54);
        Invalidate(true);
    }

    private void DrawTeamDetails(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var tile = new SolidBrush(_palette.Footer);
        using var divider = new Pen(_palette.Separator);
        foreach (var y in new[] { 66, 130, 194 })
        {
            e.Graphics.FillRoundedRectangle(tile, new RectangleF(18, y, 40, 42), 7);
            Icons.Draw(e.Graphics, IconKind.Person, new Rectangle(26, y + 9, 24, 24), _palette.MutedText);
        }
        e.Graphics.DrawLine(divider, 18, 122, cardTeam.Width - 18, 122);
        e.Graphics.DrawLine(divider, 18, 186, cardTeam.Width - 18, 186);
    }

    private void DrawTechnicalDividers(object? sender, PaintEventArgs e)
    {
        using var divider = new Pen(_palette.Separator);
        foreach (var y in new[] { 109, 155, 201 })
            e.Graphics.DrawLine(divider, 22, y, cardTechnical.Width - 22, y);
    }
}
