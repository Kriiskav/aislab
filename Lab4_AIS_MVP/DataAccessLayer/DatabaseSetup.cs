using System;
using System.Data.Entity;
using System.Configuration;

namespace DataAccessLayer
{
    /// <summary>Читает подключение и создаёт только отсутствующую базу; не отключает и не удаляет базы.</summary>
    public static class DatabaseSetup
    {
        /// <summary>Возвращает строку MarketplaceDb из настроек запускаемого приложения.</summary>
        /// <returns>Строка подключения к SQL Server.</returns>
        /// <exception cref="InvalidOperationException">Настройка не задана.</exception>
        public static string GetConnectionString()
        {
            var setting = ConfigurationManager.ConnectionStrings["MarketplaceDb"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                throw new InvalidOperationException("Не задана строка MarketplaceDb в App.config.");
            return setting.ConnectionString;
        }

        /// <summary>Создаёт таблицы в новой базе. Существующую схему не изменяет автоматически.</summary>
        /// <param name="connectionString">Подключение к базе текущей лабораторной.</param>
        public static void Initialize(string connectionString)
        {
            Database.SetInitializer(new ShopInitializer());
            using (var context = new ShopContext(connectionString))
                context.Database.Initialize(false);
        }
    }
}
