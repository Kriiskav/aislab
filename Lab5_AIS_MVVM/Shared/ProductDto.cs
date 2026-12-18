using System;

namespace Shared
{
    /// <summary>Данные ProductDto для отображения без связи с ORM.</summary>
    public class ProductDto : NotifyDto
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

        private string type;
        /// <summary>Категория товара каталога.</summary>
        public string Type
        {
            get
            {
                return type;
            }

            set
            {
                if (type == value)
                {
                    return;
                }

                type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        private string sellerGnome;
        /// <summary>Имя продавца товара.</summary>
        public string SellerGnome
        {
            get
            {
                return sellerGnome;
            }

            set
            {
                if (sellerGnome == value)
                {
                    return;
                }

                sellerGnome = value;
                OnPropertyChanged(nameof(SellerGnome));
            }
        }

        private decimal price;
        /// <summary>Цена единицы товара в золотых монетах.</summary>
        public decimal Price
        {
            get
            {
                return price;
            }

            set
            {
                if (price == value)
                {
                    return;
                }

                price = value;
                OnPropertyChanged(nameof(Price));
            }
        }

        private int stock;
        /// <summary>Количество доступных единиц товара на складе.</summary>
        public int Stock
        {
            get
            {
                return stock;
            }

            set
            {
                if (stock == value)
                {
                    return;
                }

                stock = value;
                OnPropertyChanged(nameof(Stock));
            }
        }
    }
}
