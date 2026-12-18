using System;
using System.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;
using BusinessLogic;
using DataAccessLayer;
using Model;

namespace Verification
{
    /// <summary>Проверяет реальное создание служб и Singleton-репозиториев Ninject.</summary>
    [TestClass]
    public class DependencyInjectionChecks
    {
        /// <summary>Повторные разрешения возвращают один репозиторий и одну транзакционную сессию.</summary>
        /// <param name = "provider">EF или Dapper.</param>
        [DataTestMethod]
        [DataRow("EF")]
        [DataRow("Dapper")]
        [TestCategory("Database")]
        public void SingletonAndInjection(string provider)
        {
            if (Environment.GetEnvironmentVariable("AIS_RUN_DATABASE_TESTS") != "1")
                Assert.Inconclusive("Установите AIS_RUN_DATABASE_TESTS=1 для проверки LocalDB.");
            string connection = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=AIS_TestLab_" + Guid.NewGuid().ToString("N") + ";Integrated Security=True;Connect Timeout=15";
            try
            {
                using (IKernel kernel = new StandardKernel(new SimpleConfigModule(provider, connection)))
                {
                    Assert.AreSame(kernel.Get<IRepository<Product>>(), kernel.Get<IRepository<Product>>());
                    Assert.AreSame(kernel.Get<IRepository<User>>(), kernel.Get<IRepository<User>>());
                    Assert.AreSame(kernel.Get<IRepository<CartItem>>(), kernel.Get<IRepository<CartItem>>());
                    Assert.AreSame(kernel.Get<IRepository<Purchase>>(), kernel.Get<IRepository<Purchase>>());
                    Assert.AreSame(kernel.Get<IUnitOfWork>(), kernel.Get<IUnitOfWork>());
                    Assert.AreSame(kernel.Get<IUnitOfWork>().Products, kernel.Get<IRepository<Product>>());
                    ShopServices shop = kernel.Get<ShopServices>();
                    int user = shop.Users.Save(0, "Анна");
                    int product = shop.Products.Save(0, "Мята", "Отвары", "Гном", 10, 2);
                    shop.Cart.Add(user, product, 1);
                    shop.Cart.Checkout(user);
                    Assert.AreEqual(1, shop.History.GetAll(user).Count);
                    Assert.AreEqual(1, kernel.Get<IRepository<Product>>().ReadById(product).Stock);
                }
            }
            finally
            {
                SqlConnection.ClearAllPools();
                using (var context = new ShopContext(connection))
                    context.Database.Delete();
            }
        }
    }
}
