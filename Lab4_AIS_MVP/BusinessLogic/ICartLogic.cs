using System;
using System.Collections.Generic;
using Model;
namespace BusinessLogic
{
    /// <summary>Контракт службы CartLogic, используемый фасадом без зависимости от реализации.</summary>
    public interface ICartLogic
    {
        /// <summary>Уведомляет об успешно сохранённых изменениях.</summary>
        event System.EventHandler Changed;
        /// <summary>Показывает корзину одного покупателя с текущими ценами.</summary>
        /// <param name="userId">Ключ владельца корзины.</param>
        /// <returns>Строки выбранного покупателя; чужие позиции не возвращаются.</returns>

        List<CartRow> GetAll(int userId);
        /// <summary>Добавляет количество к корзине; повторный товар объединяется с прежней позицией.</summary>
        /// <param name="userId">Ключ покупателя.</param>
        /// <param name="productId">Ключ товара.</param>
        /// <param name="quantity">Положительное добавляемое количество.</param>
        /// <exception cref="ArgumentException">Количество неверно, покупатель или товар отсутствует, остатка недостаточно.</exception>

        void Add(int userId, int productId, int quantity);
        /// <summary>Устанавливает количество в выбранной позиции своей корзины.</summary>
        /// <param name="userId">Ключ владельца.</param>
        /// <param name="itemId">Ключ позиции корзины.</param>
        /// <param name="quantity">Новое положительное количество.</param>
        /// <exception cref="ArgumentException">Позиция чужая, отсутствует или количество недопустимо.</exception>

        void ChangeQuantity(int userId, int itemId, int quantity);
        /// <summary>Удаляет позицию только из корзины её владельца.</summary>
        /// <param name="userId">Ключ владельца.</param>
        /// <param name="itemId">Ключ позиции.</param>
        /// <exception cref="ArgumentException">Позиция не принадлежит покупателю или отсутствует.</exception>

        void Remove(int userId, int itemId);
        /// <summary>Оформляет всю корзину: списывает остатки, сохраняет историю и очищает корзину одной транзакцией.</summary>
        /// <param name="userId">Ключ покупателя.</param>
        /// <returns>Общий номер оформленного заказа.</returns>
        /// <exception cref="ArgumentException">Корзина пустая, покупатель отсутствует или изменился доступный остаток.</exception>

        Guid Checkout(int userId);
    }
}
