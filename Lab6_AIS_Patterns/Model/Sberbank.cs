using System;

namespace Model
{
    /// <summary>Учебная стратегия выплаты с комиссией 1% по условию работы.</summary>
    public class Sberbank : IBankService
    {
        /// <summary>Название банковского сервиса.</summary>
        public string Name
        {
            get
            {
                return "Сбербанк";
            }
        }

        /// <summary>Удерживает 1% от зарплаты и округляет выплату до копеек.</summary>
        /// <param name = "baseSalary">Месячная зарплата до комиссии.</param>
        /// <returns>Сумма выплаты после комиссии.</returns>
        public double CalculateSalary(double baseSalary)
        {
            decimal salary = (decimal)SalaryRules.Check(baseSalary);
            return (double)Math.Round(salary * 0.99m, 2, MidpointRounding.AwayFromZero);
        }
    }
}
