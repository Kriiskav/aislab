using System;
using System.Collections.Generic;
using System.Linq;
using Model;
using DataAccessLayer;
namespace BusinessLogic
{
    /// <summary>Управляет корзиной и атомарным оформлением покупки.</summary>
    public class CartLogic
    {

        private readonly IUnitOfWork unit;
        /// <summary>Получает единый Unit of Work для доступа к репозиториям и общей транзакции.</summary>
        /// <param name="unit">Unit of Work текущего приложения; все используемые репозитории принадлежат ему.</param>
        /// <exception cref="System.ArgumentNullException">Unit of Work не передан.</exception>
        public CartLogic(IUnitOfWork unit)
        {
            if (unit == null) throw new System.ArgumentNullException(nameof(unit));
            this.unit = unit;
        }
        /// <summary>Показывает корзину одного покупателя с текущими ценами.</summary>
        /// <param name="userId">Ключ владельца корзины.</param>
        /// <returns>Строки выбранного покупателя; чужие позиции не возвращаются.</returns>
        public List<CartRow> GetAll(int userId)
        {
            var result = new List<CartRow>();
            foreach (var item in unit.CartItems.ReadAll().Where(c => c.UserId == userId))
            {
                var product = unit.Products.ReadById(item.ProductId);
                if (product == null) throw new ArgumentException("Товар корзины больше не существует.");
                result.Add(new CartRow
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    Name = product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }
            return result;
        }
        /// <summary>Добавляет количество к корзине; повторный товар объединяется с прежней позицией.</summary>
        /// <param name="userId">Ключ покупателя.</param>
        /// <param name="productId">Ключ товара.</param>
        /// <param name="quantity">Положительное добавляемое количество.</param>
        /// <exception cref="ArgumentException">Количество неверно, покупатель или товар отсутствует, остатка недостаточно.</exception>
        public void Add(int userId, int productId, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Количество должно быть больше нуля.");
            unit.Execute(() =>
            {
                RequireUser(userId);
                var product = unit.Products.ReadById(productId);
                if (product == null) throw new ArgumentException("Товар уже удалён.");
                var item = unit.CartItems.ReadAll().FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
                long total = (long)quantity + (item == null ? 0 : item.Quantity);
                if (total > product.Stock) throw new ArgumentException("На складе недостаточно товара.");
                if (item == null) unit.CartItems.Add(new CartItem { UserId = userId, ProductId = productId, Quantity = quantity });
                else { item.Quantity = (int)total; unit.CartItems.Update(item); }
            });
        }
        /// <summary>Устанавливает количество в выбранной позиции своей корзины.</summary>
        /// <param name="userId">Ключ владельца.</param>
        /// <param name="itemId">Ключ позиции корзины.</param>
        /// <param name="quantity">Новое положительное количество.</param>
        /// <exception cref="ArgumentException">Позиция чужая, отсутствует или количество недопустимо.</exception>
        public void ChangeQuantity(int userId, int itemId, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Количество должно быть больше нуля.");
            unit.Execute(() =>
            {
                var item = RequireItem(userId, itemId);
                var product = unit.Products.ReadById(item.ProductId);
                if (product == null || product.Stock < quantity) throw new ArgumentException("На складе недостаточно товара.");
                item.Quantity = quantity;
                unit.CartItems.Update(item);
            });
        }
        /// <summary>Удаляет позицию только из корзины её владельца.</summary>
        /// <param name="userId">Ключ владельца.</param>
        /// <param name="itemId">Ключ позиции.</param>
        /// <exception cref="ArgumentException">Позиция не принадлежит покупателю или отсутствует.</exception>
        public void Remove(int userId, int itemId)
        { unit.Execute(() => { RequireItem(userId, itemId); unit.CartItems.Delete(itemId); }); }
        /// <summary>Оформляет всю корзину: списывает остатки, сохраняет историю и очищает корзину одной транзакцией.</summary>
        /// <param name="userId">Ключ покупателя.</param>
        /// <returns>Общий номер оформленного заказа.</returns>
        /// <exception cref="ArgumentException">Корзина пустая, покупатель отсутствует или изменился доступный остаток.</exception>
        public Guid Checkout(int userId)
        {
            Guid receipt = Guid.NewGuid();
            DateTime now = DateTime.Now;
            unit.Execute(() =>
            {
                RequireUser(userId);
                var items = unit.CartItems.ReadAll().Where(c => c.UserId == userId).ToList();
                if (items.Count == 0) throw new ArgumentException("Корзина пуста.");
                foreach (var item in items)
                {
                    var product = unit.Products.ReadById(item.ProductId);
                    if (product == null || product.Stock < item.Quantity)
                        throw new ArgumentException("Недостаточно товара: " + (product == null ? "удалённый товар" : product.Name));
                    product.Stock -= item.Quantity;
                    unit.Products.Update(product);
                    unit.Purchases.Add(new Purchase
                    {
                        ReceiptId = receipt,
                        UserId = userId,
                        ProductId = product.Id,
                        ProductName = product.Name,
                        UnitPrice = product.Price,
                        Quantity = item.Quantity,
                        PurchasedAt = now
                    });
                    unit.CartItems.Delete(item.Id);
                }
            });
            return receipt;
        }
        /// <summary>Проверяет существование покупателя до изменения его корзины.</summary>
        /// <param name="userId">Ключ покупателя.</param>
        private void RequireUser(int userId)
        { if (unit.Users.ReadById(userId) == null) throw new ArgumentException("Выберите существующего покупателя."); }
        /// <summary>Проверяет принадлежность позиции владельцу.</summary>
        /// <param name="userId">Ожидаемый владелец.</param>
        /// <param name="itemId">Ключ позиции.</param>
        /// <returns>Проверенная позиция корзины.</returns>
        private CartItem RequireItem(int userId, int itemId)
        {
            var item = unit.CartItems.ReadById(itemId);
            if (item == null || item.UserId != userId) throw new ArgumentException("Позиция не найдена в вашей корзине.");
            return item;
        }
    }
}
