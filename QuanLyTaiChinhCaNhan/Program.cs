using QuanLyGiaoDich;
using System;
using System.Windows.Forms;

namespace QuanLyTaiChinhCaNhan
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmTrangChu(1));
        }
    }
}