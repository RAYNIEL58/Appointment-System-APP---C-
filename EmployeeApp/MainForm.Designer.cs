namespace EmployeeApp;

partial class MainForm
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
        topPanel = new Panel();
        exitBtn = new Button();
        logoBox = new PictureBox();
        brandLabel = new Label();
        titleLabel = new Label();
        _refreshBtn = new Button();
        _approveBtn = new Button();
        _statusLabel = new Label();
        _listContainer = new Panel();
        topPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logoBox).BeginInit();
        SuspendLayout();
        // 
        // topPanel
        // 
        topPanel.BackColor = Color.FromArgb(255, 255, 255);
        topPanel.Controls.Add(exitBtn);
        topPanel.Controls.Add(logoBox);
        topPanel.Controls.Add(brandLabel);
        topPanel.Controls.Add(titleLabel);
        topPanel.Controls.Add(_refreshBtn);
        topPanel.Controls.Add(_approveBtn);
        topPanel.Controls.Add(_statusLabel);
        topPanel.Dock = DockStyle.Top;
        topPanel.Location = new Point(0, 0);
        topPanel.Name = "topPanel";
        topPanel.Size = new Size(1084, 56);
        topPanel.TabIndex = 0;
        // 
        // exitBtn
        // 
        exitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        exitBtn.BackColor = Color.FromArgb(248, 250, 252);
        exitBtn.Cursor = Cursors.Hand;
        exitBtn.FlatAppearance.BorderSize = 0;
        exitBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 25, 55);
        exitBtn.FlatStyle = FlatStyle.Flat;
        exitBtn.Font = new Font("Segoe UI", 11F);
        exitBtn.ForeColor = Color.FromArgb(100, 116, 139);
        exitBtn.Location = new Point(1044, 8);
        exitBtn.Name = "exitBtn";
        exitBtn.Size = new Size(36, 36);
        exitBtn.TabIndex = 5;
        exitBtn.TabStop = false;
        exitBtn.Text = "✕";
        exitBtn.UseVisualStyleBackColor = false;
        // 
        // logoBox
        // 
        logoBox.BackColor = Color.Transparent;
        logoBox.Location = new Point(16, 10);
        logoBox.Name = "logoBox";
        logoBox.Size = new Size(36, 36);
        logoBox.SizeMode = PictureBoxSizeMode.Zoom;
        logoBox.TabIndex = 0;
        logoBox.TabStop = false;
        // 
        // brandLabel
        // 
        brandLabel.AutoSize = true;
        brandLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        brandLabel.ForeColor = Color.FromArgb(229, 25, 55);
        brandLabel.Location = new Point(56, 18);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(82, 19);
        brandLabel.TabIndex = 6;
        brandLabel.Text = "CUDIAMAT";
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 10F);
        titleLabel.ForeColor = Color.FromArgb(100, 116, 139);
        titleLabel.Location = new Point(138, 18);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(156, 19);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Cudiamat Medical Corp.";
        // 
        // _refreshBtn
        // 
        _refreshBtn.BackColor = Color.FromArgb(59, 130, 246);
        _refreshBtn.Cursor = Cursors.Hand;
        _refreshBtn.FlatAppearance.BorderSize = 0;
        _refreshBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        _refreshBtn.FlatStyle = FlatStyle.Flat;
        _refreshBtn.Font = new Font("Segoe UI", 9.5F);
        _refreshBtn.ForeColor = Color.White;
        _refreshBtn.Location = new Point(776, 12);
        _refreshBtn.Name = "_refreshBtn";
        _refreshBtn.Size = new Size(88, 34);
        _refreshBtn.TabIndex = 2;
        _refreshBtn.Text = "Refresh";
        _refreshBtn.UseVisualStyleBackColor = false;
        // 
        // _approveBtn
        // 
        _approveBtn.BackColor = Color.FromArgb(229, 25, 55);
        _approveBtn.Cursor = Cursors.Hand;
        _approveBtn.FlatAppearance.BorderSize = 0;
        _approveBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 18, 45);
        _approveBtn.FlatStyle = FlatStyle.Flat;
        _approveBtn.Font = new Font("Segoe UI Semibold", 9.5F);
        _approveBtn.ForeColor = Color.White;
        _approveBtn.Location = new Point(870, 12);
        _approveBtn.Name = "_approveBtn";
        _approveBtn.Size = new Size(126, 34);
        _approveBtn.TabIndex = 3;
        _approveBtn.Text = "Approve selected";
        _approveBtn.UseVisualStyleBackColor = false;
        // 
        // _statusLabel
        // 
        _statusLabel.AutoSize = true;
        _statusLabel.Font = new Font("Segoe UI", 9F);
        _statusLabel.ForeColor = Color.FromArgb(100, 116, 139);
        _statusLabel.Location = new Point(319, 20);
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(233, 15);
        _statusLabel.TabIndex = 4;
        _statusLabel.Text = "Ready. Click Refresh to load appointments.";
        // 
        // _listContainer
        // 
        _listContainer.AutoScroll = true;
        _listContainer.BackColor = Color.FromArgb(248, 250, 252);
        _listContainer.Dock = DockStyle.Fill;
        _listContainer.Location = new Point(0, 56);
        _listContainer.Name = "_listContainer";
        _listContainer.Size = new Size(1084, 606);
        _listContainer.TabIndex = 1;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1084, 662);
        ControlBox = false;
        Controls.Add(_listContainer);
        Controls.Add(topPanel);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(900, 550);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Cudiamat Medical Corp. - Employee Appointment Portal";
        topPanel.ResumeLayout(false);
        topPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)logoBox).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel topPanel;
    private Button exitBtn;
    private PictureBox logoBox;
    private Label brandLabel;
    private Label titleLabel;
    private Button _refreshBtn;
    private Button _approveBtn;
    private Label _statusLabel;
    private Panel _listContainer;
}
