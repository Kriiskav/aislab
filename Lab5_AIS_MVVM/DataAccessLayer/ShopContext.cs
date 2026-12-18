using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    /// <summary>Описывает таблицы и ограничения магазина для Entity Framework.</summary>
    public class ShopContext : DbContext
    {
        /// <summary>Открывает контекст по строке подключения SQL Server.</summary>
        /// <param name="connectionString">Подключение к отдельной базе данной лабораторной.</param>
        public ShopContext(string connectionString) : base(connectionString)
        {
        }

        /// <summary>Таблица товаров.</summary>
        public DbSet<Product> Products { get; set; }
        /// <summary>Таблица покупателей.</summary>
        public DbSet<User> Users { get; set; }
        /// <summary>Таблица позиций корзины.</summary>
        public DbSet<CartItem> CartItems { get; set; }
        /// <summary>Таблица оплаченных позиций заказа.</summary>
        public DbSet<Purchase> Purchases { get; set; }

        /// <summary>Устанавливает имена таблиц, точность цен и связи сущностей.</summary>
        /// <param name="builder">Построитель модели Entity Framework.</param>
        protected override void OnModelCreating(DbModelBuilder builder)
        {
            builder.Ignore<DomainObject>();
            builder.Entity<Product>().ToTable("Products");
            builder.Entity<User>().ToTable("Users");
            builder.Entity<CartItem>().ToTable("CartItems");
            builder.Entity<Purchase>().ToTable("Purchases");
            builder.Entity<Product>().Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Entity<Product>().Property(p => p.Type).IsRequired().HasMaxLength(100);
            builder.Entity<Product>().Property(p => p.SellerGnome).IsRequired().HasMaxLength(100);
            builder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
            builder.Entity<User>().Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Entity<Purchase>().Property(p => p.ProductName).IsRequired().HasMaxLength(200);
            builder.Entity<Purchase>().Property(p => p.UnitPrice).HasPrecision(18, 2);
            builder.Entity<CartItem>().HasRequired(p => p.User).WithMany().HasForeignKey(p => p.UserId).WillCascadeOnDelete(false);
            builder.Entity<CartItem>().HasRequired(p => p.Product).WithMany().HasForeignKey(p => p.ProductId).WillCascadeOnDelete(false);
            builder.Entity<Purchase>().HasRequired(p => p.User).WithMany().HasForeignKey(p => p.UserId).WillCascadeOnDelete(false);
        }
    }
}
