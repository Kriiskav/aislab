using System;
using Shared;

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
        event EventHandler<ShopStateEventArgs> Changed;
        /// <summary>Получает актуальные данные и публикует снимок для представления.</summary>
        void Refresh();
        /// <summary>Выполняет команду и публикует один итоговый снимок.</summary>
        /// <param name="request">Команда с данными пользователя.</param>
        void Execute(ShopRequest request);
    }
}
