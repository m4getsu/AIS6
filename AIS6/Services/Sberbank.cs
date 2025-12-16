namespace AIS6.Services
{
    /// <summary>
    /// Реализация банковского сервиса Сбербанк с комиссией 1%
    /// </summary>
    public class Sberbank : IBankService
    {
        /// <summary>
        /// Комиссия Сбербанка (1%)
        /// </summary>
        private const double Commission = 0.01;

        /// <summary>
        /// Название банка
        /// </summary>
        public string BankName => "Сбербанк";

        /// <summary>
        /// Размер комиссии в процентах
        /// </summary>
        public double CommissionRate => Commission * 100;

        /// <summary>
        /// Обрабатывает выплату с вычетом комиссии 1%
        /// </summary>
        /// <param name="amount">Сумма до вычета комиссии</param>
        /// <returns>Сумма после вычета комиссии (amount * 0.99)</returns>
        public double ProcessPayment(double amount)
        {
            return amount * (1 - Commission);
        }
    }
}
