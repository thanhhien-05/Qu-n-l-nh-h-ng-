using System;
using System.Windows.Forms;

namespace QuanLiNhaHang
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // run login form
            Login loginForm = new Login();
            Application.Run(loginForm);
        }
    }
}