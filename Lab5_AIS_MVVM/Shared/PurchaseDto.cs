using System;

namespace Shared
{
    /// <summary>Данные PurchaseDto для отображения без связи с ORM.</summary>
    public class PurchaseDto : NotifyDto
    {
        private Guid receiptId;
        /// <summary>Общий идентификатор заказа для купленных вместе позиций.</summary>
        public Guid ReceiptId
        {
            get
            {
                return receiptId;
            }

            set
            {
                if (receiptId == value)
                {
                    return;
                }

                receiptId = value;
                OnPropertyChanged(nameof(ReceiptId));
            }
        }

        private string productName;
        /// <summary>Название товара, сохранённое на момент покупки.</summary>
        public string ProductName
        {
            get
            {
                return productName;
            }

            set
            {
                if (productName == value)
                {
                    return;
                }

                productName = value;
                OnPropertyChanged(nameof(ProductName));
            }
        }

        private int quantity;
        /// <summary>Количество единиц товара в позиции.</summary>
        public int Quantity
        {
            get
            {
                return quantity;
            }

            set
            {
                if (quantity == value)
                {
                    return;
                }

                quantity = value;
                OnPropertyChanged(nameof(Quantity));
            }
        }

        private decimal unitPrice;
        /// <summary>Цена единицы; в истории фиксируется на момент покупки.</summary>
        public decimal UnitPrice
        {
            get
            {
                return unitPrice;
            }

            set
            {
                if (unitPrice == value)
                {
                    return;
                }

                unitPrice = value;
                OnPropertyChanged(nameof(UnitPrice));
            }
        }

        private decimal total;
        /// <summary>Сумма позиции: количество, умноженное на цену единицы.</summary>
        public decimal Total
        {
            get
            {
                return total;
            }

            set
            {
                if (total == value)
                {
                    return;
                }

                total = value;
                OnPropertyChanged(nameof(Total));
            }
        }

        private DateTime purchasedAt;
        /// <summary>Местные дата и время оформления покупки.</summary>
        public DateTime PurchasedAt
        {
            get
            {
                return purchasedAt;
            }

            set
            {
                if (purchasedAt == value)
                {
                    return;
                }

                purchasedAt = value;
                OnPropertyChanged(nameof(PurchasedAt));
            }
        }
    }
}
