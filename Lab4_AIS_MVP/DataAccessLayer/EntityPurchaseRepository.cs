using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Model;

namespace DataAccessLayer
{
    /// <summary>Реализация CRUD для Purchase через Entity Framework; изменения фиксирует Unit of Work.</summary>
    public class EntityPurchaseRepository : IRepository<Purchase>
    {
        private EntitySession session;
        /// <summary>Создаёт репозиторий Purchase на общей сессии EF.</summary>
        /// <param name="session">Сессия, которой управляет Unit of Work.</param>
        public EntityPurchaseRepository(EntitySession session)
        {
            this.session = session;
        }

        /// <summary>Добавляет запись в текущую транзакцию.</summary>
        /// <param name="item">Новая сущность; база назначает её Id.</param>
        public void Add(Purchase item)
        {
            session.Context.Set<Purchase>().Add(item);
            session.Context.SaveChanges();
        }

        /// <summary>Удаляет запись по ключу в текущей транзакции.</summary>
        /// <param name="id">Ключ записи; отсутствующий ключ игнорируется.</param>
        public void Delete(int id)
        {
            var stored = session.Context.Set<Purchase>().Find(id);
            if (stored == null)
                return;
            session.Context.Set<Purchase>().Remove(stored);
            session.Context.SaveChanges();
        }

        /// <summary>Возвращает все записи без отслеживания изменений.</summary>
        /// <returns>Список записей по возрастанию Id.</returns>
        public List<Purchase> ReadAll()
        {
            return session.Context.Set<Purchase>().AsNoTracking().OrderBy(p => p.Id).ToList();
        }

        /// <summary>Ищет запись по ключу.</summary>
        /// <param name="id">Ключ записи.</param>
        /// <returns>Найденный объект или null.</returns>
        public Purchase ReadById(int id)
        {
            return session.Context.Set<Purchase>().AsNoTracking().FirstOrDefault(p => p.Id == id);
        }

        /// <summary>Сохраняет новые значения существующей записи.</summary>
        /// <param name="item">Сущность с ключом и обновлёнными полями.</param>
        public void Update(Purchase item)
        {
            var stored = session.Context.Set<Purchase>().Find(item.Id);
            if (stored == null)
                throw new InvalidOperationException("Запись уже удалена.");
            session.Context.Entry(stored).CurrentValues.SetValues(item);
            session.Context.SaveChanges();
        }
    }
}
