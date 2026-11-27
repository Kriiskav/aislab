namespace BusinessLogic
{
    /// <summary>Передаёт представлению набор независимых служб магазина.</summary>
    public class ShopServices : IShopModel, System.IDisposable
    {
        /// <summary>Операции каталога и скидок.</summary>
        public IProductLogic Products { get; private set; }
        /// <summary>Операции покупателей.</summary>
        public IUserLogic Users { get; private set; }
        /// <summary>Корзина и оформление покупки.</summary>
        public ICartLogic Cart { get; private set; }
        /// <summary>Просмотр истории.</summary>
        public IHistoryLogic History { get; private set; }
        /// <summary>Объединяет готовые службы без создания репозиториев.</summary>
        /// <param name="products">Служба каталога.</param>
        /// <param name="users">Служба покупателей.</param>
        /// <param name="cart">Служба корзины.</param>
        /// <param name="history">Служба истории.</param>
        public ShopServices(IProductLogic products, IUserLogic users, ICartLogic cart, IHistoryLogic history)
        { Products = products; Users = users; Cart = cart; History = history; Products.Changed += ForwardChanged; Users.Changed += ForwardChanged; Cart.Changed += ForwardChanged; }
        /// <summary>Уведомляет о завершённых изменениях любой службы модели.</summary>
        public event System.EventHandler Changed;
        /// <summary>Пересылает уведомление службы подписчикам фасада.</summary>
        /// <param name="sender">Служба-источник.</param>
        /// <param name="e">Параметры события.</param>
        private void ForwardChanged(object sender, System.EventArgs e) { Changed?.Invoke(this, e); }
        /// <summary>Отписывает фасад от служб при завершении приложения.</summary>
        public void Dispose() { Products.Changed -= ForwardChanged; Users.Changed -= ForwardChanged; Cart.Changed -= ForwardChanged; }
    }
}
