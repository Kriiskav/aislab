using System;
using Ninject;
using BusinessLogic;
namespace ConsoleView
{
    /// <summary>Точка входа третьей работы; службы создаёт DI-контейнер.</summary>
    internal static class Program
    {
        /// <summary>Открывает контейнер, разрешает граф зависимостей и освобождает Singleton-ресурсы при выходе.</summary>
        private static void Main()
        {
            Console.InputEncoding = new System.Text.UTF8Encoding(false);
            Console.OutputEncoding = new System.Text.UTF8Encoding(false);
            try
            {
                using (IKernel kernel = new StandardKernel(new SimpleConfigModule()))
                    ConsoleMenu.Run(kernel.Get<ShopServices>());
            }
            catch (Exception ex) { Console.WriteLine("Ошибка запуска: " + ex.GetBaseException().Message); Console.ReadLine(); }
        }
    }
}

