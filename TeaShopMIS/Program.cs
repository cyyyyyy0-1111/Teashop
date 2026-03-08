using System;
using System.Windows.Forms;

namespace TeaShopMIS
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 启动登录窗体
            Application.Run(new Form1());
        }
    }
}