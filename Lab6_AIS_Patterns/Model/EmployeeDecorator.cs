using System;

namespace Model
{
    /// <summary>Оборачивает сотрудника, сохраняя его состояние и поведение.</summary>
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>Сотрудник или предыдущий декоратор в цепочке.</summary>
        protected Employee Employee { get; }

        /// <summary>Получает существующего сотрудника без копирования его данных.</summary>
        /// <param name = "employee">Оборачиваемый сотрудник.</param>
        protected EmployeeDecorator(Employee employee)
        {
            Employee = employee ?? throw new ArgumentNullException(nameof(employee));
        }

        /// <summary>Имя исходного сотрудника, доступное через любой декоратор.</summary>
        public override string Name
        {
            get
            {
                return Employee.Name;
            }

            set
            {
                Employee.Name = value;
            }
        }

        /// <summary>Зарплата исходного сотрудника без отдельной копии в декораторе.</summary>
        public override double BaseSalary
        {
            get
            {
                return Employee.BaseSalary;
            }

            set
            {
                Employee.BaseSalary = value;
            }
        }

        /// <summary>Общая банковская стратегия всей цепочки декораторов.</summary>
        public override IBankService BankService
        {
            get
            {
                return Employee.BankService;
            }

            set
            {
                Employee.BankService = value;
            }
        }

        /// <summary>Сохраняет расчёт выплаты обёрнутого сотрудника.</summary>
        /// <returns>Выплата по текущей стратегии исходного сотрудника.</returns>
        public override double CalculateSalary()
        {
            return Employee.CalculateSalary();
        }

        /// <summary>Передаёт получение информации обёрнутому сотруднику.</summary>
        /// <returns>Должность и ранее добавленные характеристики.</returns>
        public override string GetInfo()
        {
            return Employee.GetInfo();
        }

        /// <summary>Проверяет обязательное описание характеристики.</summary>
        /// <param name = "value">Введённый текст.</param>
        /// <param name = "field">Название проверяемого поля.</param>
        /// <returns>Текст без пробелов по краям.</returns>
        protected static string CheckText(string value, string field)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > 200)
            {
                throw new ArgumentException(field + ": введите от 1 до 200 символов.");
            }

            return value.Trim();
        }
    }
}
