using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BusinessLogic;
using DataAccessLayer;

namespace Verification
{
    /// <summary>Проверяет бизнес-правила без реальной базы.</summary>
    [TestClass]
    public class BusinessLogicChecks
    {
        private MemoryUnitOfWork unit;
        private ShopServices shop;
        private int user;
        private int product;
        /// <summary>Создаёт независимое окружение для каждого теста.</summary>
        [TestInitialize]
        public void Start()
        {
            unit = new MemoryUnitOfWork();
            shop = new ShopServices(new Logic(unit), new UserLogic(unit), new CartLogic(unit), new HistoryLogic(unit));
            user = shop.Users.Save(0, "Анна");
            product = shop.Products.Save(0, "Мята", "Отвары", "Гном", 100, 5);
        }

        /// <summary>Проверяет одинаковый ввод цены с запятой и точкой.</summary>
        /// <param name = "text">Строка цены.</param>
        [DataTestMethod]
        [DataRow("12,50")]
        [DataRow("12.50")]
        public void PriceSeparators(string text)
        {
            Assert.AreEqual(12.50m, Validation.ReadPrice(text));
        }

        /// <summary>Отклоняет неоднозначные и пустые денежные значения.</summary>
        /// <param name = "text">Неверная строка.</param>
        [DataTestMethod]
        [DataRow("")]
        [DataRow("abc")]
        [DataRow("1,2.3")]
        [DataRow("-1")]
        public void InvalidPrice(string text)
        {
            Assert.ThrowsException<ArgumentException>(() => Validation.ReadPrice(text));
        }

        /// <summary>Не допускает отрицательные остатки и цены.</summary>
        [TestMethod]
        public void NegativeValues()
        {
            Assert.ThrowsException<ArgumentException>(() => shop.Products.Save(0, "x", "Отвары", "Гном", -1, 1));
            Assert.ThrowsException<ArgumentException>(() => shop.Products.Save(0, "x", "Отвары", "Гном", 1, -1));
        }

        /// <summary>Запрещает повторные имена без учёта регистра и пробелов по краям.</summary>
        [TestMethod]
        public void Duplicates()
        {
            Assert.ThrowsException<ArgumentException>(() => shop.Users.Save(0, " анна "));
            Assert.ThrowsException<ArgumentException>(() => shop.Products.Save(0, " мята ", "Отвары", "Гном", 1, 1));
        }

        /// <summary>Сохраняет постоянный ключ при переименовании.</summary>
        [TestMethod]
        public void RenamePreservesId()
        {
            Assert.AreEqual(product, shop.Products.Save(product, "Новая мята", "Отвары", "Гном", 20, 5));
            Assert.AreEqual("Новая мята", unit.Products.ReadById(product).Name);
        }

        /// <summary>Повторное добавление объединяет количество одной позиции.</summary>
        [TestMethod]
        public void MergeCart()
        {
            shop.Cart.Add(user, product, 1);
            shop.Cart.Add(user, product, 2);
            Assert.AreEqual(1, shop.Cart.GetAll(user).Count);
            Assert.AreEqual(3, shop.Cart.GetAll(user)[0].Quantity);
        }

        /// <summary>Не позволяет превысить остаток или добавить нулевое количество.</summary>
        [TestMethod]
        public void CartLimits()
        {
            Assert.ThrowsException<ArgumentException>(() => shop.Cart.Add(user, product, 0));
            shop.Cart.Add(user, product, 4);
            Assert.ThrowsException<ArgumentException>(() => shop.Cart.Add(user, product, int.MaxValue));
            Assert.AreEqual(4, shop.Cart.GetAll(user)[0].Quantity);
        }

        /// <summary>Не позволяет другому покупателю менять или удалять чужую корзину.</summary>
        [TestMethod]
        public void Ownership()
        {
            int second = shop.Users.Save(0, "Борис");
            shop.Cart.Add(user, product, 1);
            int item = shop.Cart.GetAll(user)[0].Id;
            Assert.AreEqual(0, shop.Cart.GetAll(second).Count);
            Assert.ThrowsException<ArgumentException>(() => shop.Cart.Remove(second, item));
            Assert.ThrowsException<ArgumentException>(() => shop.Cart.ChangeQuantity(second, item, 2));
        }

        /// <summary>Изменяет количество и удаляет позицию без изменения склада.</summary>
        [TestMethod]
        public void EditCart()
        {
            shop.Cart.Add(user, product, 1);
            int id = shop.Cart.GetAll(user)[0].Id;
            shop.Cart.ChangeQuantity(user, id, 3);
            Assert.AreEqual(3, shop.Cart.GetAll(user)[0].Quantity);
            shop.Cart.Remove(user, id);
            Assert.AreEqual(0, shop.Cart.GetAll(user).Count);
            Assert.AreEqual(5, unit.Products.ReadById(product).Stock);
        }

        /// <summary>Фиксирует фактические цены, списывает остаток и очищает только купленную корзину.</summary>
        [TestMethod]
        public void CheckoutAndSnapshot()
        {
            shop.Cart.Add(user, product, 2);
            shop.Products.Discount(product, 25);
            var receipt = shop.Cart.Checkout(user);
            var history = shop.History.GetAll(user);
            Assert.AreEqual(3, unit.Products.ReadById(product).Stock);
            Assert.AreEqual(0, shop.Cart.GetAll(user).Count);
            Assert.AreEqual(75m, history[0].UnitPrice);
            Assert.AreEqual(receipt, history[0].ReceiptId);
            shop.Products.Save(product, "Другое имя", "Отвары", "Гном", 10, 3);
            Assert.AreEqual("Мята", shop.History.GetAll(user)[0].ProductName);
            Assert.AreEqual(75m, shop.History.GetAll(user)[0].UnitPrice);
            Assert.ThrowsException<ArgumentException>(() => shop.Cart.Checkout(user));
        }

        /// <summary>Сбой второй позиции откатывает первую, историю и очистку корзины.</summary>
        [TestMethod]
        public void CheckoutRollback()
        {
            int second = shop.Products.Save(0, "Ромашка", "Отвары", "Гном", 20, 1);
            shop.Cart.Add(user, product, 1);
            shop.Cart.Add(user, second, 1);
            shop.Products.Save(second, "Ромашка", "Отвары", "Гном", 20, 0);
            Assert.ThrowsException<ArgumentException>(() => shop.Cart.Checkout(user));
            Assert.AreEqual(5, unit.Products.ReadById(product).Stock);
            Assert.AreEqual(2, shop.Cart.GetAll(user).Count);
            Assert.AreEqual(0, shop.History.GetAll(user).Count);
        }

        /// <summary>Защищает связанные корзины и историю от удаления владельца.</summary>
        [TestMethod]
        public void DeletionRules()
        {
            shop.Cart.Add(user, product, 1);
            Assert.ThrowsException<ArgumentException>(() => shop.Products.Delete(product));
            Assert.ThrowsException<ArgumentException>(() => shop.Users.Delete(user));
            shop.Cart.Checkout(user);
            shop.Products.Delete(product);
            Assert.AreEqual(1, shop.History.GetAll(user).Count);
            Assert.ThrowsException<ArgumentException>(() => shop.Users.Delete(user));
        }

        /// <summary>Проверяет округление скидки и отклонение недопустимого процента.</summary>
        [TestMethod]
        public void DiscountLimits()
        {
            Assert.ThrowsException<ArgumentException>(() => shop.Products.Discount(product, 100));
            shop.Products.Discount(product, 25);
            Assert.AreEqual(75m, unit.Products.ReadById(product).Price);
        }
    }
}
