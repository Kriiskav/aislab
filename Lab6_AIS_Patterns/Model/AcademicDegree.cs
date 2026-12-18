using System;

namespace Model
{
    /// <summary>Добавляет учёную степень к существующему сотруднику.</summary>
    public class AcademicDegree : EmployeeDecorator
    {
        /// <summary>Область науки.</summary>
        public string ScienceArea { get; }
        /// <summary>Тема диссертации.</summary>
        public string DissertationTitle { get; }
        /// <summary>Год защиты диссертации.</summary>
        public int Year { get; }

        /// <summary>Добавляет сведения о степени без изменения должности и стратегии выплаты.</summary>
        /// <param name = "employee">Сотрудник или цепочка ранее добавленных характеристик.</param>
        /// <param name = "scienceArea">Область науки.</param>
        /// <param name = "dissertationTitle">Тема диссертации.</param>
        /// <param name = "year">Год защиты от 1900 до текущего года.</param>
        public AcademicDegree(Employee employee, string scienceArea, string dissertationTitle, int year) : base(employee)
        {
            ScienceArea = CheckText(scienceArea, "Область науки");
            DissertationTitle = CheckText(dissertationTitle, "Тема диссертации");
            if (year < 1900 || year > DateTime.Today.Year)
            {
                throw new ArgumentException("Год защиты должен быть от 1900 до текущего года.");
            }

            Year = year;
        }

        /// <summary>Дополняет прежнюю информацию сведениями об учёной степени.</summary>
        /// <returns>Должность, прежние характеристики и описание степени.</returns>
        public override string GetInfo()
        {
            return base.GetInfo() + Environment.NewLine + "Учёная степень; область: " + ScienceArea + "; диссертация: " + DissertationTitle + "; год защиты: " + Year;
        }
    }
}
