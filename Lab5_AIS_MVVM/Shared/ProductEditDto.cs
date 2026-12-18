using System;

namespace Shared
{
    /// <summary>Хранит введённые значения товара до проверки и сохранения.</summary>
    public class ProductEditDto : NotifyDto
    {
        private int id;
        /// <summary>Ключ изменяемого товара; ноль для нового товара.</summary>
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

        private string name = "";
        /// <summary>Название товара.</summary>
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

        private string type = "Лечебная травка";
        /// <summary>Выбранная категория товара.</summary>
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

        private string seller = "";
        /// <summary>Имя продавца.</summary>
        public string Seller
        {
            get
            {
                return seller;
            }

            set
            {
                if (seller == value)
                {
                    return;
                }

                seller = value;
                OnPropertyChanged(nameof(Seller));
            }
        }

        private string price = "0";
        /// <summary>Цена в текстовом виде для проверки ввода.</summary>
        public string Price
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

        private string stock = "0";
        /// <summary>Остаток в текстовом виде для проверки ввода.</summary>
        public string Stock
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
