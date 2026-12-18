using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Model;

namespace DataAccessLayer
{
    /// <summary>Реализация CRUD только для CartItem с параметризованными SQL-запросами.</summary>
    public class DapperCartItemRepository : IRepository<CartItem>
    {
        private DapperSession session;
        /// <summary>Создаёт репозиторий на общей SQL-сессии.</summary>
        /// <param name="session">Сессия соединения и транзакции Unit of Work.</param>
        public DapperCartItemRepository(DapperSession session)
        {
            this.session = session;
        }

        /// <summary>Добавляет запись и записывает назначенный базой ключ.</summary>
        /// <param name="item">Новая сущность с нулевым Id.</param>
        public void Add(CartItem item)
        {
            item.Id = session.Connection.QuerySingle<int>(@"INSERT INTO [CartItems] ([UserId], [ProductId], [Quantity]) VALUES (@UserId, @ProductId, @Quantity); SELECT CAST(SCOPE_IDENTITY() AS int);", item, session.Transaction);
        }

        /// <summary>Удаляет запись по ключу; отсутствие записи игнорируется.</summary>
        /// <param name="id">Ключ удаляемой записи.</param>
        public void Delete(int id)
        {
            session.Connection.Execute("DELETE FROM [CartItems] WHERE Id = @Id", new { Id = id }, session.Transaction);
        }

        /// <summary>Читает все записи без изменения базы.</summary>
        /// <returns>Список по возрастанию Id.</returns>
        public List<CartItem> ReadAll()
        {
            return session.Connection.Query<CartItem>("SELECT * FROM [CartItems] ORDER BY Id", transaction: session.Transaction).ToList();
        }

        /// <summary>Ищет запись по ключу.</summary>
        /// <param name="id">Ключ записи.</param>
        /// <returns>Объект или null, если записи нет.</returns>
        public CartItem ReadById(int id)
        {
            return session.Connection.QuerySingleOrDefault<CartItem>("SELECT * FROM [CartItems] WHERE Id = @Id", new { Id = id }, session.Transaction);
        }

        /// <summary>Обновляет все поля существующей записи.</summary>
        /// <param name="item">Объект с ключом и новыми значениями.</param>
        public void Update(CartItem item)
        {
            int changed = session.Connection.Execute(@"UPDATE [CartItems] SET [UserId] = @UserId, [ProductId] = @ProductId, [Quantity] = @Quantity WHERE Id = @Id", item, session.Transaction);
            if (changed == 0)
                throw new InvalidOperationException("Запись уже удалена.");
        }
    }
}
