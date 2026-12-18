using System;

namespace ViewModels
{
    /// <summary>Предоставляет окну корзины общие данные и команды текущего магазина.</summary>
    public class CartViewModel : ViewModel
    {
        /// <summary>Магазин с корзиной выбранного покупателя и командами покупки.</summary>
        public ShopViewModel Shop { get; }

        /// <summary>Получает действующий магазин без создания второй корзины и соединения.</summary>
        /// <param name="shop">Модель представления уже открытого магазина.</param>
        public CartViewModel(ShopViewModel shop)
        {
            if (shop == null)
            {
                throw new ArgumentNullException(nameof(shop));
            }

            Shop = shop;
        }
    }
}
