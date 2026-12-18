using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Model;

namespace DataAccessLayer
{
    /// <summary>Реализация CRUD только для Product с параметризованными SQL-запросами.</summary>
    public class DapperProductRepository : IRepository<Product>
    {
        private DapperSession session;
        /// <summary>Создаёт репозиторий на общей SQL-сессии.</summary>
        /// <param name="session">Сессия соединения и транзакции Unit of Work.</param>
        public DapperProductRepository(DapperSession session)
        {
            this.session = session;
        }

        /// <summary>Добавляет запись и записывает назначенный базой ключ.</summary>
        /// <param name="item">Новая сущность с нулевым Id.</param>
        public void Add(Product item)
        {
            item.Id = session.Connection.QuerySingle<int>(@"INSERT INTO [Products] ([Name], [Type], [SellerGnome], [Price], [Stock]) VALUES (@Name, @Type, @SellerGnome, @Price, @Stock); SELECT CAST(SCOPE_IDENTITY() AS int);", item, session.Transaction);
        }

        /// <summary>Удаляет запись по ключу; отсутствие записи игнорируется.</summary>
        /// <param name="id">Ключ удаляемой записи.</param>
        public void Delete(int id)
        {
            session.Connection.Execute("DELETE FROM [Products] WHERE Id = @Id", new { Id = id }, session.Transaction);
        }

        /// <summary>Читает все записи без изменения базы.</summary>
        /// <returns>Список по возрастанию Id.</returns>
        public List<Product> ReadAll()
        {
            return session.Connection.Query<Product>("SELECT * FROM [Products] ORDER BY Id", transaction: session.Transaction).ToList();
        }

        /// <summary>Ищет запись по ключу.</summary>
        /// <param name="id">Ключ записи.</param>
        /// <returns>Объект или null, если записи нет.</returns>
        public Product ReadById(int id)
        {
            return session.Connection.QuerySingleOrDefault<Product>("SELECT * FROM [Products] WHERE Id = @Id", new { Id = id }, session.Transaction);
        }

        /// <summary>Обновляет все поля существующей записи.</summary>
        /// <param name="item">Объект с ключом и новыми значениями.</param>
        public void Update(Product item)
        {
            int changed = session.Connection.Execute(@"UPDATE [Products] SET [Name] = @Name, [Type] = @Type, [SellerGnome] = @SellerGnome, [Price] = @Price, [Stock] = @Stock WHERE Id = @Id", item, session.Transaction);
            if (changed == 0)
                throw new InvalidOperationException("Запись уже удалена.");
        }
    }
}
