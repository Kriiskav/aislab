using System;

namespace Shared
{
    /// <summary>Данные PurchaseDto для отображения без связи с ORM.</summary>
    public class PurchaseDto
    {
        /// <summary>Общий идентификатор заказа для купленных вместе позиций.</summary>
        public Guid ReceiptId { get; set; }
        /// <summary>Название товара, сохранённое на момент покупки.</summary>
        public string ProductName { get; set; }
        /// <summary>Количество единиц товара в позиции.</summary>
        public int Quantity { get; set; }
        /// <summary>Цена единицы; в истории фиксируется на момент покупки.</summary>
        public decimal UnitPrice { get; set; }
        /// <summary>Сумма позиции: количество, умноженное на цену единицы.</summary>
        public decimal Total { get; set; }
        /// <summary>Местные дата и время оформления покупки.</summary>
        public DateTime PurchasedAt { get; set; }
    }
}
