using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Model;

namespace DataAccessLayer
{
    /// <summary>Реализация CRUD для CartItem через Entity Framework; изменения фиксирует Unit of Work.</summary>
    public class EntityCartItemRepository : IRepository<CartItem>
    {
        private EntitySession session;
        /// <summary>Создаёт репозиторий CartItem на общей сессии EF.</summary>
        /// <param name="session">Сессия, которой управляет Unit of Work.</param>
        public EntityCartItemRepository(EntitySession session)
        {
            this.session = session;
        }

        /// <summary>Добавляет запись в текущую транзакцию.</summary>
        /// <param name="item">Новая сущность; база назначает её Id.</param>
        public void Add(CartItem item)
        {
            session.Context.Set<CartItem>().Add(item);
            session.Context.SaveChanges();
        }

        /// <summary>Удаляет запись по ключу в текущей транзакции.</summary>
        /// <param name="id">Ключ записи; отсутствующий ключ игнорируется.</param>
        public void Delete(int id)
        {
            var stored = session.Context.Set<CartItem>().Find(id);
            if (stored == null)
                return;
            session.Context.Set<CartItem>().Remove(stored);
            session.Context.SaveChanges();
        }

        /// <summary>Возвращает все записи без отслеживания изменений.</summary>
        /// <returns>Список записей по возрастанию Id.</returns>
        public List<CartItem> ReadAll()
        {
            return session.Context.Set<CartItem>().AsNoTracking().OrderBy(p => p.Id).ToList();
        }

        /// <summary>Ищет запись по ключу.</summary>
        /// <param name="id">Ключ записи.</param>
        /// <returns>Найденный объект или null.</returns>
        public CartItem ReadById(int id)
        {
            return session.Context.Set<CartItem>().AsNoTracking().FirstOrDefault(p => p.Id == id);
        }

        /// <summary>Сохраняет новые значения существующей записи.</summary>
        /// <param name="item">Сущность с ключом и обновлёнными полями.</param>
        public void Update(CartItem item)
        {
            var stored = session.Context.Set<CartItem>().Find(item.Id);
            if (stored == null)
                throw new InvalidOperationException("Запись уже удалена.");
            session.Context.Entry(stored).CurrentValues.SetValues(item);
            session.Context.SaveChanges();
        }
    }
}
