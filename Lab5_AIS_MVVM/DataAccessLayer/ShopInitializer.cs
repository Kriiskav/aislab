using System.Data.Entity;

namespace DataAccessLayer
{
    /// <summary>Создаёт новую схему и её ограничения, не изменяя существующие базы.</summary>
    public class ShopInitializer : CreateDatabaseIfNotExists<ShopContext>
    {
        /// <summary>Добавляет уникальность имён, позиций корзины и проверки числовых диапазонов.</summary>
        /// <param name="context">Контекст только что созданной базы.</param>
        protected override void Seed(ShopContext context)
        {
            context.Database.ExecuteSqlCommand(@"
                CREATE UNIQUE INDEX UX_Product_Name ON Products(Name);
                CREATE UNIQUE INDEX UX_User_Name ON Users(Name);
                CREATE UNIQUE INDEX UX_Cart_User_Product ON CartItems(UserId, ProductId);
                ALTER TABLE Products ADD CONSTRAINT CK_Product_Values CHECK (Price >= 0 AND Stock >= 0);
                ALTER TABLE CartItems ADD CONSTRAINT CK_Cart_Quantity CHECK (Quantity > 0);
                ALTER TABLE Purchases ADD CONSTRAINT CK_Purchase_Values CHECK (Quantity > 0 AND UnitPrice >= 0);");
        }
    }
}
