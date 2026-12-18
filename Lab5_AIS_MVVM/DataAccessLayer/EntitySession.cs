namespace DataAccessLayer
{
    /// <summary>Содержит общий контекст репозиториев; сроком жизни управляет EntityUnitOfWork.</summary>
    public class EntitySession
    {
        /// <summary>Контекст текущего экземпляра Unit of Work.</summary>
        public ShopContext Context { get; private set; }

        /// <summary>Создаёт сессию на заданном контексте.</summary>
        /// <param name="context">Контекст для совместной транзакции.</param>
        public EntitySession(ShopContext context)
        {
            Context = context;
        }
    }
}
