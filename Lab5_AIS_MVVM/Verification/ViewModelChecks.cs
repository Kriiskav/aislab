using System;
using System.ComponentModel;
using System.Linq;
using BusinessLogic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shared;
using ViewModels;

namespace Verification
{
    /// <summary>Проверяет команды MVVM без окон и реальной базы.</summary>
    [TestClass]
    public class ViewModelChecks
    {
        private MemoryUnitOfWork unit;
        private ShopServices model;
        private ShopViewModel viewModel;
        /// <summary>Создаёт независимую модель для каждого теста.</summary>
        [TestInitialize]
        public void Start()
        {
            unit = new MemoryUnitOfWork();
            model = new ShopServices(new Logic(unit), new UserLogic(unit), new CartLogic(unit), new HistoryLogic(unit));
            viewModel = new ViewModelManager(model).CreateShop();
            viewModel.Refresh();
        }

        /// <summary>Освобождает подписки после каждого теста.</summary>
        [TestCleanup]
        public void Finish()
        {
            viewModel.Dispose();
            model.Dispose();
            unit.Dispose();
        }

        private void CreateUser(string name)
        {
            viewModel.NewUserCommand.Execute();
            viewModel.UserDraft.Name = name;
            viewModel.SaveUserCommand.Execute();
        }

        private void CreateProduct(string name = "Мята")
        {
            viewModel.NewProductCommand.Execute();
            viewModel.ProductDraft.Name = name;
            viewModel.ProductDraft.Type = "Отвары";
            viewModel.ProductDraft.Seller = "Гном";
            viewModel.ProductDraft.Price = "12,50";
            viewModel.ProductDraft.Stock = "5";
            viewModel.SaveProductCommand.Execute();
        }

        /// <summary>Открытие корзины требует покупателя и не создаёт второе состояние магазина.</summary>
        [TestMethod]
        public void CartWindowRequestAndSharedState()
        {
            int requests = 0;
            viewModel.CartRequested += () => requests++;
            viewModel.OpenCartCommand.Execute();
            Assert.AreEqual(0, requests);
            Assert.IsTrue(viewModel.Message.Contains("Выберите покупателя"));
            CreateUser("Анна");
            CreateProduct();
            viewModel.AddToCartCommand.Execute();
            viewModel.OpenCartCommand.Execute();
            Assert.AreEqual(1, requests);
            CartViewModel cart = new ViewModelManager(model).CreateCart(viewModel);
            Assert.AreSame(viewModel, cart.Shop);
            Assert.AreSame(viewModel.Cart, cart.Shop.Cart);
            Assert.AreEqual(1, cart.Shop.Cart.Count);
            cart.Shop.CheckoutCommand.Execute();
            Assert.AreEqual(0, viewModel.Cart.Count);
            Assert.AreEqual(1, viewModel.History.Count);
        }

        /// <summary>Проверяет создание, выбор, изменение и удаление товара.</summary>
        [TestMethod]
        public void ProductCrud()
        {
            CreateProduct();
            Assert.AreEqual(1, viewModel.Products.Count);
            int id = viewModel.SelectedProduct.Id;
            Assert.AreEqual(id, viewModel.ProductDraft.Id);
            viewModel.ProductDraft.Name = "Ромашка";
            viewModel.ProductDraft.Price = "20.75";
            Assert.AreEqual("Мята", viewModel.Products[0].Name);
            Assert.AreEqual("Мята", unit.Products.ReadById(id).Name);
            viewModel.SaveProductCommand.Execute();
            Assert.AreEqual(id, viewModel.SelectedProduct.Id);
            Assert.AreEqual("Ромашка", unit.Products.ReadById(id).Name);
            Assert.AreEqual(20.75m, viewModel.Products[0].Price);
            viewModel.DeleteProductCommand.Execute();
            Assert.AreEqual(0, viewModel.Products.Count);
            Assert.AreEqual(0, viewModel.ProductDraft.Id);
        }

