using System;
using System.Data.SqlClient;
using System.Linq;
using BusinessLogic;
using DataAccessLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;
using ViewModels;

namespace Verification
{
    /// <summary>Проверяет команды MVVM с настоящей базой и повторным открытием магазина.</summary>
    [TestClass]
    public class ViewModelDatabaseChecks
    {
        /// <summary>Покупает товар через ViewModel и читает сохранённую историю другим провайдером.</summary>
        /// <param name = "provider">Провайдер записи: EF или Dapper.</param>
        [DataTestMethod]
        [DataRow("EF")]
        [DataRow("Dapper")]
        [TestCategory("Database")]
        public void PurchaseAndReopen(string provider)
        {
            if (Environment.GetEnvironmentVariable("AIS_RUN_DATABASE_TESTS") != "1")
            {
                Assert.Inconclusive("Установите AIS_RUN_DATABASE_TESTS=1 для проверки SQL Server LocalDB.");
            }

            string connection = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=AIS_TestLab_" + Guid.NewGuid().ToString("N") + ";Integrated Security=True;Connect Timeout=15";
            try
            {
                using (IKernel kernel = new StandardKernel(new SimpleConfigModule(provider, connection)))
                using (ShopViewModel vm = new ViewModelManager(kernel.Get<IShopModel>()).CreateShop())
                {
                    vm.Refresh();
                    vm.UserDraft.Name = "Анна";
                    vm.SaveUserCommand.Execute();
                    vm.ProductDraft.Name = "Мята";
                    vm.ProductDraft.Type = "Отвары";
                    vm.ProductDraft.Seller = "Гном";
                    vm.ProductDraft.Price = "12,50";
                    vm.ProductDraft.Stock = "5";
                    vm.SaveProductCommand.Execute();
                    Assert.AreEqual(1, vm.Products.Count, vm.Message);
                    Assert.AreEqual(1, vm.Users.Count, vm.Message);
                    vm.Quantity = "2";
                    vm.AddToCartCommand.Execute();
                    Assert.AreEqual(25m, vm.CartTotal, vm.Message);
                    vm.CheckoutCommand.Execute();
                    Assert.AreEqual(1, vm.History.Count, vm.Message);
                    Assert.AreEqual(3, vm.Products[0].Stock);
                }

                string otherProvider = "EF";
                if (provider == "EF")
                {
                    otherProvider = "Dapper";
                }

                using (IKernel kernel = new StandardKernel(new SimpleConfigModule(otherProvider, connection)))
                using (ShopViewModel vm = new ViewModelManager(kernel.Get<IShopModel>()).CreateShop())
                {
                    vm.Refresh();
                    Assert.AreEqual(1, vm.History.Count, vm.Message);
                    Assert.AreEqual(25m, vm.History.Single().Total);
                    Assert.AreEqual(0, vm.Cart.Count);
                    Assert.AreEqual(3, vm.Products.Single().Stock);
                }
            }
            finally
            {
                SqlConnection.ClearAllPools();
                using (var context = new ShopContext(connection))
                {
                    context.Database.Delete();
                }
            }
        }
    }
}
