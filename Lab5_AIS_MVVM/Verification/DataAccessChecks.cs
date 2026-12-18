using System;
using System.Linq;
using System.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BusinessLogic;
using DataAccessLayer;

namespace Verification
{
    /// <summary>Проверяет реальную транзакцию EF и Dapper только на новой отдельной базе.</summary>
    [TestClass]
    public class DataAccessChecks
    {
        /// <summary>Выполняет покупку, проверяет совместимость провайдеров и настоящий откат SQL.</summary>
        /// <param name = "provider">Проверяемая реализация: EF или Dapper.</param>
        [DataTestMethod]
        [DataRow("EF")]
        [DataRow("Dapper")]
        [TestCategory("Database")]
        public void RealCheckoutAndRollback(string provider)
        {
            if (Environment.GetEnvironmentVariable("AIS_RUN_DATABASE_TESTS") != "1")
                Assert.Inconclusive("Установите AIS_RUN_DATABASE_TESTS=1 для проверки SQL Server LocalDB.");
            string database = "AIS_TestLab_" + Guid.NewGuid().ToString("N");
            string connection = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=" + database + ";Integrated Security=True;Connect Timeout=15";
            DatabaseSetup.Initialize(connection);
            try
            {
                using (IUnitOfWork unit = provider == "EF" ? (IUnitOfWork)new EntityUnitOfWork(connection) : new DapperUnitOfWork(connection))
                {
                    var shop = new ShopServices(new Logic(unit), new UserLogic(unit), new CartLogic(unit), new HistoryLogic(unit));
                    int user = shop.Users.Save(0, "Покупатель");
                    int a = shop.Products.Save(0, "Мята ' ; --", "Отвары", "Гном", 12.50m, 5);
                    int b = shop.Products.Save(0, "Ромашка", "Отвары", "Гном", 20, 1);
                    shop.Cart.Add(user, a, 2);
                    shop.Cart.Add(user, b, 1);
                    shop.Products.Save(b, "Ромашка", "Отвары", "Гном", 20, 0);
                    Assert.ThrowsException<ArgumentException>(() => shop.Cart.Checkout(user));
                    Assert.AreEqual(5, unit.Products.ReadById(a).Stock);
                    Assert.AreEqual(0, shop.History.GetAll(user).Count);
                    Assert.AreEqual(2, shop.Cart.GetAll(user).Count);
                    shop.Products.Save(b, "Ромашка", "Отвары", "Гном", 20, 1);
                    Guid receipt = shop.Cart.Checkout(user);
                    Assert.AreEqual(3, unit.Products.ReadById(a).Stock);
                    Assert.AreEqual(0, shop.Cart.GetAll(user).Count);
                    Assert.AreEqual(2, shop.History.GetAll(user).Count);
                    Assert.IsTrue(shop.History.GetAll(user).All(p => p.ReceiptId == receipt));
                    shop.Products.Discount(a, 50);
                    Assert.AreEqual(12.50m, shop.History.GetAll(user).Single(p => p.ProductId == a).UnitPrice);
                    using (IUnitOfWork other = provider == "EF" ? (IUnitOfWork)new DapperUnitOfWork(connection) : new EntityUnitOfWork(connection))
                    {
                        Assert.AreEqual(2, other.Purchases.ReadAll().Count);
                        Assert.AreEqual(3, other.Products.ReadById(a).Stock);
                        Assert.AreEqual(6.25m, other.Products.ReadById(a).Price);
                    }

                    shop.Products.Delete(a);
                    Assert.AreEqual(2, shop.History.GetAll(user).Count);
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
