using System;
namespace Model
{
    /// <summary>Товар каталога с ценой и доступным остатком.</summary>
    public class Product : IDomainObject
    {
        /// <summary>Идентификатор товара, назначаемый базой.</summary>
        public int Id { get; set; }

        /// <summary>Уникальное название товара.</summary>
        public string Name { get; set; }

        /// <summary>Категория товара.</summary>
        public string Type { get; set; }

        /// <summary>Имя продавца товара.</summary>
        public string SellerGnome { get; set; }

        /// <summary>Цена одной единицы в золотых монетах.</summary>
        public decimal Price { get; set; }

        /// <summary>Количество доступных единиц товара.</summary>
        public int Stock { get; set; }
    }
}
