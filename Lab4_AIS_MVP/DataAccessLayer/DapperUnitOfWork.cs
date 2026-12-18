using System;
using System.Linq;
using System.Data.Entity;
using System.Data.SqlClient;
using Model;

namespace DataAccessLayer
{
    /// <summary>Координирует репозитории Dapper и общую транзакцию. Не предназначен для параллельного использования.</summary>
    public class DapperUnitOfWork : IUnitOfWork
    {
        private DapperSession session;
        /// <summary>Общий репозиторий Product данного Unit of Work.</summary>
        public IRepository<Product> Products { get; private set; }
        /// <summary>Общий репозиторий User данного Unit of Work.</summary>
        public IRepository<User> Users { get; private set; }
        /// <summary>Общий репозиторий CartItem данного Unit of Work.</summary>
        public IRepository<CartItem> CartItems { get; private set; }
        /// <summary>Общий репозиторий Purchase данного Unit of Work.</summary>
        public IRepository<Purchase> Purchases { get; private set; }

        /// <summary>Открывает ресурсы и создаёт по одному репозиторию каждой сущности.</summary>
        /// <param name="connectionString">Подключение к заранее подготовленной базе.</param>
        public DapperUnitOfWork(string connectionString)
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            session = new DapperSession(connection);
            Products = new DapperProductRepository(session);
            Users = new DapperUserRepository(session);
            CartItems = new DapperCartItemRepository(session);
            Purchases = new DapperPurchaseRepository(session);
        }

        /// <summary>Фиксирует все изменения действия вместе; при исключении откатывает их.</summary>
        /// <param name="action">Изменения через репозитории текущего Unit of Work.</param>
        public void Execute(Action action)
        {
            if (session.Transaction != null)
                throw new InvalidOperationException("Вложенная транзакция запрещена.");
            using (var transaction = session.Connection.BeginTransaction(System.Data.IsolationLevel.Serializable))
            {
                session.Transaction = transaction;
                try
                {
                    action();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    session.Transaction = null;
                }
            }
        }

        /// <summary>Освобождает соединение и ресурсы данного Unit of Work.</summary>
        public void Dispose()
        {
            session.Connection.Dispose();
        }
    }
}
