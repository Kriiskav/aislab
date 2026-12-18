namespace BusinessLogic
{
    /// <summary>Передаёт представлению набор независимых служб магазина.</summary>
    public class ShopServices
    {
        /// <summary>Операции каталога и скидок.</summary>
        public Logic Products { get; private set; }
        /// <summary>Операции покупателей.</summary>
        public UserLogic Users { get; private set; }
        /// <summary>Корзина и оформление покупки.</summary>
        public CartLogic Cart { get; private set; }
        /// <summary>Просмотр истории.</summary>
        public HistoryLogic History { get; private set; }
        /// <summary>Объединяет готовые службы без создания репозиториев.</summary>
        /// <param name="products">Служба каталога.</param>
        /// <param name="users">Служба покупателей.</param>
        /// <param name="cart">Служба корзины.</param>
        /// <param name="history">Служба истории.</param>
        public ShopServices(Logic products, UserLogic users, CartLogic cart, HistoryLogic history)
        { Products = products; Users = users; Cart = cart; History = history; }
    }
}
