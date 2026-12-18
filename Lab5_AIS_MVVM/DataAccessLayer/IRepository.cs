using System.Collections.Generic;
using Model;

namespace DataAccessLayer
{
    /// <summary>Единый контракт CRUD. Реализации работают с одной явно заданной сущностью.</summary>
    /// <typeparam name="T">Класс сущности с идентификатором.</typeparam>
    public interface IRepository<T>
        where T : class, IDomainObject
    {
        /// <summary>Добавляет объект. При откате транзакции изменения в базе отменяются.</summary>
        /// <param name="item">Новый объект с нулевым Id; после вставки получает ключ базы.</param>
        void Add(T item);
        /// <summary>Удаляет существующий объект по ключу.</summary>
        /// <param name="id">Ключ удаляемого объекта; отсутствие объекта не считается ошибкой.</param>
        void Delete(int id);
        /// <summary>Читает все объекты, отсортированные по ключу.</summary>
        /// <returns>Отдельный список объектов без отслеживания изменений.</returns>
        List<T> ReadAll();
        /// <summary>Читает объект по постоянному ключу.</summary>
        /// <param name="id">Ключ искомого объекта.</param>
        /// <returns>Объект или null, если запись не существует.</returns>
        T ReadById(int id);
        /// <summary>Сохраняет поля существующей записи; отсутствие записи считается ошибкой.</summary>
        /// <param name="item">Объект с положительным Id и новыми значениями полей.</param>
        /// <exception cref="System.InvalidOperationException">Объект уже удалён.</exception>
        void Update(T item);
    }
}