        /// <summary>Не сохраняет неверные числа и сохраняет введённый текст для исправления.</summary>
        /// <param name = "price">Проверяемая цена.</param>
        /// <param name = "stock">Проверяемый остаток.</param>
        [DataTestMethod]
        [DataRow("abc", "5")]
        [DataRow("-1", "5")]
        [DataRow("1,2.3", "5")]
        [DataRow("12", "1.5")]
        [DataRow("12", "-1")]
        [DataRow("12", "999999999999999999999")]
        public void InvalidProductNumbers(string price, string stock)
        {
            CreateProduct();
            int id = viewModel.SelectedProduct.Id;
            viewModel.ProductDraft.Price = price;
            viewModel.ProductDraft.Stock = stock;
            viewModel.SaveProductCommand.Execute();
            Assert.AreEqual(12.50m, unit.Products.ReadById(id).Price);
            Assert.AreEqual(5, unit.Products.ReadById(id).Stock);
            Assert.AreEqual(price, viewModel.ProductDraft.Price);
            Assert.AreEqual(stock, viewModel.ProductDraft.Stock);
            Assert.IsFalse(string.IsNullOrEmpty(viewModel.Message));
        }

        /// <summary>Проверяет скидку, корзину, покупку, историю и постоянство снимка цены.</summary>
        [TestMethod]
        public void PurchaseFlow()
        {
            CreateUser("Анна");
            CreateProduct();
            int product = viewModel.SelectedProduct.Id;
            viewModel.Quantity = "2";
            viewModel.AddToCartCommand.Execute();
            Assert.AreEqual(25m, viewModel.CartTotal);
            viewModel.SelectedCartItem = viewModel.Cart[0];
            viewModel.Quantity = "3";
            viewModel.ChangeQuantityCommand.Execute();
            Assert.AreEqual(37.50m, viewModel.CartTotal);
            viewModel.Percent = "20";
            viewModel.DiscountCommand.Execute();
            Assert.AreEqual(30m, viewModel.CartTotal);
            viewModel.CheckoutCommand.Execute();
            Assert.AreEqual(0, viewModel.Cart.Count);
            Assert.AreEqual(0m, viewModel.CartTotal);
            Assert.AreEqual(1, viewModel.History.Count);
            Assert.AreEqual(10m, viewModel.History[0].UnitPrice);
            Assert.AreEqual(2, unit.Products.ReadById(product).Stock);
            viewModel.Percent = "50";
            viewModel.DiscountCommand.Execute();
            Assert.AreEqual(10m, viewModel.History[0].UnitPrice);
            viewModel.DeleteProductCommand.Execute();
            Assert.AreEqual(0, viewModel.Products.Count);
            Assert.AreEqual(1, viewModel.History.Count);
        }

        /// <summary>Переключает корзины покупателей и отклоняет операции без выбора.</summary>
        [TestMethod]
        public void UserSelectionAndCartRemoval()
        {
            CreateUser("Анна");
            int first = viewModel.SelectedUser.Id;
            CreateProduct();
            viewModel.AddToCartCommand.Execute();
            CreateUser("Борис");
            Assert.AreEqual("Борис", viewModel.SelectedUser.Name);
            Assert.AreEqual(0, viewModel.Cart.Count);
            viewModel.SelectedUser = viewModel.Users.Single(u => u.Id == first);
            Assert.AreEqual(1, viewModel.Cart.Count);
            viewModel.SelectedCartItem = viewModel.Cart[0];
            viewModel.RemoveCartItemCommand.Execute();
            Assert.AreEqual(0, viewModel.Cart.Count);
            viewModel.UserDraft.Name = "Анна Иванова";
            viewModel.SaveUserCommand.Execute();
            Assert.AreEqual(first, viewModel.SelectedUser.Id);
            Assert.AreEqual("Анна Иванова", unit.Users.ReadById(first).Name);
            viewModel.DeleteUserCommand.Execute();
            Assert.AreEqual(1, viewModel.Users.Count);
            Assert.AreEqual("Борис", viewModel.SelectedUser.Name);
        }

