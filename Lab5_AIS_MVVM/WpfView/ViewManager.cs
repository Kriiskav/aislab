using System;
using ViewModels;

namespace WpfView
{
    /// <summary>Явно сопоставляет готовую модель представления с её окном.</summary>
    public class ViewManager
    {
        /// <summary>Создаёт окно после модели представления и устанавливает контекст привязок.</summary>
        /// <param name = "viewModel">Ранее созданная модель представления магазина.</param>
        /// <returns>Окно магазина с настроенным DataContext.</returns>
        public View CreateView(ShopViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            var view = new MainWindow();
            view.DataContext = viewModel;
            return view;
        }

        /// <summary>Создаёт окно корзины для ранее подготовленной модели представления.</summary>
        /// <param name="viewModel">Модель представления корзины.</param>
        /// <returns>Окно корзины с настроенным DataContext.</returns>
        public View CreateView(CartViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            var view = new CartWindow();
            view.DataContext = viewModel;
            return view;
        }
    }
}
