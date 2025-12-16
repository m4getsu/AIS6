namespace AIS6.Services
{
    /// <summary>
    /// Интерфейс для паттерна Strategy.
    /// Определяет семейство алгоритмов обработки платежей (различные банки).
    /// Каждый банк имеет свою комиссию за обработку выплаты.
    ///
    /// ВАЖНАЯ АРХИТЕКТУРНАЯ ДЕТАЛЬ:
    /// ProcessPayment вычисляет комиссию банка, а НЕ базовую зарплату!
    /// Это правильное разделение ответственности:
    /// - Employee.CalculateSalary() - базовая логика зарплаты
    /// - BankService.ProcessPayment() - комиссия банка
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Обрабатывает выплату с учетом комиссии банка
        /// </summary>
        /// <param name="amount">Сумма до вычета комиссии</param>
        /// <returns>Сумма после вычета комиссии банка</returns>
        double ProcessPayment(double amount);

        /// <summary>
        /// Название банка
        /// </summary>
        string BankName { get; }

        /// <summary>
        /// Размер комиссии в процентах
        /// </summary>
        double CommissionRate { get; }
    }
}
