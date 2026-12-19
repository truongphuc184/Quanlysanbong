namespace QuanLySanBong.GUI
{
    partial class frmConfigDb
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblServer;
        private TextBox txtServer;
        private Label lblPort;
        private TextBox txtPort;
        private Label lblDatabase;
        private TextBox txtDatabase;
        private Label lblUserId;
        private TextBox txtUserId;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnTestConnection;
        private Button btnSave;
        private Button btnCancel;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblServer = new Label();
            txtServer = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblDatabase = new Label();
            txtDatabase = new TextBox();
            lblUserId = new Label();
            txtUserId = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnTestConnection = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.FromArgb(41, 128, 185);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CẤU HÌNH KẾT NỐI MYSQL SERVER";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(35, 75);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(82, 17);
            lblServer.TabIndex = 1;
            lblServer.Text = "Server / Host:";
            // 
            // txtServer
            // 
            txtServer.Location = new Point(135, 72);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(245, 25);
            txtServer.TabIndex = 2;
            txtServer.Text = "localhost";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(35, 115);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(35, 17);
            lblPort.TabIndex = 3;
            lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(135, 112);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(245, 25);
            txtPort.TabIndex = 4;
            txtPort.Text = "3306";
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.Location = new Point(35, 155);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(66, 17);
            lblDatabase.TabIndex = 5;
            lblDatabase.Text = "Database:";
            // 
            // txtDatabase
            // 
            txtDatabase.Location = new Point(135, 152);
            txtDatabase.Name = "txtDatabase";
            txtDatabase.Size = new Size(245, 25);
            txtDatabase.TabIndex = 6;
            txtDatabase.Text = "QuanLySanBong";
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Location = new Point(35, 195);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(54, 17);
            lblUserId.TabIndex = 7;
            lblUserId.Text = "User ID:";
            // 
            // txtUserId
            // 
            txtUserId.Location = new Point(135, 192);
            txtUserId.Name = "txtUserId";
            txtUserId.Size = new Size(245, 25);
            txtUserId.TabIndex = 8;
            txtUserId.Text = "root";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(35, 235);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 17);
            lblPassword.TabIndex = 9;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(135, 232);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.Size = new Size(245, 25);
            txtPassword.TabIndex = 10;
            // 
            // btnTestConnection
            // 
            btnTestConnection.BackColor = Color.FromArgb(243, 156, 18);
            btnTestConnection.FlatAppearance.BorderSize = 0;
            btnTestConnection.FlatStyle = FlatStyle.Flat;
            btnTestConnection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTestConnection.ForeColor = Color.White;
            btnTestConnection.Location = new Point(35, 275);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(115, 35);
            btnTestConnection.TabIndex = 11;
            btnTestConnection.Text = "Kiểm tra kết nối";
            btnTestConnection.UseVisualStyleBackColor = false;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(175, 275);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 35);
            btnSave.TabIndex = 12;
            btnSave.Text = "Lưu cấu hình";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(290, 275);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 35);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Đóng";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(35, 325);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(345, 45);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Sẵn sàng kết nối MySQL...";
            // 
            // frmConfigDb
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(420, 385);
            Controls.Add(lblStatus);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnTestConnection);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUserId);
            Controls.Add(lblUserId);
            Controls.Add(txtDatabase);
            Controls.Add(lblDatabase);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtServer);
            Controls.Add(lblServer);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmConfigDb";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cấu hình kết nối MySQL";
            Load += frmConfigDb_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
