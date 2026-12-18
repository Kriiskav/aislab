using System;

namespace Model
{
    /// <summary>Общий контракт сотрудника с изменяемой стратегией выплаты.</summary>
    public abstract class Employee
    {
        private string name;
        private double baseSalary;
        private IBankService bankService;
        /// <summary>Позволяет декоратору делегировать состояние вложенному сотруднику.</summary>
        protected Employee()
        {
        }

        /// <summary>Создаёт сотрудника с проверенными исходными данными.</summary>
        /// <param name = "name">Непустое имя сотрудника.</param>
        /// <param name = "baseSalary">Зарплата до удержания комиссии.</param>
        /// <param name = "bankService">Выбранная банковская стратегия.</param>
        protected Employee(string name, double baseSalary, IBankService bankService)
        {
            this.name = CheckName(name);
            this.baseSalary = SalaryRules.Check(baseSalary);
            this.bankService = bankService ?? throw new ArgumentNullException(nameof(bankService));
        }

        /// <summary>Имя сотрудника.</summary>
        public virtual string Name
        {
            get
            {
                return name;
            }

            set
            {
                name = CheckName(value);
            }
        }

        /// <summary>Месячная зарплата до удержания банковской комиссии.</summary>
        public virtual double BaseSalary
        {
            get
            {
                return baseSalary;
            }

            set
            {
                baseSalary = SalaryRules.Check(value);
            }
        }

        /// <summary>Стратегия выплаты, которую можно заменить у существующего сотрудника.</summary>
        public virtual IBankService BankService
        {
            get
            {
                return bankService;
            }

            set
            {
                bankService = value ?? throw new ArgumentNullException(nameof(value));
            }
        }

        /// <summary>Возвращает должность и добавленные характеристики сотрудника.</summary>
        /// <returns>Строка для отображения информации о сотруднике.</returns>
        public abstract string GetInfo();
        /// <summary>Применяет текущую банковскую стратегию к зарплате сотрудника.</summary>
        /// <returns>Сумма выплаты после комиссии.</returns>
        public virtual double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }

        private static string CheckName(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > 100)
            {
                throw new ArgumentException("Введите имя сотрудника длиной от 1 до 100 символов.");
            }

            return value.Trim();
        }
    }
}
