using System;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.GUI;

namespace _20233801_nguyenhangiang_lab11
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MenuTongHop());
        }
    }
}