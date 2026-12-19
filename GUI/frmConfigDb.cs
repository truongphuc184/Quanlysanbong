using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLySanBong.DAL;

namespace QuanLySanBong.GUI
{
    public partial class frmConfigDb : Form
    {
        public frmConfigDb()
        {
            InitializeComponent();
        }

        private void frmConfigDb_Load(object sender, EventArgs e)
        {
            txtServer.Text = DatabaseHelper.Server;
            txtPort.Text = DatabaseHelper.Port.ToString();
            txtDatabase.Text = DatabaseHelper.Database;
            txtUserId.Text = DatabaseHelper.UserId;
            txtPassword.Text = DatabaseHelper.Password;
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            ApplySettingsFromUI();
            lblStatus.ForeColor = Color.Blue;
            lblStatus.Text = "Đang kiểm tra kết nối đến MySQL Server...";
            Application.DoEvents();

            if (DatabaseHelper.TestConnection(out string errMsg))
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "✓ Kết nối MySQL Server thành công!";
                MessageBox.Show("Kết nối MySQL Server thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = $"✗ Thất bại: {errMsg}";
                MessageBox.Show($"Kết nối thất bại!\n\nChi tiết lỗi:\n{errMsg}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ApplySettingsFromUI();
            MessageBox.Show("Đã lưu cấu hình kết nối MySQL thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ApplySettingsFromUI()
        {
            DatabaseHelper.Server = txtServer.Text.Trim();
            if (uint.TryParse(txtPort.Text.Trim(), out uint port))
            {
                DatabaseHelper.Port = port;
            }
            DatabaseHelper.Database = txtDatabase.Text.Trim();
            DatabaseHelper.UserId = txtUserId.Text.Trim();
            DatabaseHelper.Password = txtPassword.Text;
        }
    }
}
