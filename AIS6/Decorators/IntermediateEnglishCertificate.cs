using AIS6.Models;

namespace AIS6.Decorators
{
    /// <summary>
    /// Декоратор для добавления сертификата английского языка.
    /// Добавляет бонус 10% к зарплате сотрудника.
    /// </summary>
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        /// Название экзамена
        /// </summary>
        public string ExaminationTitle { get; set; }

        /// <summary>
        /// Год получения сертификата
        /// </summary>
        public int YearOfCertificate { get; set; }

        /// <summary>
        /// Бонус за сертификат (10%)
        /// </summary>
        private const double BonusCoefficient = 0.10;

        /// <summary>
        /// Конструктор декоратора сертификата английского
        /// </summary>
        /// <param name="employee">Оборачиваемый сотрудник</param>
        /// <param name="examinationTitle">Название экзамена</param>
        /// <param name="yearOfCertificate">Год получения сертификата</param>
        public IntermediateEnglishCertificate(Employee employee, string examinationTitle, int yearOfCertificate)
            : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfCertificate = yearOfCertificate;
        }

        /// <summary>
        /// Добавляет бонус 10% к базовой зарплате
        /// </summary>
        public override double CalculateSalary()
        {
            double baseSalary = WrappedEmployee.CalculateSalary();
            return baseSalary * (1 + BonusCoefficient);
        }

        /// <summary>
        /// Расширяет информацию о сотруднике данными о сертификате
        /// </summary>
        public override string GetInfo()
        {
            return $"{WrappedEmployee.GetInfo()} + Сертификат английского ({ExaminationTitle}, {YearOfCertificate})";
        }
    }
}
