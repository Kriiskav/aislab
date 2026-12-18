using System;
using System.Linq;
using System.Windows.Forms;
using CompositionRoot;
using WindowsFormsView;
using ConsoleView;

namespace Launcher
{
    /// <summary>Единственная точка запуска, отделённая от обеих реализаций View.</summary>
    internal static class Program
    {
        /// <summary>Сначала собирает Presenter, затем создаёт выбранное представление.</summary>
        /// <param name="args">Параметр --console запускает консоль; без него открывается форма.</param>
        [STAThread]
        private static void Main(string[] args)
        {
            Console.InputEncoding = new System.Text.UTF8Encoding(false);
            Console.OutputEncoding = new System.Text.UTF8Encoding(false);
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var host = new ApplicationHost())
                {
                    if (args.Contains("--console"))
                    {
                        var view = new ConsoleMenu();
                        host.Attach(view);
                        host.Start();
                        view.Run();
                    }
                    else
                    {
                        using (var view = new MainForm())
                        {
                            host.Attach(view);
                            host.Start();
                            Application.Run(view);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (args.Contains("--console"))
                    Console.WriteLine(ex.GetBaseException().Message);
                else
                    MessageBox.Show(ex.GetBaseException().Message, "Ошибка запуска");
            }
        }
    }
}
