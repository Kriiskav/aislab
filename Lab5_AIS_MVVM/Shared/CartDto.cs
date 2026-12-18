using System;

namespace Shared
{
    /// <summary>Данные CartDto для отображения без связи с ORM.</summary>
    public class CartDto : NotifyDto
    {
        private int id;
        /// <summary>Постоянный ключ записи; ноль используется для создания новой записи.</summary>
        public int Id
        {
            get
            {
                return id;
            }

            set
            {
                if (id == value)
                {
                    return;
                }

                id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        private int productId;
        /// <summary>Ключ товара, к которому относится позиция корзины.</summary>
        public int ProductId
        {
            get
            {
                return productId;
            }

            set
            {
                if (productId == value)
                {
                    return;
                }

                productId = value;
                OnPropertyChanged(nameof(ProductId));
            }
        }

        private string name;
        /// <summary>Название товара либо имя покупателя, введённое пользователем.</summary>
        public string Name
        {
            get
            {
                return name;
            }

            set
            {
                if (name == value)
                {
                    return;
                }

                name = value;
                OnPropertyChanged(nameof(Name));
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
    }
}
