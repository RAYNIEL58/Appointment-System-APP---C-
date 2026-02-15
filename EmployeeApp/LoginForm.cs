namespace EmployeeApp;

/// <summary>
/// First form: login with logo. Redirects to MainForm on success.
/// Demo login: username "employee", password "employee".
/// UI layout is in LoginForm.Designer.cs (so the designer shows it).
/// </summary>
public partial class LoginForm : Form
{
    private System.Windows.Forms.Timer? _hoverTimer;
    private Button? _animButton;
    private Color _animFrom;
    private Color _animTo;
    private int _animStep;
    private const int AnimSteps = 6;
    private const int AnimIntervalMs = 20;

    private static readonly Color LoginBtnNormal = Color.FromArgb(229, 25, 55);
    private static readonly Color LoginBtnHover = Color.FromArgb(200, 18, 45);
    private static readonly Color ExitBtnNormal = Color.FromArgb(248, 250, 252);
    private static readonly Color ExitBtnHover = Color.FromArgb(229, 25, 55);

    public LoginForm()
    {
        InitializeComponent();
        _loginBtn.Click += LoginBtn_Click;
        exitBtn.Click += (_, _) => Close();
        titleBarPanel.MouseDown += TitleBar_MouseDown;
        PaintCardBorder();
        SetupButtonHoverAnimation();
        SetupInputFocusStyle();
        TryLoadLogo();
        Load += LoginForm_Load;
    }

    private void LoginForm_Load(object? sender, EventArgs e)
    {
        ApplyRoundedCorners();
        CenterTitleAndSubtitle();
    }

    private void ApplyRoundedCorners()
    {
        const int buttonRadius = 14;
        const int cardRadius = 20;

        _loginBtn.Region = CreateRoundedRegion(_loginBtn.Width, _loginBtn.Height, buttonRadius);
        exitBtn.Region = CreateRoundedRegion(exitBtn.Width, exitBtn.Height, 10);
        card.Region = CreateRoundedRegion(card.Width, card.Height, cardRadius);
    }

    private static Region CreateRoundedRegion(int w, int h, int radius)
    {
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        int d = radius * 2;
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(w - d, 0, d, d, 270, 90);
        path.AddArc(w - d, h - d, d, d, 0, 90);
        path.AddArc(0, h - d, d, d, 90, 90);
        path.CloseFigure();
        return new Region(path);
    }

    private static readonly Color InputBackground = Color.FromArgb(248, 250, 252);

    private void SetupInputFocusStyle()
    {
        void OnEnter(object? sender, EventArgs e)
        {
            if (sender is TextBox tb) tb.BackColor = Color.White;
        }
        void OnLeave(object? sender, EventArgs e)
        {
            if (sender is TextBox tb) tb.BackColor = InputBackground;
        }
        _usernameBox.Enter += OnEnter;
        _usernameBox.Leave += OnLeave;
        _passwordBox.Enter += OnEnter;
        _passwordBox.Leave += OnLeave;
    }

