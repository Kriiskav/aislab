using System;

namespace Model
{
    /// <summary>Добавляет сведения об английском Intermediate и подтверждающем сертификате.</summary>
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>Название подтверждающего сертификата.</summary>
        public string ExaminationTitle { get; }
        /// <summary>Дата выдачи сертификата.</summary>
        public DateTime CertificateDate { get; }

        /// <summary>Добавляет сертификат уже существующему сотруднику.</summary>
        /// <param name = "employee">Сотрудник или цепочка ранее добавленных характеристик.</param>
        /// <param name = "examinationTitle">Название сертификата.</param>
        /// <param name = "certificateDate">Дата выдачи, не позднее сегодняшней.</param>
        public IntermediateEnglishCertificate(Employee employee, string examinationTitle, DateTime certificateDate) : base(employee)
        {
            ExaminationTitle = CheckText(examinationTitle, "Название сертификата");
            if (certificateDate.Date > DateTime.Today)
            {
                throw new ArgumentException("Дата сертификата не может быть в будущем.");
            }

            CertificateDate = certificateDate.Date;
        }

        /// <summary>Дополняет прежнюю информацию сведениями об английском.</summary>
        /// <returns>Должность, прежние характеристики и сертификат.</returns>
        public override string GetInfo()
        {
            return base.GetInfo() + Environment.NewLine + "Английский: Intermediate; сертификат: " + ExaminationTitle + "; дата: " + CertificateDate.ToString("dd.MM.yyyy");
        }
    }
}
