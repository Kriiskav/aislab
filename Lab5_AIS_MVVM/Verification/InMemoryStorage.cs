using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using DataAccessLayer;
using Model;

namespace Verification
{
    /// <summary>Изолированное хранилище для unit-тестов, не подключающееся к SQL Server.</summary>
    /// <typeparam name = "T">Тип тестируемой сущности с ключом.</typeparam>
    public class MemoryRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private List<T> items = new List<T>();
        private int nextId = 1;
        /// <summary>Копирует объект, чтобы чтение не меняло сохранённое состояние.</summary>
        /// <param name = "item">Исходный объект.</param>
        /// <returns>Отдельная копия или null.</returns>
        private static T Copy(T item)
        {
            if (item == null)
                return null;
            var serializer = new DataContractSerializer(typeof(T));
            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, item);
                stream.Position = 0;
                return (T)serializer.ReadObject(stream);
            }
        }

        /// <summary>Назначает тестовый ключ и сохраняет копию.</summary>
        /// <param name = "item">Новая сущность.</param>
        public void Add(T item)
        {
            item.Id = nextId++;
            items.Add(Copy(item));
        }

        /// <summary>Удаляет запись с заданным ключом.</summary>
        /// <param name = "id">Ключ записи.</param>
        public void Delete(int id)
        {
            items.RemoveAll(p => p.Id == id);
        }

        /// <summary>Читает отдельные копии всех записей.</summary>
        /// <returns>Список копий сущностей.</returns>
        public List<T> ReadAll()
        {
            return items.Select(Copy).ToList();
        }

        /// <summary>Читает копию по ключу.</summary>
        /// <param name = "id">Ключ записи.</param>
        /// <returns>Копия или null.</returns>
        public T ReadById(int id)
        {
            return Copy(items.FirstOrDefault(p => p.Id == id));
        }

        /// <summary>Заменяет поля существующего объекта.</summary>
        /// <param name = "item">Изменённый объект.</param>
        public void Update(T item)
        {
            int index = items.FindIndex(p => p.Id == item.Id);
            if (index < 0)
                throw new InvalidOperationException("Запись уже удалена.");
            items[index] = Copy(item);
        }

        /// <summary>Восстанавливает снимок после ошибки тестируемой операции.</summary>
        /// <param name = "snapshot">Копии состояния до операции.</param>
        public void Restore(List<T> snapshot)
        {
            items = snapshot.Select(Copy).ToList();
        }
    }

    /// <summary>Тестовая транзакция через снимки памяти для проверки бизнес-правил.</summary>
    public class MemoryUnitOfWork : IUnitOfWork
    {
        private MemoryRepository<Product> products = new MemoryRepository<Product>();
        private MemoryRepository<User> users = new MemoryRepository<User>();
        private MemoryRepository<CartItem> cart = new MemoryRepository<CartItem>();
        private MemoryRepository<Purchase> history = new MemoryRepository<Purchase>();
        /// <summary>Тестовый каталог.</summary>
        public IRepository<Product> Products
        {
            get
            {
                return products;
            }
        }

        /// <summary>Тестовые покупатели.</summary>
        public IRepository<User> Users
        {
            get
            {
                return users;
            }
        }

        /// <summary>Тестовые корзины.</summary>
        public IRepository<CartItem> CartItems
        {
            get
            {
                return cart;
            }
        }

        /// <summary>Тестовая история.</summary>
        public IRepository<Purchase> Purchases
        {
            get
            {
                return history;
            }
        }

        /// <summary>Выполняет действие с восстановлением снимка при исключении.</summary>
        /// <param name = "action">Проверяемое изменение.</param>
        public void Execute(Action action)
        {
            var a = products.ReadAll();
            var b = users.ReadAll();
            var c = cart.ReadAll();
            var d = history.ReadAll();
            try
            {
                action();
            }
            catch
            {
                products.Restore(a);
                users.Restore(b);
                cart.Restore(c);
                history.Restore(d);
                throw;
            }
        }

        /// <summary>Не требует освобождения внешних ресурсов.</summary>
        public void Dispose()
        {
        }
    }
}
