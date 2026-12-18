using System;
using BusinessLogic;

namespace ViewModels
{
    /// <summary>Создаёт модель представления до создания окна.</summary>
    public class ViewModelManager
    {
        private readonly IShopModel model;
        /// <summary>Получает готовый фасад бизнес-логики.</summary>
        /// <param name = "model">Модель магазина, созданная точкой сборки.</param>
        public ViewModelManager(IShopModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            this.model = model;
        }

        /// <summary>Создаёт модель представления магазина без зависимости от окна.</summary>
        /// <returns>Новая модель представления.</returns>
        public ShopViewModel CreateShop()
        {
            return new ShopViewModel(model);
        }

        /// <summary>Создаёт модель представления корзины до создания её окна.</summary>
        /// <param name="shop">Модель представления текущего магазина.</param>
        /// <returns>Модель представления с общей корзиной магазина.</returns>
        public CartViewModel CreateCart(ShopViewModel shop)
        {
            return new CartViewModel(shop);
        }
    }
}
