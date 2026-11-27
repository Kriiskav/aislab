namespace Shared
{
    /// <summary>Команды представления, обрабатываемые Presenter.</summary>
    public enum ShopCommand
    {
        /// <summary>Команда Refresh.</summary>
        Refresh,
        /// <summary>Команда SaveProduct.</summary>
        SaveProduct,
        /// <summary>Команда DeleteProduct.</summary>
        DeleteProduct,
        /// <summary>Команда Discount.</summary>
        Discount,
        /// <summary>Команда Group.</summary>
        Group,
        /// <summary>Команда SaveUser.</summary>
        SaveUser,
        /// <summary>Команда DeleteUser.</summary>
        DeleteUser,
        /// <summary>Команда AddToCart.</summary>
        AddToCart,
        /// <summary>Команда ChangeQuantity.</summary>
        ChangeQuantity,
        /// <summary>Команда RemoveCartItem.</summary>
        RemoveCartItem,
        /// <summary>Команда Checkout.</summary>
        Checkout,
        /// <summary>Команда SelectUser.</summary>
        SelectUser
    }
}
