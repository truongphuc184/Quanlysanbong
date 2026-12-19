using System;
using System.Windows.Forms;
using QuanLySanBong.GUI;

namespace QuanLySanBong
{
    static class Program
    {
        /// <summary>
        /// Điểm khởi chạy chính (Main entry point) của ứng dụng C# WinForms
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                ApplicationConfiguration.Initialize();
                Application.Run(new frmMain());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi không mong muốn:\n{ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
