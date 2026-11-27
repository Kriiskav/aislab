using System;
using System.Collections.Generic;
using Model;
namespace BusinessLogic
{
    /// <summary>Контракт службы UserLogic, используемый фасадом без зависимости от реализации.</summary>
    public interface IUserLogic
    {
        /// <summary>Уведомляет об успешно сохранённых изменениях.</summary>
        event System.EventHandler Changed;
        /// <summary>Читает зарегистрированных покупателей.</summary>
        /// <returns>Список покупателей по ключу.</returns>

        List<User> GetAll();
        /// <summary>Добавляет покупателя или меняет его имя.</summary>
        /// <param name="id">Ноль для добавления, иначе ключ покупателя.</param>
        /// <param name="name">Уникальное имя до 100 символов.</param>
        /// <returns>Ключ сохранённого покупателя.</returns>
        /// <exception cref="ArgumentException">Имя неверно, занято либо покупатель удалён.</exception>

        int Save(int id, string name);
        /// <summary>Удаляет только покупателя без корзины и без истории.</summary>
        /// <param name="id">Ключ покупателя.</param>
        /// <exception cref="ArgumentException">Есть связанные данные или покупатель отсутствует.</exception>

        void Delete(int id);
    }
}
