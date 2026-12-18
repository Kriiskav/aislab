using System;

namespace Shared
{
    /// <summary>Данные команды представления.</summary>
    public class ShopRequest : EventArgs
    {
        /// <summary>Действие пользователя, которое должен обработать Presenter.</summary>
        public ShopCommand Command { get; set; }
        /// <summary>Постоянный ключ записи; ноль используется для создания новой записи.</summary>
        public int Id { get; set; }
        /// <summary>Ключ выбранного покупателя.</summary>
        public int UserId { get; set; }
        /// <summary>Название товара либо имя покупателя, введённое пользователем.</summary>
        public string Name { get; set; }
        /// <summary>Категория товара каталога.</summary>
        public string Type { get; set; }
        /// <summary>Имя продавца из редактора товара.</summary>
        public string Seller { get; set; }
        /// <summary>Цена единицы товара в золотых монетах.</summary>
        public decimal Price { get; set; }
        /// <summary>Количество доступных единиц товара на складе.</summary>
        public int Stock { get; set; }
        /// <summary>Количество единиц товара в позиции.</summary>
        public int Quantity { get; set; }
        /// <summary>Целый процент скидки; допустимость проверяет бизнес-логика.</summary>
        public int Percent { get; set; }
    }
}
