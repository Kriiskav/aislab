namespace Model
{
    /// <summary>Сотрудник в должности «Учёный».</summary>
    public class Scientist : Employee
    {
        /// <summary>Создаёт сотрудника указанной должности.</summary>
        /// <param name = "name">Имя сотрудника.</param>
        /// <param name = "baseSalary">Зарплата до комиссии.</param>
        /// <param name = "bankService">Стратегия выплаты.</param>
        public Scientist(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {
        }

        /// <summary>Возвращает название должности.</summary>
        /// <returns>Название должности сотрудника.</returns>
        public override string GetInfo()
        {
            return "Учёный";
        }
    }
}
