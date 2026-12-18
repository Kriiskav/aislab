using System;

namespace Shared
{
    /// <summary>Передаёт готовые данные обновления от модели к Presenter.</summary>
    public class ShopStateEventArgs : EventArgs
    {
        /// <summary>Снимок данных для немедленного отображения.</summary>
        public ShopState State { get; private set; }

        /// <summary>Создаёт уведомление с данными, без повторного запроса модели.</summary>
        /// <param name = "state">Готовый снимок DTO.</param>
        public ShopStateEventArgs(ShopState state)
        {
            State = state;
        }
    }
}
