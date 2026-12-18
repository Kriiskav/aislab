namespace BusinessLogic
{
    /// <summary>Строка просмотра корзины с актуальной ценой, не отдельная таблица базы.</summary>
    public class CartRow
    {
        /// <summary>Ключ позиции корзины.</summary>
        public int Id { get; set; }
        /// <summary>Ключ товара каталога.</summary>
        public int ProductId { get; set; }
        /// <summary>Текущее название товара.</summary>
        public string Name { get; set; }
        /// <summary>Заказанное количество.</summary>
        public int Quantity { get; set; }
        /// <summary>Текущая цена единицы; окончательная цена определяется при оформлении.</summary>
        public decimal UnitPrice { get; set; }

        /// <summary>Стоимость данной позиции по текущей цене.</summary>
        public decimal Total
        {
            get
            {
                return Quantity * UnitPrice;
            }
        }
    }
}
