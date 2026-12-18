using System;
using System.Linq;
using System.Data.Entity;
using System.Data.SqlClient;
using Model;

namespace DataAccessLayer
{
    /// <summary>Координирует репозитории Entity и общую транзакцию. Не предназначен для параллельного использования.</summary>
    public class EntityUnitOfWork : IUnitOfWork
    {
        private ShopContext context;
        private bool executing;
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
        public EntityUnitOfWork(string connectionString)
        {
            context = new ShopContext(connectionString);
            var session = new EntitySession(context);
            Products = new EntityProductRepository(session);
            Users = new EntityUserRepository(session);
            CartItems = new EntityCartItemRepository(session);
            Purchases = new EntityPurchaseRepository(session);
        }

        /// <summary>Фиксирует все изменения действия вместе; при исключении откатывает их.</summary>
        /// <param name="action">Изменения через репозитории текущего Unit of Work.</param>
        public void Execute(Action action)
        {
            if (executing)
                throw new InvalidOperationException("Вложенная транзакция запрещена.");
            executing = true;
            try
            {
                using (var transaction = context.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))
                {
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
                }
            }
            finally
            {
                foreach (var entry in context.ChangeTracker.Entries().ToList())
                    entry.State = EntityState.Detached;
                executing = false;
            }
        }

        /// <summary>Освобождает соединение и ресурсы данного Unit of Work.</summary>
        public void Dispose()
        {
            context.Dispose();
        }
    }
}
