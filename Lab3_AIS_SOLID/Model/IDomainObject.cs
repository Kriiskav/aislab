namespace Model
{
    /// <summary>Объект, который хранится в базе с целочисленным ключом.</summary>
    public interface IDomainObject
    {
        /// <summary>Постоянный ключ объекта; ноль означает ещё не сохранённый объект.</summary>
        int Id { get; set; }
    }
}
