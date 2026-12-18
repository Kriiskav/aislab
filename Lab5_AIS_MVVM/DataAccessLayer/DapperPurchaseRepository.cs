using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Model;

namespace DataAccessLayer
{
    /// <summary>Реализация CRUD только для Purchase с параметризованными SQL-запросами.</summary>
    public class DapperPurchaseRepository : IRepository<Purchase>
    {
        private DapperSession session;
        /// <summary>Создаёт репозиторий на общей SQL-сессии.</summary>
        /// <param name="session">Сессия соединения и транзакции Unit of Work.</param>
        public DapperPurchaseRepository(DapperSession session)
        {
            this.session = session;
        }

        /// <summary>Добавляет запись и записывает назначенный базой ключ.</summary>
        /// <param name="item">Новая сущность с нулевым Id.</param>
        public void Add(Purchase item)
        {
            item.Id = session.Connection.QuerySingle<int>(@"INSERT INTO [Purchases] ([ReceiptId], [UserId], [ProductId], [ProductName], [UnitPrice], [Quantity], [PurchasedAt]) VALUES (@ReceiptId, @UserId, @ProductId, @ProductName, @UnitPrice, @Quantity, @PurchasedAt); SELECT CAST(SCOPE_IDENTITY() AS int);", item, session.Transaction);
        }

        /// <summary>Удаляет запись по ключу; отсутствие записи игнорируется.</summary>
        /// <param name="id">Ключ удаляемой записи.</param>
        public void Delete(int id)
        {
            session.Connection.Execute("DELETE FROM [Purchases] WHERE Id = @Id", new { Id = id }, session.Transaction);
        }

        /// <summary>Читает все записи без изменения базы.</summary>
        /// <returns>Список по возрастанию Id.</returns>
        public List<Purchase> ReadAll()
        {
            return session.Connection.Query<Purchase>("SELECT * FROM [Purchases] ORDER BY Id", transaction: session.Transaction).ToList();
        }

        /// <summary>Ищет запись по ключу.</summary>
        /// <param name="id">Ключ записи.</param>
        /// <returns>Объект или null, если записи нет.</returns>
        public Purchase ReadById(int id)
        {
            return session.Connection.QuerySingleOrDefault<Purchase>("SELECT * FROM [Purchases] WHERE Id = @Id", new { Id = id }, session.Transaction);
        }

        /// <summary>Обновляет все поля существующей записи.</summary>
        /// <param name="item">Объект с ключом и новыми значениями.</param>
        public void Update(Purchase item)
        {
            int changed = session.Connection.Execute(@"UPDATE [Purchases] SET [ReceiptId] = @ReceiptId, [UserId] = @UserId, [ProductId] = @ProductId, [ProductName] = @ProductName, [UnitPrice] = @UnitPrice, [Quantity] = @Quantity, [PurchasedAt] = @PurchasedAt WHERE Id = @Id", item, session.Transaction);
            if (changed == 0)
                throw new InvalidOperationException("Запись уже удалена.");
        }
    }
}
