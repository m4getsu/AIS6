using AIS6.Services;

namespace AIS6.Models
{
    /// <summary>
    /// Класс Инженер с коэффициентом зарплаты 1.2
    /// </summary>
    public class Engineer : Employee
    {
        /// <summary>
        /// Коэффициент зарплаты инженера
        /// </summary>
        private const double SalaryCoefficient = 1.2;

        /// <summary>
        /// Конструктор инженера
        /// </summary>
        /// <param name="name">Имя инженера</param>
        /// <param name="baseSalary">Базовая зарплата</param>
        /// <param name="bankService">Банковский сервис</param>
        public Engineer(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <summary>
        /// Расчет зарплаты инженера с применением коэффициента 1.2
        /// </summary>
        /// <returns>Базовая зарплата * 1.2</returns>
        public override double CalculateSalary()
        {
            return BaseSalary * SalaryCoefficient;
        }
    }
}
