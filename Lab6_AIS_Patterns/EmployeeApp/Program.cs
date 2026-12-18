using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace EmployeeApp
{
    /// <summary>Запускает интерактивный пример декоратора и стратегии.</summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ru-RU");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
