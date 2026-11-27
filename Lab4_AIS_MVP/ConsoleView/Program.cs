using System;
using CompositionRoot;
namespace ConsoleView
{
    /// <summary>Открывает консольное представление с Presenter, созданным отдельной точкой сборки.</summary>
    internal static class Program
    {
        /// <summary>Запускает меню и освобождает подписки и ресурсы приложения после выхода.</summary>
        private static void Main()
        {
            Console.InputEncoding = new System.Text.UTF8Encoding(false); Console.OutputEncoding = new System.Text.UTF8Encoding(false);
            try { var view = new ConsoleMenu(); using (var host = new ApplicationHost(view)) { host.Start(); view.Run(); } }
            catch (Exception ex) { Console.WriteLine(ex.GetBaseException().Message); Console.ReadLine(); }
        }
    }
}
