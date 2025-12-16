using AIS6.Models;

namespace AIS6.Decorators
{
    /// <summary>
    /// Декоратор для добавления ученой степени.
    /// Добавляет бонус 20% к зарплате сотрудника.
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Название диссертации
        /// </summary>
        public string DissertationTitle { get; set; }

        /// <summary>
        /// Год защиты
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Область науки
        /// </summary>
        public string ScienceArea { get; set; }

        /// <summary>
        /// Бонус за ученую степень (20%)
        /// </summary>
        private const double BonusCoefficient = 0.20;

        /// <summary>
        /// Конструктор декоратора ученой степени
        /// </summary>
        /// <param name="employee">Оборачиваемый сотрудник</param>
        /// <param name="dissertationTitle">Название диссертации</param>
        /// <param name="year">Год защиты</param>
        /// <param name="scienceArea">Область науки</param>
        public AcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea)
            : base(employee)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }

        /// <summary>
        /// Добавляет бонус 20% к базовой зарплате
        /// </summary>
        public override double CalculateSalary()
        {
            double baseSalary = WrappedEmployee.CalculateSalary();
            return baseSalary * (1 + BonusCoefficient);
        }

        /// <summary>
        /// Расширяет информацию о сотруднике данными об ученой степени
        /// </summary>
        public override string GetInfo()
        {
            return $"{WrappedEmployee.GetInfo()} + Ученая степень ({ScienceArea}, {Year})";
        }
    }
}
