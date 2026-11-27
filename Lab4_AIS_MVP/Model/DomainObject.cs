namespace Model
{
    /// <summary>Базовый объект базы с постоянным целочисленным ключом; не задаёт бизнес-правила наследников.</summary>
    public abstract class DomainObject : IDomainObject
    {
        /// <summary>Постоянный ключ записи; ноль означает новый объект.</summary>
        public int Id { get; set; }
    }
}
