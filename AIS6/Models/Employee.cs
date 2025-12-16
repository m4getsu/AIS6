using AIS6.Services;

namespace AIS6.Models
{
    /// <summary>
    /// Базовый абстрактный класс для всех сотрудников.
    /// Реализует правильную архитектуру с разделением ответственности:
    /// - CalculateSalary() - вычисляет базовую зарплату с учетом должности
    /// - GetNetSalary() - итоговая зарплата после комиссии банка
    /// </summary>
    public abstract class Employee
    {
        /// <summary>
        /// Имя сотрудника
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Базовая зарплата (до применения коэффициента должности)
        /// </summary>
        public double BaseSalary { get; set; }

        /// <summary>
        /// Банковский сервис для обработки выплат (паттерн Strategy)
        /// </summary>
        public IBankService BankService { get; set; }

        /// <summary>
        /// Конструктор базового класса Employee
        /// </summary>
        /// <param name="name">Имя сотрудника</param>
        /// <param name="baseSalary">Базовая зарплата</param>
        /// <param name="bankService">Банковский сервис</param>
        protected Employee(string name, double baseSalary, IBankService bankService)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
        }

        /// <summary>
        /// Абстрактный метод для расчета базовой зарплаты с учетом коэффициента должности.
        /// Каждый подкласс реализует свой коэффициент.
        /// </summary>
        /// <returns>Зарплата с учетом должности (без декораторов и комиссий)</returns>
        public abstract double CalculateSalary();

        /// <summary>
        /// Вычисляет итоговую зарплату после комиссии банка.
        /// Это правильная реализация паттерна Strategy:
        /// 1. CalculateSalary() дает базовую зарплату с бонусами
        /// 2. BankService обрабатывает выплату и вычитает комиссию
        /// </summary>
        /// <returns>Итоговая зарплата после комиссии банка</returns>
        public virtual double GetNetSalary()
        {
            double grossSalary = CalculateSalary();
            return BankService.ProcessPayment(grossSalary);
        }

        /// <summary>
        /// Возвращает информацию о сотруднике
        /// </summary>
        /// <returns>Строка с информацией о сотруднике</returns>
        public virtual string GetInfo()
        {
            return $"{GetType().Name}: {Name}";
        }

        /// <summary>
        /// Переопределение ToString для отображения в ListBox
        /// </summary>
        public override string ToString()
        {
            return GetInfo();
        }
    }
}