        /// <summary>Не изменяет корзину при неверном количестве и не применяет неверную скидку.</summary>
        [TestMethod]
        public void InvalidQuantityAndDiscount()
        {
            CreateUser("Анна");
            CreateProduct();
            foreach (string value in new[]
            {
                "0",
                "-2",
                "abc",
                "1.5",
                "9999999999999",
                "6"
            }

            )
            {
                viewModel.Quantity = value;
                viewModel.AddToCartCommand.Execute();
                Assert.AreEqual(0, viewModel.Cart.Count);
            }

            foreach (string value in new[]
            {
                "0",
                "100",
                "abc",
                "1.5"
            }

            )
            {
                viewModel.Percent = value;
                viewModel.DiscountCommand.Execute();
                Assert.AreEqual(12.50m, viewModel.Products[0].Price);
            }
        }

        /// <summary>Обрабатывает отсутствие выбора без исключений и записи данных.</summary>
        [TestMethod]
        public void MissingSelection()
        {
            viewModel.DeleteProductCommand.Execute();
            viewModel.DiscountCommand.Execute();
            viewModel.DeleteUserCommand.Execute();
            viewModel.AddToCartCommand.Execute();
            viewModel.ChangeQuantityCommand.Execute();
            viewModel.RemoveCartItemCommand.Execute();
            viewModel.CheckoutCommand.Execute();
            Assert.AreEqual(0, unit.Products.ReadAll().Count);
            Assert.AreEqual(0, unit.Users.ReadAll().Count);
            Assert.IsTrue(viewModel.Message.Contains("Выберите"));
        }

        /// <summary>Получает одно итоговое обновление и не изменяет сущность при редактировании DTO.</summary>
        [TestMethod]
        public void DtoNotificationsAndSingleRefresh()
        {
            CreateProduct();
            int notifications = 0;
            viewModel.Products.ListChanged += (sender, args) =>
            {
                if (args.ListChangedType == ListChangedType.ItemChanged)
                {
                    notifications++;
                }
            };
            viewModel.Products[0].Name = "Локальный текст";
            Assert.AreEqual(1, notifications);
            Assert.AreEqual("Мята", unit.Products.ReadAll()[0].Name);
            int snapshots = 0;
            model.Changed += (sender, args) => snapshots++;
            viewModel.Percent = "10";
            viewModel.DiscountCommand.Execute();
            Assert.AreEqual(1, snapshots);
            Assert.AreEqual("Мята", viewModel.SelectedProduct.Name);
        }

        /// <summary>Проверяет обновление от внешней операции и прекращение обновлений после Dispose.</summary>
        [TestMethod]
        public void ExternalChangesAndDispose()
        {
            model.Products.Save(0, "Мята", "Отвары", "Гном", 1, 2);
            Assert.AreEqual(1, viewModel.Products.Count);
            viewModel.Dispose();
            model.Products.Save(0, "Ромашка", "Отвары", "Гном", 1, 2);
            Assert.AreEqual(1, viewModel.Products.Count);
        }

        /// <summary>Все передаваемые в списках DTO поддерживают уведомления WPF.</summary>
        [TestMethod]
        public void AllDtoHaveNotifications()
        {
            NotifyDto[] values =
            {
                new ProductDto(),
                new UserDto(),
                new CartDto(),
                new PurchaseDto(),
                new ProductEditDto()
            };
            int count = 0;
            foreach (NotifyDto dto in values)
            {
                dto.PropertyChanged += (sender, args) => count++;
            }

            ((ProductDto)values[0]).Stock = 5;
            ((UserDto)values[1]).Name = "Анна";
            ((CartDto)values[2]).Quantity = 2;
            ((PurchaseDto)values[3]).Total = 25;
            ((ProductEditDto)values[4]).Price = "25";
            Assert.AreEqual(5, count);
        }
    }
}
