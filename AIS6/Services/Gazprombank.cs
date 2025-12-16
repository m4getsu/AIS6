namespace AIS6.Services
{
    /// <summary>
    /// Реализация банковского сервиса Газпромбанк с комиссией 1.5%
    /// </summary>
    public class Gazprombank : IBankService
    {
        /// <summary>
        /// Комиссия Газпромбанка (1.5%)
        /// </summary>
        private const double Commission = 0.015;

        /// <summary>
        /// Название банка
        /// </summary>
        public string BankName => "Газпромбанк";

        /// <summary>
        /// Размер комиссии в процентах
        /// </summary>
        public double CommissionRate => Commission * 100;

        /// <summary>
        /// Обрабатывает выплату с вычетом комиссии 1.5%
        /// </summary>
        /// <param name="amount">Сумма до вычета комиссии</param>
        /// <returns>Сумма после вычета комиссии (amount * 0.985)</returns>
        public double ProcessPayment(double amount)
        {
            return amount * (1 - Commission);
        }
    }
}
