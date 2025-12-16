using AIS6.Models;

namespace AIS6.Decorators
{
    /// <summary>
    /// Абстрактный базовый декоратор для Employee.
    /// Паттерн Decorator позволяет динамически добавлять новые обязанности объектам.
    /// В нашем случае - добавляем бонусы к зарплате (ученая степень, сертификаты).
    ///
    /// ВАЖНО: Декоратор модифицирует CalculateSalary(), а не GetNetSalary()!
    /// Это правильная архитектура, где:
    /// 1. Базовый сотрудник вычисляет зарплату по должности
    /// 2. Декораторы добавляют бонусы
    /// 3. Банк вычитает комиссию в GetNetSalary()
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>
        /// Оборачиваемый сотрудник
        /// </summary>
        public Employee WrappedEmployee { get; set; }

        /// <summary>
        /// Конструктор декоратора
        /// </summary>
        /// <param name="employee">Сотрудник для оборачивания</param>
        protected EmployeeDecorator(Employee employee)
            : base(employee.Name, employee.BaseSalary, employee.BankService)
        {
            WrappedEmployee = employee;
        }

        /// <summary>
        /// Делегирует вызов оборачиваемому сотруднику
        /// </summary>
        public override double CalculateSalary()
        {
            return WrappedEmployee.CalculateSalary();
        }

        /// <summary>
        /// Делегирует вызов оборачиваемому сотруднику
        /// </summary>
        public override string GetInfo()
        {
            return WrappedEmployee.GetInfo();
        }
    }
}
