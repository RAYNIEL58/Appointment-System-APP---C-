using System.Drawing.Drawing2D;
using EmployeeApp.Models;
using EmployeeApp.Services;

namespace EmployeeApp;

public partial class MainForm : Form
{
    private readonly AppointmentApiService _api;
    private List<Appointment> _appointments = new();
    private Panel? _cardHolder;
    private int _selectedIndex = -1;
    private Panel? _selectedCardPanel;

    private static readonly Color Slate400 = Color.FromArgb(100, 116, 139);
    private static readonly Color SuccessGreen = Color.FromArgb(34, 197, 94);
    private static readonly Color ErrorRed = Color.FromArgb(239, 68, 68);
    private static readonly Color WarningAmber = Color.FromArgb(245, 158, 11);
    private static readonly Color CardBg = Color.White;
    private static readonly Color SelectedBg = Color.FromArgb(219, 234, 254);
    private static readonly Color LabelColor = Color.FromArgb(71, 85, 105);
    private static readonly Color ValueColor = Color.FromArgb(51, 65, 85);
    private static readonly Color PendingPillBg = Color.FromArgb(254, 243, 199);
    private static readonly Color ApprovedPillBg = Color.FromArgb(220, 252, 231);

    public MainForm()
    {
        _api = new AppointmentApiService("http://localhost:3000");
        InitializeComponent();
        _refreshBtn.Click += (_, _) => LoadAppointmentsAsync();
        _approveBtn.Click += (_, _) => ApproveSelectedAsync();
        exitBtn.Click += (_, _) => Close();
        topPanel.MouseDown += TitleBar_MouseDown;
        titleLabel.MouseDown += TitleBar_MouseDown;
        brandLabel.MouseDown += TitleBar_MouseDown;
        logoBox.MouseDown += TitleBar_MouseDown;
        _statusLabel.MouseDown += TitleBar_MouseDown;
        PaintTopPanelBorder();
        ApplyRoundedButtons();
        TryLoadLogo(logoBox);
        Load += (_, _) => ApplyRoundedButtons();
        LoadAppointmentsAsync();
    }

