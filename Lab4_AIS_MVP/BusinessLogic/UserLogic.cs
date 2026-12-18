using System;
using System.Collections.Generic;
using System.Linq;
using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    /// <summary>Регистрирует и изменяет покупателей магазина; аутентификацию не выполняет.</summary>
    public class UserLogic : ShopServiceBase, IUserLogic
    {
        /// <summary>Получает единый Unit of Work для доступа к репозиториям и общей транзакции.</summary>
        /// <param name="unit">Unit of Work текущего приложения; все используемые репозитории принадлежат ему.</param>
        /// <exception cref="System.ArgumentNullException">Unit of Work не передан.</exception>
        public UserLogic(IUnitOfWork unit) : base(unit)
        {
        }

        /// <summary>Читает зарегистрированных покупателей.</summary>
        /// <returns>Список покупателей по ключу.</returns>
        public List<User> GetAll()
        {
            return unit.Users.ReadAll();
        }

        /// <summary>Добавляет покупателя или меняет его имя.</summary>
        /// <param name="id">Ноль для добавления, иначе ключ покупателя.</param>
        /// <param name="name">Уникальное имя до 100 символов.</param>
        /// <returns>Ключ сохранённого покупателя.</returns>
        /// <exception cref="ArgumentException">Имя неверно, занято либо покупатель удалён.</exception>
        public int Save(int id, string name)
        {
            name = Validation.Text(name, "Имя покупателя", 100);
            int result = id;
            Execute(() =>
            {
                if (unit.Users.ReadAll().Any(u => u.Id != id && string.Equals(u.Name, name, StringComparison.OrdinalIgnoreCase)))
                    throw new ArgumentException("Покупатель с таким именем уже есть.");
                var user = id == 0 ? new User() : unit.Users.ReadById(id);
                if (user == null)
                    throw new ArgumentException("Покупатель уже удалён.");
                user.Name = name;
                if (id == 0)
                    unit.Users.Add(user);
                else
                    unit.Users.Update(user);
                result = user.Id;
            });
            return result;
        }

        /// <summary>Удаляет только покупателя без корзины и без истории.</summary>
        /// <param name="id">Ключ покупателя.</param>
        /// <exception cref="ArgumentException">Есть связанные данные или покупатель отсутствует.</exception>
        public void Delete(int id)
        {
            Execute(() =>
            {
                if (unit.Users.ReadById(id) == null)
                    throw new ArgumentException("Покупатель уже удалён.");
                if (unit.CartItems.ReadAll().Any(c => c.UserId == id) || unit.Purchases.ReadAll().Any(p => p.UserId == id))
                    throw new ArgumentException("Нельзя удалить покупателя с корзиной или историей покупок.");
                unit.Users.Delete(id);
            });
        }
    }
}
