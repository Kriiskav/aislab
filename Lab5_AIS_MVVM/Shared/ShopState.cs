using System.Collections.Generic;

namespace Shared
{
    /// <summary>Снимок данных для отображения; не содержит доменные объекты и соединения.</summary>
    public class ShopState
    {
        /// <summary>Текущий покупатель или ноль при отсутствии выбора.</summary>
        public int UserId { get; set; }
        /// <summary>Каталог.</summary>
        public List<ProductDto> Products { get; set; } = new List<ProductDto>();
        /// <summary>Покупатели.</summary>
        public List<UserDto> Users { get; set; } = new List<UserDto>();
        /// <summary>Корзина выбранного покупателя.</summary>
        public List<CartDto> Cart { get; set; } = new List<CartDto>();
        /// <summary>История выбранного покупателя.</summary>
        public List<PurchaseDto> History { get; set; } = new List<PurchaseDto>();
    }
}
