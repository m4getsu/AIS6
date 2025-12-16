using AIS6.Services;

namespace AIS6.Models
{
    /// <summary>
    /// Класс Ученый с коэффициентом зарплаты 1.3
    /// </summary>
    public class Scientist : Employee
    {
        /// <summary>
        /// Коэффициент зарплаты ученого
        /// </summary>
        private const double SalaryCoefficient = 1.3;

        /// <summary>
        /// Конструктор ученого
        /// </summary>
        /// <param name="name">Имя ученого</param>
        /// <param name="baseSalary">Базовая зарплата</param>
        /// <param name="bankService">Банковский сервис</param>
        public Scientist(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <summary>
        /// Расчет зарплаты ученого с применением коэффициента 1.3
        /// </summary>
        /// <returns>Базовая зарплата * 1.3</returns>
        public override double CalculateSalary()
        {
            return BaseSalary * SalaryCoefficient;
        }
    }
}