    private void PaintTopPanelBorder()
    {
        topPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            e.Graphics.DrawLine(pen, 0, topPanel.Height - 1, topPanel.Width, topPanel.Height - 1);
        };
    }

    private void ApplyRoundedButtons()
    {
        const int radius = 10;
        _refreshBtn.Region = CreateRoundedRegion(_refreshBtn.Width, _refreshBtn.Height, radius);
        _approveBtn.Region = CreateRoundedRegion(_approveBtn.Width, _approveBtn.Height, radius);
        exitBtn.Region = CreateRoundedRegion(exitBtn.Width, exitBtn.Height, 8);
    }

    private static Region CreateRoundedRegion(int w, int h, int radius)
    {
        using var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(w - d, 0, d, d, 270, 90);
        path.AddArc(w - d, h - d, d, d, 0, 90);
        path.AddArc(0, h - d, d, d, 90, 90);
        path.CloseFigure();
        return new Region(path);
    }

    private static GraphicsPath CreateRoundedRectPath(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void TitleBar_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            NativeHelper.MoveForm(Handle);
    }

    private static void TryLoadLogo(PictureBox logoBox)
    {
        try
        {
            var exeDir = AppContext.BaseDirectory;
            var paths = new[]
            {
                Path.Combine(exeDir, "logo.png"),
                Path.Combine(exeDir, "Assets", "logo.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "logo.png"),
                Path.Combine(Directory.GetCurrentDirectory(), "Assets", "logo.png")
            };
            foreach (var p in paths)
            {
                if (File.Exists(p))
                {
                    logoBox.Image = Image.FromFile(p);
                    return;
                }
            }
        }
        catch { /* ignore */ }
    }

    private void BuildAppointmentCards()
    {
        _listContainer.Controls.Clear();
        _cardHolder?.Dispose();
        _selectedIndex = -1;
        _selectedCardPanel = null;

        if (_appointments.Count == 0)
            return;

        int pad = 28;
        int availableW = _listContainer.ClientSize.Width > 0 ? _listContainer.ClientSize.Width - (pad * 2) : 900;
        int cardW = Math.Max(availableW, 920);
        int cardHeight = 112;
        int gap = 16;
        int radius = 12;

        _cardHolder = new Panel
        {
            BackColor = CardBg,
            Location = new Point(pad, pad),
            Size = new Size(cardW, _appointments.Count * (cardHeight + gap) + pad),
            AutoScroll = false
        };
        _cardHolder.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectPath(new Rectangle(0, 0, _cardHolder.Width - 1, _cardHolder.Height - 1), radius);
            using var brush = new SolidBrush(CardBg);
            g.FillPath(brush, path);
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            g.DrawPath(pen, path);
        };

        for (int i = 0; i < _appointments.Count; i++)
        {
            var apt = _appointments[i];
            int y = pad + i * (cardHeight + gap);
            var card = CreateAppointmentCard(apt, 12, cardW - 24, cardHeight, i, y);
            _cardHolder.Controls.Add(card);
        }

        _listContainer.Controls.Add(_cardHolder);
    }

    private Panel CreateAppointmentCard(Appointment apt, int left, int width, int height, int index, int y)
    {
        var card = new Panel
        {
            BackColor = CardBg,
            Location = new Point(12, y),
            Size = new Size(width, height),
            Tag = index,
            Cursor = Cursors.Hand
        };
        card.Click += Card_Click;
        card.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectPath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 10);
            using var brush = new SolidBrush(card.BackColor);
            g.FillPath(brush, path);
            using var pen = new Pen(Color.FromArgb(241, 245, 249), 1f);
            g.DrawPath(pen, path);
        };

        var fontLabel = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        var fontValue = new Font("Segoe UI", 10f);
        const int statusColWidth = 100;
        const int leftMargin = 20;
        const int iconWidth = 22;
        int dataColWidth = (width - leftMargin - (5 * iconWidth) - statusColWidth) / 5;
        if (dataColWidth < 90) dataColWidth = 90;
        int x = leftMargin;
        int topLabel = 14;
        int topValue = 38;

        AddField(card, ref x, dataColWidth, topLabel, topValue, "\uE77B", "Name", $"{apt.FirstName} {apt.LastName}", fontLabel, fontValue);
        AddField(card, ref x, dataColWidth, topLabel, topValue, "\uE715", "Email", apt.Email, fontLabel, fontValue);
        AddField(card, ref x, dataColWidth, topLabel, topValue, "\uE716", "Service", apt.Service, fontLabel, fontValue);
        AddField(card, ref x, dataColWidth, topLabel, topValue, "\uE787", "Date", apt.PreferredDate, fontLabel, fontValue);
        AddField(card, ref x, dataColWidth, topLabel, topValue, "\uE121", "Time", apt.PreferredTime, fontLabel, fontValue);

        var status = string.IsNullOrEmpty(apt.Status) ? "pending" : apt.Status;
        var pillBg = status.Equals("approved", StringComparison.OrdinalIgnoreCase) ? ApprovedPillBg : PendingPillBg;
        var pill = new Label
        {
            Text = status,
            BackColor = pillBg,
            ForeColor = ValueColor,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            AutoSize = false,
            Size = new Size(80, 28),
            Location = new Point(x + (statusColWidth - 80) / 2, topValue - 4),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };
        pill.Click += (s, _) => Card_Click(card, EventArgs.Empty);
        using (var path = CreateRoundedRectPath(new Rectangle(0, 0, pill.Width, pill.Height), 14))
            pill.Region = new Region(path);
        card.Controls.Add(pill);

        var labelStatus = new Label
        {
            Text = "Status",
            Font = fontLabel,
            ForeColor = LabelColor,
            Location = new Point(x, topLabel),
            AutoSize = true,
            Cursor = Cursors.Hand
        };
        labelStatus.Click += (s, _) => Card_Click(card, EventArgs.Empty);
        card.Controls.Add(labelStatus);

        foreach (Control c in card.Controls)
            c.Click += (s, _) => Card_Click(card, EventArgs.Empty);

        return card;
    }

    private void AddField(Control parent, ref int x, int colWidth, int topLabel, int topValue, string icon, string labelText, string valueText, Font fontLabel, Font fontValue)
    {
        try
        {
            var iconFont = new Font("Segoe MDL2 Assets", 10f);
            var iconLbl = new Label
            {
                Text = icon,
                Font = iconFont,
                ForeColor = LabelColor,
                Location = new Point(x, topLabel),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            parent.Controls.Add(iconLbl);
        }
        catch { /* fallback if font missing */ }
        x += 22;

        var lbl = new Label
        {
            Text = labelText,
            Font = fontLabel,
            ForeColor = LabelColor,
            Location = new Point(x, topLabel),
            AutoSize = true,
            Cursor = Cursors.Hand
        };
        parent.Controls.Add(lbl);

        int valueWidth = Math.Max(colWidth - 32, 50);
        var val = new Label
        {
            Text = valueText,
            Font = fontValue,
            ForeColor = ValueColor,
            Location = new Point(x, topValue),
            AutoSize = false,
            Size = new Size(valueWidth, 44),
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };
        parent.Controls.Add(val);

        x += colWidth;
    }

    private void Card_Click(object? sender, EventArgs e)
    {
        if (sender is not Panel card || card.Tag is not int index || _cardHolder == null)
            return;

        foreach (Control c in _cardHolder.Controls)
        {
            if (c is Panel p)
                p.BackColor = CardBg;
        }
        card.BackColor = SelectedBg;
        _selectedIndex = index;
        _selectedCardPanel = card;
    }

    private async void LoadAppointmentsAsync()
    {
        _refreshBtn.Enabled = false;
        _statusLabel.Text = "Loading...";
        _statusLabel.ForeColor = Slate400;

        try
        {
            _appointments = await _api.GetAppointmentsAsync();
            BuildAppointmentCards();

            _statusLabel.Text = _appointments.Count == 0
                ? "No appointments. (Is the Next.js app running at http://localhost:3000?)"
                : $"{_appointments.Count} appointment(s) loaded.";
            _statusLabel.ForeColor = _appointments.Count == 0 ? WarningAmber : SuccessGreen;
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Error: " + ex.Message;
            _statusLabel.ForeColor = ErrorRed;
        }
        finally
        {
            _refreshBtn.Enabled = true;
        }
    }

    private async void ApproveSelectedAsync()
    {
        if (_selectedIndex < 0 || _selectedIndex >= _appointments.Count)
        {
            MessageBox.Show("Please select an appointment first (click a card).", "Select appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var appointment = _appointments[_selectedIndex];
        _approveBtn.Enabled = false;
        _statusLabel.Text = "Approving...";
        _statusLabel.ForeColor = Slate400;

        try
        {
            var ok = await _api.ApproveAppointmentAsync(appointment.Id);
            if (ok)
            {
                _statusLabel.Text = $"Approved: {appointment.FirstName} {appointment.LastName}";
                _statusLabel.ForeColor = SuccessGreen;
                LoadAppointmentsAsync();
            }
            else
            {
                _statusLabel.Text = "Failed to approve.";
                _statusLabel.ForeColor = ErrorRed;
            }
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Error: " + ex.Message;
            _statusLabel.ForeColor = ErrorRed;
        }
        finally
        {
            _approveBtn.Enabled = true;
        }
    }
}
