using System.Reflection;

namespace StockPulseApp.Services;

/// <summary>
/// Uygulama genelinde tutarlı modern renk paleti ve DataGridView biçimlendirme yardımcıları.
/// </summary>
public static class UiTheme
{
    public static readonly Color NavBg = Color.FromArgb(15, 23, 42);         // Slate 900
    public static readonly Color SidebarBg = Color.FromArgb(30, 41, 59);     // Slate 800
    public static readonly Color SidebarHover = Color.FromArgb(51, 65, 85);  // Slate 700
    public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235); // Indigo/Blue 600
    public static readonly Color UserActive = Color.FromArgb(5, 150, 105);   // Emerald 600

    public static readonly Color CanvasBg = Color.FromArgb(241, 245, 249);   // Slate 100
    public static readonly Color CardBg = Color.White;
    public static readonly Color BorderColor = Color.FromArgb(226, 232, 240); // Slate 200
    public static readonly Color GridAltRow = Color.FromArgb(248, 250, 252); // Slate 50

    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);   // Slate 900
    public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139); // Slate 500
    public static readonly Color TextOnDark = Color.FromArgb(248, 250, 252);
    public static readonly Color TextMutedOnDark = Color.FromArgb(148, 163, 184);

    public static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);
    public static readonly Color AccentEmerald = Color.FromArgb(5, 150, 105);
    public static readonly Color AccentAmber = Color.FromArgb(217, 119, 6);
    public static readonly Color AccentRed = Color.FromArgb(220, 38, 38);

    public static readonly Color SoftRedBg = Color.FromArgb(254, 226, 226);
    public static readonly Color SoftRedFg = Color.FromArgb(153, 27, 27);
    public static readonly Color SoftAmberBg = Color.FromArgb(254, 243, 199);
    public static readonly Color SoftAmberFg = Color.FromArgb(146, 64, 14);
    public static readonly Color SoftGreenBg = Color.FromArgb(220, 252, 231);
    public static readonly Color SoftGreenFg = Color.FromArgb(22, 101, 52);
    public static readonly Color SoftBlueBg = Color.FromArgb(219, 234, 254);
    public static readonly Color SoftBlueFg = Color.FromArgb(30, 58, 138);

    private static readonly Font HeaderFont = new("Segoe UI Semibold", 9.5F, FontStyle.Bold);
    private static readonly Font CellFont = new("Segoe UI", 9.5F);
    private static readonly Font RiskBoldFont = new("Segoe UI Semibold", 9.5F, FontStyle.Bold);
    private static readonly Font SidebarRegularFont = new("Segoe UI", 10F, FontStyle.Regular);
    private static readonly Font SidebarBoldFont = new("Segoe UI", 10F, FontStyle.Bold);

    public static void StyleGrid(DataGridView grid)
    {
        EnableDoubleBuffering(grid);

        grid.BorderStyle = BorderStyle.None;
        grid.BackgroundColor = CardBg;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = BorderColor;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AllowUserToResizeRows = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false;
        grid.EnableHeadersVisualStyles = false;

        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridAltRow,
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = HeaderFont,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 10, 0),
            SelectionBackColor = GridAltRow,
            SelectionForeColor = Color.FromArgb(51, 65, 85)
        };

        grid.RowTemplate.Height = 38;
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = CardBg,
            ForeColor = TextPrimary,
            Font = CellFont,
            SelectionBackColor = SoftBlueBg,
            SelectionForeColor = SoftBlueFg,
            Padding = new Padding(10, 4, 10, 4)
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridAltRow,
            ForeColor = TextPrimary,
            SelectionBackColor = SoftBlueBg,
            SelectionForeColor = SoftBlueFg
        };
    }

    public static void ApplyRiskCellFormatting(DataGridView grid, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].DataPropertyName != "RiskLevel")
            return;

        string? raw = e.Value?.ToString();
        switch (raw)
        {
            case "Critical":
                e.Value = "Kritik";
                e.CellStyle!.BackColor = SoftRedBg;
                e.CellStyle.ForeColor = SoftRedFg;
                e.CellStyle.SelectionBackColor = SoftRedBg;
                e.CellStyle.SelectionForeColor = SoftRedFg;
                e.CellStyle.Font = RiskBoldFont;
                e.FormattingApplied = true;
                break;
            case "Warning":
                e.Value = "Uyarı";
                e.CellStyle!.BackColor = SoftAmberBg;
                e.CellStyle.ForeColor = SoftAmberFg;
                e.CellStyle.SelectionBackColor = SoftAmberBg;
                e.CellStyle.SelectionForeColor = SoftAmberFg;
                e.CellStyle.Font = RiskBoldFont;
                e.FormattingApplied = true;
                break;
            case "Safe":
                e.Value = "Güvenli";
                e.CellStyle!.BackColor = SoftGreenBg;
                e.CellStyle.ForeColor = SoftGreenFg;
                e.CellStyle.SelectionBackColor = SoftGreenBg;
                e.CellStyle.SelectionForeColor = SoftGreenFg;
                e.CellStyle.Font = RiskBoldFont;
                e.FormattingApplied = true;
                break;
        }
    }

    public static void ApplyRoleCellFormatting(DataGridView grid, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].DataPropertyName != "Role")
            return;

        string? raw = e.Value?.ToString();
        switch (raw)
        {
            case "Admin":
                e.Value = "Yönetici (Admin)";
                e.CellStyle!.BackColor = SoftBlueBg;
                e.CellStyle.ForeColor = SoftBlueFg;
                e.CellStyle.SelectionBackColor = SoftBlueBg;
                e.CellStyle.SelectionForeColor = SoftBlueFg;
                e.CellStyle.Font = RiskBoldFont;
                e.FormattingApplied = true;
                break;
            case "User":
                e.Value = "Kullanıcı (User)";
                e.CellStyle!.BackColor = SoftGreenBg;
                e.CellStyle.ForeColor = SoftGreenFg;
                e.CellStyle.SelectionBackColor = SoftGreenBg;
                e.CellStyle.SelectionForeColor = SoftGreenFg;
                e.CellStyle.Font = RiskBoldFont;
                e.FormattingApplied = true;
                break;
        }
    }

    public static void StyleSidebarButtons(IEnumerable<Button> buttons, Button activeButton, Color activeColor)
    {
        foreach (var btn in buttons)
        {
            bool isActive = ReferenceEquals(btn, activeButton);
            btn.BackColor = isActive ? activeColor : SidebarBg;
            btn.ForeColor = isActive ? Color.White : TextMutedOnDark;
            btn.Font = isActive ? SidebarBoldFont : SidebarRegularFont;
            btn.FlatAppearance.MouseOverBackColor = isActive ? activeColor : SidebarHover;
            btn.FlatAppearance.MouseDownBackColor = activeColor;
        }
    }

    public static void HideTabHeaders(TabControl tabControl)
    {
        tabControl.Appearance = TabAppearance.FlatButtons;
        tabControl.ItemSize = new Size(0, 1);
        tabControl.SizeMode = TabSizeMode.Fixed;
    }

    private static void EnableDoubleBuffering(Control control)
    {
        typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(control, true, null);
    }
}
