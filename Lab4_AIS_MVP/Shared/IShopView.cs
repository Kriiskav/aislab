using System;

namespace Shared
{
    /// <summary>Контракт пассивного представления; не зависит от бизнес-логики или базы.</summary>
    public interface IShopView
    {
        /// <summary>Сообщает Presenter о пользовательском действии.</summary>
        event EventHandler<ShopRequest> CommandRequested;
        /// <summary>Отображает полученный снимок без изменения модели.</summary>
        /// <param name="state">Снимок DTO для текущего покупателя.</param>
        void Render(ShopState state);
        /// <summary>Отображает результат операции либо ошибку.</summary>
        /// <param name="message">Понятное пользователю сообщение.</param>
        void ShowMessage(string message);
    }
}
