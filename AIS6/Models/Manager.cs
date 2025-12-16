using AIS6.Services;

namespace AIS6.Models
{
    /// <summary>
    /// Класс Менеджер с коэффициентом зарплаты 1.5
    /// </summary>
    public class Manager : Employee
    {
        /// <summary>
        /// Коэффициент зарплаты менеджера
        /// </summary>
        private const double SalaryCoefficient = 1.5;

        /// <summary>
        /// Конструктор менеджера
        /// </summary>
        /// <param name="name">Имя менеджера</param>
        /// <param name="baseSalary">Базовая зарплата</param>
        /// <param name="bankService">Банковский сервис</param>
        public Manager(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <summary>
        /// Расчет зарплаты менеджера с применением коэффициента 1.5
        /// </summary>
        /// <returns>Базовая зарплата * 1.5</returns>
        public override double CalculateSalary()
        {
            return BaseSalary * SalaryCoefficient;
        }
    }
}
