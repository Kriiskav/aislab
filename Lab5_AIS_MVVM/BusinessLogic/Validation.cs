using System;
using System.Globalization;

namespace BusinessLogic
{
    /// <summary>Общие проверки значений, поступающих от представления.</summary>
    public static class Validation
    {
        /// <summary>Удаляет пробелы по краям и проверяет обязательный текст.</summary>
        /// <param name="value">Введённый текст.</param>
        /// <param name="field">Название поля для сообщения об ошибке.</param>
        /// <param name="maxLength">Допустимое число символов.</param>
        /// <returns>Проверенный текст.</returns>
        /// <exception cref="ArgumentException">Значение пустое или слишком длинное.</exception>
        public static string Text(string value, string field, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Заполните поле: " + field + ".");
            value = value.Trim();
            if (value.Length > maxLength)
                throw new ArgumentException(field + ": слишком длинное значение.");
            return value;
        }

        /// <summary>Читает цену с точкой или запятой, без разделителей тысяч и экспоненты.</summary>
        /// <param name="text">Введённая строка.</param>
        /// <returns>Цена с точностью до двух десятичных знаков.</returns>
        /// <exception cref="ArgumentException">Формат или диапазон цены неверен.</exception>
        public static decimal ReadPrice(string text)
        {
            decimal value;
            if (text == null || !decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value))
                throw new ArgumentException("Введите цену, например 12,50 или 12.50.");
            return Price(value);
        }

        /// <summary>Проверяет диапазон денежного значения и округляет его.</summary>
        /// <param name="value">Цена товара.</param>
        /// <returns>Неотрицательная цена, подходящая для decimal(18,2) в БД.</returns>
        /// <exception cref="ArgumentException">Цена вне допустимого диапазона.</exception>
        public static decimal Price(decimal value)
        {
            if (value < 0 || value > 9999999999999999.99m)
                throw new ArgumentException("Недопустимая цена.");
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }
}
