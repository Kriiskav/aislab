using System;
namespace Model
{
    /// <summary>Неизменяемая через интерфейс запись об оплаченной позиции заказа.</summary>
    public class Purchase : IDomainObject
    {
        /// <summary>Идентификатор записи покупки.</summary>
        public int Id { get; set; }

        /// <summary>Общий номер для позиций одного оформленного заказа.</summary>
        public Guid ReceiptId { get; set; }

        /// <summary>Идентификатор покупателя.</summary>
        public int UserId { get; set; }

        /// <summary>Исходный идентификатор товара; история сохраняется после удаления товара.</summary>
        public int ProductId { get; set; }

        /// <summary>Название товара на момент оформления.</summary>
        public string ProductName { get; set; }

        /// <summary>Цена единицы на момент оформления; последующие скидки её не меняют.</summary>
        public decimal UnitPrice { get; set; }

        /// <summary>Купленное количество товара.</summary>
        public int Quantity { get; set; }

        /// <summary>Местные дата и время оформления заказа.</summary>
        public DateTime PurchasedAt { get; set; }
        /// <summary>Связанный покупатель; используется EF для ограничения внешнего ключа.</summary>
        public User User { get; set; }
    }
}

