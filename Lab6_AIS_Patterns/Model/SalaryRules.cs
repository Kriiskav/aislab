using System;

namespace Model
{
    /// <summary>Проверяет допустимость зарплаты учебного приложения.</summary>
    public static class SalaryRules
    {
        /// <summary>Проверяет сумму и округляет её до копеек.</summary>
        /// <param name = "value">Зарплата от нуля до миллиарда рублей.</param>
        /// <returns>Зарплата с двумя десятичными знаками.</returns>
        /// <exception cref = "ArgumentException">Значение вне диапазона или не является конечным числом.</exception>
        public static double Check(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0 || value > 1000000000)
            {
                throw new ArgumentException("Зарплата должна быть от 0 до 1 000 000 000.");
            }

            return (double)Math.Round((decimal)value, 2, MidpointRounding.AwayFromZero);
        }
    }
}
