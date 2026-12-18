using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Model;

namespace DataAccessLayer
{
    /// <summary>Реализация CRUD для User через Entity Framework; изменения фиксирует Unit of Work.</summary>
    public class EntityUserRepository : IRepository<User>
    {
        private EntitySession session;
        /// <summary>Создаёт репозиторий User на общей сессии EF.</summary>
        /// <param name="session">Сессия, которой управляет Unit of Work.</param>
        public EntityUserRepository(EntitySession session)
        {
            this.session = session;
        }

        /// <summary>Добавляет запись в текущую транзакцию.</summary>
        /// <param name="item">Новая сущность; база назначает её Id.</param>
        public void Add(User item)
        {
            session.Context.Set<User>().Add(item);
            session.Context.SaveChanges();
        }

        /// <summary>Удаляет запись по ключу в текущей транзакции.</summary>
        /// <param name="id">Ключ записи; отсутствующий ключ игнорируется.</param>
        public void Delete(int id)
        {
            var stored = session.Context.Set<User>().Find(id);
            if (stored == null)
                return;
            session.Context.Set<User>().Remove(stored);
            session.Context.SaveChanges();
        }

        /// <summary>Возвращает все записи без отслеживания изменений.</summary>
        /// <returns>Список записей по возрастанию Id.</returns>
        public List<User> ReadAll()
        {
            return session.Context.Set<User>().AsNoTracking().OrderBy(p => p.Id).ToList();
        }

        /// <summary>Ищет запись по ключу.</summary>
        /// <param name="id">Ключ записи.</param>
        /// <returns>Найденный объект или null.</returns>
        public User ReadById(int id)
        {
            return session.Context.Set<User>().AsNoTracking().FirstOrDefault(p => p.Id == id);
        }

        /// <summary>Сохраняет новые значения существующей записи.</summary>
        /// <param name="item">Сущность с ключом и обновлёнными полями.</param>
        public void Update(User item)
        {
            var stored = session.Context.Set<User>().Find(item.Id);
            if (stored == null)
                throw new InvalidOperationException("Запись уже удалена.");
            session.Context.Entry(stored).CurrentValues.SetValues(item);
            session.Context.SaveChanges();
        }
    }
}
