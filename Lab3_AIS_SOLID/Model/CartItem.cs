using System;
namespace Model
{
    /// <summary>Позиция корзины определённого покупателя.</summary>
    public class CartItem : IDomainObject
    {
        /// <summary>Идентификатор позиции корзины.</summary>
        public int Id { get; set; }

        /// <summary>Идентификатор владельца корзины.</summary>
        public int UserId { get; set; }

        /// <summary>Идентификатор выбранного товара.</summary>
        public int ProductId { get; set; }

        /// <summary>Число единиц товара в корзине.</summary>
        public int Quantity { get; set; }
        /// <summary>Связанный покупатель; используется EF для ограничения внешнего ключа.</summary>
        public User User { get; set; }
        /// <summary>Связанный товар; загрузка выполняется отдельно по ProductId.</summary>
        public Product Product { get; set; }
    }
}

