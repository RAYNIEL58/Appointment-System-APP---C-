namespace EmployeeApp;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        titleBarPanel = new Panel();
        exitBtn = new Button();
        _logoBox = new PictureBox();
        titleLabel = new Label();
        subtitleLabel = new Label();
        card = new Panel();
        userLabel = new Label();
        passLabel = new Label();
        _passwordBox = new TextBox();
        _usernameBox = new TextBox();
        _errorLabel = new Label();
        _loginBtn = new Button();
        footer = new Label();
        titleBarPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_logoBox).BeginInit();
        card.SuspendLayout();
        SuspendLayout();
        // 
        // titleBarPanel
        // 
        titleBarPanel.BackColor = Color.FromArgb(248, 250, 252);
        titleBarPanel.Controls.Add(exitBtn);
        titleBarPanel.Dock = DockStyle.Top;
        titleBarPanel.Location = new Point(0, 0);
        titleBarPanel.Name = "titleBarPanel";
        titleBarPanel.Size = new Size(460, 40);
        titleBarPanel.TabIndex = 5;
        // 
        // exitBtn
        // 
        exitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        exitBtn.Cursor = Cursors.Hand;
        exitBtn.FlatAppearance.BorderSize = 0;
        exitBtn.FlatStyle = FlatStyle.Flat;
        exitBtn.Font = new Font("Segoe UI", 10F);
        exitBtn.ForeColor = Color.FromArgb(100, 116, 139);
        exitBtn.Location = new Point(420, 0);
        exitBtn.Name = "exitBtn";
        exitBtn.Size = new Size(40, 40);
        exitBtn.TabIndex = 0;
        exitBtn.TabStop = false;
        exitBtn.Text = "✕";
        exitBtn.UseVisualStyleBackColor = true;
        // 
        // _logoBox
        // 
        _logoBox.BackColor = Color.FromArgb(248, 250, 252);
        _logoBox.Location = new Point(186, 52);
        _logoBox.Name = "_logoBox";
        _logoBox.Size = new Size(88, 88);
        _logoBox.SizeMode = PictureBoxSizeMode.Zoom;
        _logoBox.TabIndex = 0;
        _logoBox.TabStop = false;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(15, 23, 42);
        titleLabel.Location = new Point(72, 160);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(289, 32);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Cudiamat Medical Corp.";
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new Font("Segoe UI", 10F);
        subtitleLabel.ForeColor = Color.FromArgb(100, 116, 139);
        subtitleLabel.Location = new Point(175, 198);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(107, 19);
        subtitleLabel.TabIndex = 2;
        subtitleLabel.Text = "Employee Portal";
        // 
        // card
        // 
        card.BackColor = Color.White;
        card.Controls.Add(userLabel);
        card.Controls.Add(passLabel);
        card.Controls.Add(_passwordBox);
        card.Controls.Add(_usernameBox);
        card.Controls.Add(_errorLabel);
        card.Controls.Add(_loginBtn);
        card.Location = new Point(30, 240);
        card.Name = "card";
        card.Size = new Size(400, 320);
        card.TabIndex = 3;
        // 
        // userLabel
        // 
        userLabel.AutoSize = true;
        userLabel.Font = new Font("Segoe UI", 9F);
        userLabel.ForeColor = Color.FromArgb(100, 116, 139);
        userLabel.Location = new Point(32, 24);
        userLabel.Name = "userLabel";
        userLabel.Size = new Size(60, 15);
        userLabel.TabIndex = 0;
        userLabel.Text = "Username";
        // 
        // passLabel
        // 
        passLabel.AutoSize = true;
        passLabel.Font = new Font("Segoe UI", 9F);
        passLabel.ForeColor = Color.FromArgb(100, 116, 139);
        passLabel.Location = new Point(32, 100);
        passLabel.Name = "passLabel";
        passLabel.Size = new Size(57, 15);
        passLabel.TabIndex = 2;
        passLabel.Text = "Password";
        // 
        // _passwordBox
        // 
        _passwordBox.BackColor = Color.White;
        _passwordBox.BorderStyle = BorderStyle.None;
        _passwordBox.Font = new Font("Segoe UI", 11F);
        _passwordBox.ForeColor = Color.FromArgb(15, 23, 42);
        _passwordBox.Location = new Point(44, 130);
        _passwordBox.Name = "_passwordBox";
        _passwordBox.Size = new Size(326, 20);
        _passwordBox.TabIndex = 3;
        _passwordBox.UseSystemPasswordChar = true;
        // 
        // _usernameBox
        // 
        _usernameBox.BackColor = Color.White;
        _usernameBox.BorderStyle = BorderStyle.None;
        _usernameBox.Font = new Font("Segoe UI", 11F);
        _usernameBox.ForeColor = Color.FromArgb(15, 23, 42);
        _usernameBox.Location = new Point(39, 52);
        _usernameBox.Name = "_usernameBox";
        _usernameBox.Size = new Size(336, 20);
        _usernameBox.TabIndex = 1;
        // 
        // _errorLabel
        // 
        _errorLabel.AutoSize = true;
        _errorLabel.Font = new Font("Segoe UI", 9F);
        _errorLabel.ForeColor = Color.FromArgb(229, 25, 55);
        _errorLabel.Location = new Point(32, 172);
        _errorLabel.Name = "_errorLabel";
        _errorLabel.Size = new Size(0, 15);
        _errorLabel.TabIndex = 4;
        _errorLabel.Visible = false;
        // 
        // _loginBtn
        // 
        _loginBtn.BackColor = Color.FromArgb(229, 25, 55);
        _loginBtn.Cursor = Cursors.Hand;
        _loginBtn.FlatAppearance.BorderSize = 0;
        _loginBtn.FlatStyle = FlatStyle.Flat;
        _loginBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _loginBtn.ForeColor = Color.White;
        _loginBtn.Location = new Point(32, 216);
        _loginBtn.Name = "_loginBtn";
        _loginBtn.Size = new Size(336, 44);
        _loginBtn.TabIndex = 5;
        _loginBtn.Text = "Sign in";
        _loginBtn.UseVisualStyleBackColor = false;
        // 
        // footer
        // 
        footer.AutoSize = true;
        footer.Font = new Font("Segoe UI", 8F);
        footer.ForeColor = Color.FromArgb(148, 163, 184);
        footer.Location = new Point(130, 576);
        footer.Name = "footer";
        footer.Size = new Size(180, 13);
        footer.TabIndex = 4;
        footer.Text = "Hari Clinic · Your partner in health";
        // 
        // LoginForm
        // 
        AcceptButton = _loginBtn;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(460, 600);
        ControlBox = false;
        Controls.Add(titleBarPanel);
        Controls.Add(_logoBox);
        Controls.Add(titleLabel);
        Controls.Add(subtitleLabel);
        Controls.Add(card);
        Controls.Add(footer);
        FormBorderStyle = FormBorderStyle.None;
        MaximizeBox = false;
        MinimumSize = new Size(460, 600);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Employee Portal - Cudiamat Medical Corp.";
        titleBarPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_logoBox).EndInit();
        card.ResumeLayout(false);
        card.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel titleBarPanel;
    private Button exitBtn;
    private PictureBox _logoBox;
    private Label titleLabel;
    private Label subtitleLabel;
    private Panel card;
    private Label userLabel;
    private TextBox _usernameBox;
    private Label passLabel;
    private TextBox _passwordBox;
    private Label _errorLabel;
    private Button _loginBtn;
    private Label footer;
}
