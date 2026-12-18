using System;
using System.Windows.Forms;
using Ninject;
using BusinessLogic;
namespace WindowsFormsView
{
    /// <summary>Точка входа графического представления третьей работы.</summary>
    internal static class Program
    {
        /// <summary>Создаёт бизнес-логику через Ninject и освобождает контейнер после закрытия окна.</summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                using (IKernel kernel = new StandardKernel(new SimpleConfigModule()))
                    Application.Run(new MainForm(kernel.Get<ShopServices>()));
            }
            catch (Exception ex) { MessageBox.Show("Ошибка запуска: " + ex.GetBaseException().Message, "Магазин"); }
        }
    }
}
