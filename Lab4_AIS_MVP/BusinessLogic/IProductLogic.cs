using System;
using System.Collections.Generic;
using Model;
namespace BusinessLogic
{
    /// <summary>Контракт службы Logic, используемый фасадом без зависимости от реализации.</summary>
    public interface IProductLogic
    {
        /// <summary>Уведомляет об успешно сохранённых изменениях.</summary>
        event System.EventHandler Changed;
        /// <summary>Читает каталог, при необходимости упорядоченный по категориям.</summary>
        /// <param name="grouped">Признак группировки по типу товара.</param>
        /// <returns>Список товаров; пустой список допустим.</returns>

        List<Product> GetAll(bool grouped = false);
        /// <summary>Добавляет товар или сохраняет изменения выбранного товара.</summary>
        /// <param name="id">Ноль для добавления, иначе ключ изменяемого товара.</param>
        /// <param name="name">Уникальное название до 200 символов.</param>
        /// <param name="type">Один из трёх типов каталога.</param>
        /// <param name="seller">Имя продавца до 100 символов.</param>
        /// <param name="price">Неотрицательная цена единицы.</param>
        /// <param name="stock">Неотрицательный остаток.</param>
        /// <returns>Ключ сохранённого товара.</returns>
        /// <exception cref="ArgumentException">Данные неверны или название занято.</exception>

        int Save(int id, string name, string type, string seller, decimal price, int stock);
        /// <summary>Удаляет товар, если он не находится в чьей-либо корзине; историю не удаляет.</summary>
        /// <param name="id">Ключ товара.</param>
        /// <exception cref="ArgumentException">Товар отсутствует или используется в корзине.</exception>

        void Delete(int id);
        /// <summary>Уменьшает текущую цену на заданный процент; история покупок не меняется.</summary>
        /// <param name="id">Ключ товара.</param>
        /// <param name="percent">Целый процент от 1 до 99.</param>
        /// <exception cref="ArgumentException">Товар отсутствует или процент неверен.</exception>

        void Discount(int id, int percent);
    }
}
