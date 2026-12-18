using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using BusinessLogic;
using Ninject;
using ViewModels;
using WpfView;

namespace Launcher
{
    /// <summary>Собирает по правилу ViewModelFirst отдельно от окна.</summary>
    public static class Program
    {
        /// <summary>Создаёт модель, затем окно и запускается.</summary>
        [STAThread]
        public static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("ru-RU");
            try
            {
                using (var kernel = new StandardKernel(new SimpleConfigModule()))
                {
                    var viewModelManager = new ViewModelManager(kernel.Get<IShopModel>());
                    using (ShopViewModel viewModel = viewModelManager.CreateShop())
                    {
                        var application = new Application();
                        var viewManager = new ViewManager();
                        View view = viewManager.CreateView(viewModel);
                        viewModel.CartRequested += () =>
                        {
                            CartViewModel cartViewModel = viewModelManager.CreateCart(viewModel);
                            View cartView = viewManager.CreateView(cartViewModel);
                            cartView.Owner = view;
                            cartView.ShowDialog();
                        };
                        viewModel.Refresh();
                        application.Run(view);
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось запустить магазин. Проверьте БД.\n" + error.GetBaseException().Message, "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
