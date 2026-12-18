using System;
using Ninject;
using BusinessLogic;
using Shared;
using Presenter;

namespace CompositionRoot
{
    /// <summary>Создаёт Presenter до представления и управляет временем жизни приложения.</summary>
    public class ApplicationHost : IDisposable
    {
        private IKernel kernel;
        private ShopPresenter presenter;
        /// <summary>Собирает модель и Presenter, ещё не создавая View.</summary>
        public ApplicationHost()
        {
            kernel = new StandardKernel(new SimpleConfigModule());
            try
            {
                presenter = new ShopPresenter(kernel.Get<IShopModel>());
            }
            catch
            {
                kernel.Dispose();
                throw;
            }
        }

        /// <summary>Подключает представление к подготовленному Presenter.</summary>
        /// <param name="view">View, созданное после ApplicationHost.</param>
        public void Attach(IShopView view)
        {
            presenter.Attach(view);
        }

        /// <summary>Загружает исходные данные.</summary>
        public void Start()
        {
            presenter.Start();
        }

        /// <summary>Снимает подписки и освобождает контейнер.</summary>
        public void Dispose()
        {
            presenter.Dispose();
            kernel.Dispose();
        }
    }
}
