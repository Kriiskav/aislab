using System;

namespace Model
{
    /// <summary>Учебная стратегия выплаты с комиссией 1,5% по условию работы.</summary>
    public class Gazprombank : IBankService
    {
        /// <summary>Название банковского сервиса.</summary>
        public string Name
        {
            get
            {
                return "Газпромбанк";
            }
        }

        /// <summary>Удерживает 1,5% от зарплаты и округляет выплату до копеек.</summary>
        /// <param name = "baseSalary">Месячная зарплата до комиссии.</param>
        /// <returns>Сумма выплаты после комиссии.</returns>
        public double CalculateSalary(double baseSalary)
        {
            decimal salary = (decimal)SalaryRules.Check(baseSalary);
            return (double)Math.Round(salary * 0.985m, 2, MidpointRounding.AwayFromZero);
        }
    }
}
