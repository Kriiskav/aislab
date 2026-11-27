using System;
namespace BusinessLogic
{
    /// <summary>Фасад модели магазина: предоставляет специализированные контракты и общее событие изменений.</summary>
    public interface IShopModel
    {
        /// <summary>Операции каталога.</summary>
        IProductLogic Products { get; }
        /// <summary>Операции покупателей.</summary>
        IUserLogic Users { get; }
        /// <summary>Операции корзины.</summary>
        ICartLogic Cart { get; }
        /// <summary>Просмотр истории.</summary>
        IHistoryLogic History { get; }
        /// <summary>Уведомляет Presenter после успешного изменения модели.</summary>
        event EventHandler Changed;
    }
}
