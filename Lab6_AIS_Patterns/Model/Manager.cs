namespace Model
{
    /// <summary>Сотрудник в должности «Менеджер».</summary>
    public class Manager : Employee
    {
        /// <summary>Создаёт сотрудника указанной должности.</summary>
        /// <param name = "name">Имя сотрудника.</param>
        /// <param name = "baseSalary">Зарплата до комиссии.</param>
        /// <param name = "bankService">Стратегия выплаты.</param>
        public Manager(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {
        }

        /// <summary>Возвращает название должности.</summary>
        /// <returns>Название должности сотрудника.</returns>
        public override string GetInfo()
        {
            return "Менеджер";
        }
    }
}
