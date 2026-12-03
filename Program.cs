using System;
using System.Windows.Forms;
using Bai1_QuanLyThietBi.Forms;

namespace Bai1_QuanLyThietBi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmDeviceManager());
        }
    }
}
