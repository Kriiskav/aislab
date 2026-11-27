using System;
using System.Windows.Forms;
using CompositionRoot;
namespace WindowsFormsView
{
    /// <summary>Запускает графическое представление MVP через отдельную точку сборки.</summary>
    internal static class Program
    {
        /// <summary>Открывает форму и освобождает зависимости после её закрытия.</summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            try { using (var form = new MainForm()) using (var host = new ApplicationHost(form)) { host.Start(); Application.Run(form); } }
            catch (Exception ex) { MessageBox.Show(ex.GetBaseException().Message, "Ошибка запуска"); }
        }
    }
}
