using System;
using Model;

namespace DataAccessLayer
{
    /// <summary>Объединяет репозитории и атомарное сохранение. Используется одним потоком приложения.</summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>Репозиторий товаров в общей транзакции.</summary>
        IRepository<Product> Products { get; }

        /// <summary>Репозиторий покупателей в общей транзакции.</summary>
        IRepository<User> Users { get; }

        /// <summary>Репозиторий корзины в общей транзакции.</summary>
        IRepository<CartItem> CartItems { get; }

        /// <summary>Репозиторий истории в общей транзакции.</summary>
        IRepository<Purchase> Purchases { get; }

        /// <summary>Выполняет изменения одной транзакцией с уровнем Serializable; при ошибке откатывает всё.</summary>
        /// <param name="action">Операции репозиториев без вложенного Execute.</param>
        /// <exception cref="InvalidOperationException">Обнаружена вложенная транзакция.</exception>
        void Execute(Action action);
    }
}
