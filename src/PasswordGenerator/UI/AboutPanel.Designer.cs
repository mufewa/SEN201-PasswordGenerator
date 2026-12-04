#pragma warning disable WFO3001, WFO3002, WFO3004, WFO3010
namespace PasswordGenerator.UI;

public partial class AboutPanel
{
    private readonly CardPanel cardAbout = new() { Name = "cardAbout", HeaderIcon = IconKind.Info, Bounds = new Rectangle(28, 116, 604, 96) };
    private readonly CardPanel cardTeam = new() { Name = "cardTeam", HeaderIcon = IconKind.Users, Bounds = new Rectangle(28, 228, 296, 220) };
    private readonly CardPanel cardTechnical = new() { Name = "cardTechnical", HeaderIcon = IconKind.Layers, Bounds = new Rectangle(336, 228, 296, 220) };
    private readonly Label lblAppTitle = L("Password Generator", 108, 22, 470, 34, 18, true);
    private readonly Label lblAppSubtitle = L("SEN 201", 108, 52, 200, 22, 9.5f);
    private readonly Label lblVersionBadge = L("Version 1.0.0", 108, 76, 110, 24, 8.5f, true, ContentAlignment.MiddleCenter);
    private readonly Label lblAboutTitle = L("About the Application", 66, 9, 400, 36, 10, true);
    private readonly Label lblAboutText = L("A Windows desktop application developed using C# and Windows Forms to generate random passwords based on user-selected length and character categories, with password-strength feedback.", 18, 54, 568, 40, 9.5f);
    private readonly Label lblTeamTitle = L("Development Team", 66, 9, 240, 36, 10, true);
    private readonly Label member1 = L("ADEKOYA Oluwamufewa", 62, 56, 220, 20, 9.5f, true);
    private readonly Label member2 = L("AGBROKO Oghenegare", 62, 112, 220, 20, 9.5f, true);
    private readonly Label member3 = L("OKEOWO Ayodele", 62, 168, 220, 20, 9.5f, true);
    private readonly Label detail1 = L("25120111001 · Team Lead / Core Developer", 62, 76, 228, 20, 8.5f);
    private readonly Label detail2 = L("25120111004 · UI Developer / System Modeller", 62, 132, 228, 20, 8.5f);
    private readonly Label detail3 = L("25120111041 · QA / Documentation", 62, 188, 228, 20, 8.5f);
    private readonly Label lblTechTitle = L("Technical Information", 66, 9, 240, 36, 10, true);
    private readonly Label key1 = L("Programming Language", 18, 58, 150, 20, 9);
    private readonly Label key2 = L("GUI Framework", 18, 100, 150, 20, 9);
    private readonly Label key3 = L("Development Methodology", 18, 142, 160, 20, 9);
    private readonly Label key4 = L("Version Control", 18, 184, 150, 20, 9);
    private readonly Label value1 = L("C#", 150, 58, 128, 20, 9, true, ContentAlignment.MiddleRight);
    private readonly Label value2 = L("Windows Forms", 150, 100, 128, 20, 9, true, ContentAlignment.MiddleRight);
    private readonly Label value3 = L("Incremental", 150, 142, 128, 20, 9, true, ContentAlignment.MiddleRight);
    private readonly Label value4 = L("Git / GitHub", 150, 184, 128, 20, 9, true, ContentAlignment.MiddleRight);
    private readonly Panel pnlFooter = new() { Name = "pnlFooter", Bounds = new Rectangle(28, 468, 604, 40) };
    private readonly Label lblFooter = L("Developed for SEN 201 Software Engineering · Pan-Atlantic University", 0, 0, 604, 40, 9, false, ContentAlignment.MiddleCenter);

    private void InitializeComponent()
    {
        Name = "AboutPanel";
        Size = new Size(660, 540);
        AutoScaleMode = AutoScaleMode.None;
        DoubleBuffered = true;
        cardAbout.Controls.AddRange([lblAboutTitle, lblAboutText]);
        cardTeam.Controls.AddRange([lblTeamTitle, member1, member2, member3, detail1, detail2, detail3]);
        cardTechnical.Controls.AddRange([lblTechTitle, key1, key2, key3, key4, value1, value2, value3, value4]);
        pnlFooter.Controls.Add(lblFooter);
        Controls.AddRange([lblAppTitle, lblAppSubtitle, lblVersionBadge, cardAbout, cardTeam, cardTechnical, pnlFooter]);
    }

    private static Label L(string value, int x, int y, int w, int h, float points, bool bold = false, ContentAlignment alignment = ContentAlignment.MiddleLeft) => new()
    {
        Text = value, Bounds = new Rectangle(x, y, w, h), Font = new Font("Segoe UI", points, bold ? FontStyle.Bold : FontStyle.Regular), TextAlign = alignment
    };
}