    private void PaintCardBorder()
    {
        card.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            const int cardRadius = 20;
            int w = card.Width - 1;
            int h = card.Height - 1;
            using var cardPath = CreateRoundedRectPath(0, 0, w, h, cardRadius);
            using var cardPen = new Pen(Color.FromArgb(226, 232, 240), 1F);
            g.DrawPath(cardPen, cardPath);

            const int fieldRadius = 12;
            using var fieldPen = new Pen(Color.FromArgb(203, 213, 225), 1F);
            using (var p1 = CreateRoundedRectPath(32, 44, 336, 40, fieldRadius))
                g.DrawPath(fieldPen, p1);
            using (var p2 = CreateRoundedRectPath(32, 120, 336, 40, fieldRadius))
                g.DrawPath(fieldPen, p2);
        };
    }

    private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedRectPath(int x, int y, int w, int h, int radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        int d = radius * 2;
        path.AddArc(x, y, d, d, 180, 90);
        path.AddArc(x + w - d, y, d, d, 270, 90);
        path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        path.AddArc(x, y + h - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void SetupButtonHoverAnimation()
    {
        _hoverTimer = new System.Windows.Forms.Timer { Interval = AnimIntervalMs };
        _hoverTimer.Tick += HoverTimer_Tick;

        _loginBtn.MouseEnter += (_, _) => StartHoverAnimation(_loginBtn, _loginBtn.BackColor, LoginBtnHover);
        _loginBtn.MouseLeave += (_, _) => StartHoverAnimation(_loginBtn, _loginBtn.BackColor, LoginBtnNormal);

        exitBtn.BackColor = ExitBtnNormal;
        exitBtn.UseVisualStyleBackColor = false;
        exitBtn.MouseEnter += (_, _) => StartHoverAnimation(exitBtn, exitBtn.BackColor, ExitBtnHover);
        exitBtn.MouseLeave += (_, _) => StartHoverAnimation(exitBtn, exitBtn.BackColor, ExitBtnNormal);
    }

    private void StartHoverAnimation(Button btn, Color from, Color to)
    {
        _hoverTimer?.Stop();
        _animButton = btn;
        _animFrom = from;
        _animTo = to;
        _animStep = 0;
        _hoverTimer?.Start();
    }

    private void HoverTimer_Tick(object? sender, EventArgs e)
    {
        if (_animButton == null) return;
        _animStep++;
        float t = Math.Min(1f, _animStep / (float)AnimSteps);
        _animButton.BackColor = LerpColor(_animFrom, _animTo, t);
        if (_animStep >= AnimSteps)
            _hoverTimer?.Stop();
    }

    private static Color LerpColor(Color from, Color to, float t)
    {
        int r = (int)(from.R + (to.R - from.R) * t);
        int g = (int)(from.G + (to.G - from.G) * t);
        int b = (int)(from.B + (to.B - from.B) * t);
        int a = (int)(from.A + (to.A - from.A) * t);
        return Color.FromArgb(a, r, g, b);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _hoverTimer?.Stop();
        _hoverTimer?.Dispose();
        base.OnFormClosed(e);
    }

    private void CenterTitleAndSubtitle()
    {
        int w = ClientSize.Width;
        _logoBox.Left = (w - _logoBox.Width) / 2;
        titleLabel.AutoSize = false;
        titleLabel.Left = 0;
        titleLabel.Width = w;
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        subtitleLabel.AutoSize = false;
        subtitleLabel.Left = 0;
        subtitleLabel.Width = w;
        subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        footer.AutoSize = false;
        footer.Left = 0;
        footer.Width = w;
        footer.TextAlign = ContentAlignment.MiddleCenter;
    }

    private void TitleBar_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            NativeHelper.MoveForm(Handle);
    }

    private void TryLoadLogo()
    {
        try
        {
            // Logo next to exe (copied from Assets to output)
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
                    _logoBox.Image = Image.FromFile(p);
                    return;
                }
            }
            // No logo file: show placeholder text
            _logoBox.Paint += (_, e) =>
            {
                using var f = new Font("Segoe UI", 8F);
                e.Graphics.DrawString("Logo", f, Brushes.Gray, 30, 38);
            };
        }
        catch
        {
            _logoBox.Paint += (_, e) =>
            {
                using var f = new Font("Segoe UI", 8F);
                e.Graphics.DrawString("Logo", f, Brushes.Gray, 30, 38);
            };
        }
    }

    private void LoginBtn_Click(object? sender, EventArgs e)
    {
        var user = _usernameBox.Text;
        var pass = _passwordBox.Text;

        _errorLabel.Visible = false;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            _errorLabel.Text = "Please enter username and password.";
            _errorLabel.Visible = true;
            return;
        }

        try
        {
            if (!Connect.ValidateUser(user, pass))
            {
                _errorLabel.Text = "Invalid username or password.";
                _errorLabel.Visible = true;
                return;
            }
        }
        catch (Exception ex)
        {
            _errorLabel.Text = "Cannot connect to database. " + ex.Message;
            _errorLabel.Visible = true;
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
