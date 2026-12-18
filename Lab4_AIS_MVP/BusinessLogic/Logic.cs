using System;
using System.Collections.Generic;
using System.Linq;
using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    /// <summary>Управляет каталогом и скидками, не обращаясь к интерфейсу приложения.</summary>
    public class Logic : ShopServiceBase, IProductLogic
    {
        /// <summary>Получает единый Unit of Work для доступа к репозиториям и общей транзакции.</summary>
        /// <param name="unit">Unit of Work текущего приложения; все используемые репозитории принадлежат ему.</param>
        /// <exception cref="System.ArgumentNullException">Unit of Work не передан.</exception>
        public Logic(IUnitOfWork unit) : base(unit)
        {
        }

        /// <summary>Читает каталог, при необходимости упорядоченный по категориям.</summary>
        /// <param name="grouped">Признак группировки по типу товара.</param>
        /// <returns>Список товаров; пустой список допустим.</returns>
        public List<Product> GetAll(bool grouped = false)
        {
            var result = unit.Products.ReadAll();
            return grouped ? result.OrderBy(p => p.Type).ThenBy(p => p.Name).ToList() : result;
        }

        /// <summary>Добавляет товар или сохраняет изменения выбранного товара.</summary>
        /// <param name="id">Ноль для добавления, иначе ключ изменяемого товара.</param>
        /// <param name="name">Уникальное название до 200 символов.</param>
        /// <param name="type">Один из трёх типов каталога.</param>
        /// <param name="seller">Имя продавца до 100 символов.</param>
        /// <param name="price">Неотрицательная цена единицы.</param>
        /// <param name="stock">Неотрицательный остаток.</param>
        /// <returns>Ключ сохранённого товара.</returns>
        /// <exception cref="ArgumentException">Данные неверны или название занято.</exception>
        public int Save(int id, string name, string type, string seller, decimal price, int stock)
        {
            name = Validation.Text(name, "Название", 200);
            seller = Validation.Text(seller, "Продавец", 100);
            if (type != "Лечебная травка" && type != "Волшебный порошочек" && type != "Отвары")
                throw new ArgumentException("Выберите тип товара.");
            price = Validation.Price(price);
            if (stock < 0)
                throw new ArgumentException("Остаток не может быть отрицательным.");
            int result = id;
            Execute(() =>
            {
                if (unit.Products.ReadAll().Any(p => p.Id != id && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
                    throw new ArgumentException("Товар с таким названием уже существует.");
                Product product = id == 0 ? new Product() : unit.Products.ReadById(id);
                if (product == null)
                    throw new ArgumentException("Товар уже удалён. Обновите список.");
                product.Name = name;
                product.Type = type;
                product.SellerGnome = seller;
                product.Price = price;
                product.Stock = stock;
                if (id == 0)
                    unit.Products.Add(product);
                else
                    unit.Products.Update(product);
                result = product.Id;
            });
            return result;
        }

        /// <summary>Удаляет товар, если он не находится в чьей-либо корзине; историю не удаляет.</summary>
        /// <param name="id">Ключ товара.</param>
        /// <exception cref="ArgumentException">Товар отсутствует или используется в корзине.</exception>
        public void Delete(int id)
        {
            Execute(() =>
            {
                if (unit.Products.ReadById(id) == null)
                    throw new ArgumentException("Товар уже удалён.");
                if (unit.CartItems.ReadAll().Any(p => p.ProductId == id))
                    throw new ArgumentException("Сначала удалите товар из корзин.");
                unit.Products.Delete(id);
            });
        }

        /// <summary>Уменьшает текущую цену на заданный процент; история покупок не меняется.</summary>
        /// <param name="id">Ключ товара.</param>
        /// <param name="percent">Целый процент от 1 до 99.</param>
        /// <exception cref="ArgumentException">Товар отсутствует или процент неверен.</exception>
        public void Discount(int id, int percent)
        {
            if (percent < 1 || percent > 99)
                throw new ArgumentException("Скидка должна быть от 1 до 99%.");
            Execute(() =>
            {
                var product = unit.Products.ReadById(id);
                if (product == null)
                    throw new ArgumentException("Товар уже удалён.");
                product.Price = Validation.Price(product.Price * (1 - percent / 100m));
                unit.Products.Update(product);
            });
        }
    }
}
