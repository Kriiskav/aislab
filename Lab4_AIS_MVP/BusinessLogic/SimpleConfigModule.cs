using System;
using System.Configuration;
using Ninject;
using Ninject.Modules;
using DataAccessLayer;
using Model;

namespace BusinessLogic
{
    /// <summary>Сопоставляет абстракции магазина реализациям; репозитории и Unit of Work едины внутри одного контейнера.</summary>
    public class SimpleConfigModule : NinjectModule
    {
        private string provider;
        private string connectionString;
        /// <summary>Читает способ доступа и подключение из настроек запускаемого приложения.</summary>
        public SimpleConfigModule() : this(ConfigurationManager.AppSettings["Repository"] ?? "EF", DatabaseSetup.GetConnectionString())
        {
        }

        /// <summary>Создаёт модуль с явной конфигурацией, например для изолированных тестов.</summary>
        /// <param name="provider">EF или Dapper.</param>
        /// <param name="connectionString">Подключение к выбранной базе.</param>
        /// <exception cref="ArgumentException">Неизвестный способ доступа.</exception>
        public SimpleConfigModule(string provider, string connectionString)
        {
            if (provider != "EF" && provider != "Dapper")
                throw new ArgumentException("Выберите EF или Dapper в App.config.");
            this.provider = provider;
            this.connectionString = connectionString;
        }

        /// <summary>Регистрирует зависимости бизнес-логики и Singleton-репозитории без веб-окружения.</summary>
        public override void Load()
        {
            Bind<IUnitOfWork>().ToMethod(c => CreateUnit()).InSingletonScope();
            Bind<IRepository<Product>>().ToMethod(c => c.Kernel.Get<IUnitOfWork>().Products).InSingletonScope();
            Bind<IRepository<User>>().ToMethod(c => c.Kernel.Get<IUnitOfWork>().Users).InSingletonScope();
            Bind<IRepository<CartItem>>().ToMethod(c => c.Kernel.Get<IUnitOfWork>().CartItems).InSingletonScope();
            Bind<IRepository<Purchase>>().ToMethod(c => c.Kernel.Get<IUnitOfWork>().Purchases).InSingletonScope();
            Bind<Logic>().ToSelf();
            Bind<UserLogic>().ToSelf();
            Bind<CartLogic>().ToSelf();
            Bind<HistoryLogic>().ToSelf();
            Bind<IProductLogic>().To<Logic>().InSingletonScope();
            Bind<IUserLogic>().To<UserLogic>().InSingletonScope();
            Bind<ICartLogic>().To<CartLogic>().InSingletonScope();
            Bind<IHistoryLogic>().To<HistoryLogic>().InSingletonScope();
            Bind<ShopServices>().ToSelf().InSingletonScope();
            Bind<IShopModel>().ToMethod(c => c.Kernel.Get<ShopServices>()).InSingletonScope();
        }

        /// <summary>Подготавливает схему и создаёт один выбранный Unit of Work при первом разрешении зависимости.</summary>
        /// <returns>Unit of Work; контейнер освободит его при закрытии приложения.</returns>
        private IUnitOfWork CreateUnit()
        {
            DatabaseSetup.Initialize(connectionString);
            if (provider == "Dapper")
                return new DapperUnitOfWork(connectionString);
            return new EntityUnitOfWork(connectionString);
        }
    }
}
