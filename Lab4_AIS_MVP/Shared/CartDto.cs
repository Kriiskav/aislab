using System;

namespace Shared
{
    /// <summary>Данные CartDto для отображения без связи с ORM.</summary>
    public class CartDto
    {
        /// <summary>Постоянный ключ записи; ноль используется для создания новой записи.</summary>
        public int Id { get; set; }
        /// <summary>Ключ товара, к которому относится позиция корзины.</summary>
        public int ProductId { get; set; }
        /// <summary>Название товара либо имя покупателя, введённое пользователем.</summary>
        public string Name { get; set; }
        /// <summary>Количество единиц товара в позиции.</summary>
        public int Quantity { get; set; }
        /// <summary>Цена единицы; в истории фиксируется на момент покупки.</summary>
        public decimal UnitPrice { get; set; }
        /// <summary>Сумма позиции: количество, умноженное на цену единицы.</summary>
        public decimal Total { get; set; }
    }
}
