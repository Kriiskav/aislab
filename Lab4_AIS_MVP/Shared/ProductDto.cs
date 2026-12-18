using System;

namespace Shared
{
    /// <summary>Данные ProductDto для отображения без связи с ORM.</summary>
    public class ProductDto
    {
        /// <summary>Постоянный ключ записи; ноль используется для создания новой записи.</summary>
        public int Id { get; set; }
        /// <summary>Название товара либо имя покупателя, введённое пользователем.</summary>
        public string Name { get; set; }
        /// <summary>Категория товара каталога.</summary>
        public string Type { get; set; }
        /// <summary>Имя продавца товара.</summary>
        public string SellerGnome { get; set; }
        /// <summary>Цена единицы товара в золотых монетах.</summary>
        public decimal Price { get; set; }
        /// <summary>Количество доступных единиц товара на складе.</summary>
        public int Stock { get; set; }
    }
}
