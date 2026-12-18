namespace Model
{
    /// <summary>Определяет способ расчёта выплаты сотруднику.</summary>
    public interface IBankService
    {
        /// <summary>Название банковского сервиса.</summary>
        string Name { get; }

        /// <summary>Рассчитывает выплату после удержания комиссии.</summary>
        /// <param name = "baseSalary">Неотрицательная месячная зарплата до комиссии.</param>
        /// <returns>Выплата с округлением до копеек.</returns>
        double CalculateSalary(double baseSalary);
    }
}
