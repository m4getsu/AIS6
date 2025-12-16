using System;

namespace AIS6.Utils
{
    /// <summary>
    /// Статический класс с тестовыми данными для генерации случайных сотрудников
    /// </summary>
    public static class MockData
    {
        private static readonly Random random = new Random();

        /// <summary>
        /// Массив мужских имен
        /// </summary>
        public static readonly string[] MaleFirstNames = new[]
        {
            "Александр", "Дмитрий", "Максим", "Андрей", "Алексей", "Михаил",
            "Иван", "Сергей", "Павел", "Николай", "Владимир", "Юрий",
            "Виктор", "Георгий", "Денис", "Артем", "Роман", "Илья"
        };

        /// <summary>
        /// Массив женских имен
        /// </summary>
        public static readonly string[] FemaleFirstNames = new[]
        {
            "Анна", "Мария", "Елена", "Ольга", "Наталья", "Татьяна",
            "Ирина", "Екатерина", "Светлана", "Людмила", "Дарья", "Юлия",
            "Виктория", "Алина", "Полина", "Вероника"
        };

        /// <summary>
        /// Массив мужских фамилий
        /// </summary>
        public static readonly string[] MaleLastNames = new[]
        {
            "Иванов", "Смирнов", "Кузнецов", "Попов", "Васильев", "Петров",
            "Соколов", "Михайлов", "Новиков", "Федоров", "Морозов", "Волков",
            "Алексеев", "Лебедев", "Семенов", "Егоров", "Павлов", "Козлов",
            "Степанов", "Николаев", "Орлов", "Андреев", "Макаров", "Никитин"
        };

        /// <summary>
        /// Массив женских фамилий
        /// </summary>
        public static readonly string[] FemaleLastNames = new[]
        {
            "Иванова", "Смирнова", "Кузнецова", "Попова", "Васильева", "Петрова",
            "Соколова", "Михайлова", "Новикова", "Федорова", "Морозова", "Волкова",
            "Алексеева", "Лебедева", "Семенова", "Егорова", "Павлова", "Козлова",
            "Степанова", "Николаева", "Орлова", "Андреева", "Макарова", "Никитина"
        };

        /// <summary>
        /// Массив названий диссертаций
        /// </summary>
        public static readonly string[] DissertationTitles = new[]
        {
            "Применение машинного обучения в медицинской диагностике",
            "Оптимизация алгоритмов обработки больших данных",
            "Квантовые вычисления в криптографии",
            "Нейронные сети для распознавания образов",
            "Блокчейн-технологии в финансовом секторе",
            "Искусственный интеллект в автономных системах",
            "Компьютерное зрение для промышленной автоматизации",
            "Разработка энергоэффективных микропроцессоров",
            "Распределенные системы обработки данных",
            "Методы защиты информации в облачных сервисах",
            "Анализ социальных сетей с использованием графовых алгоритмов",
            "Применение deep learning в обработке естественного языка"
        };

        /// <summary>
        /// Массив областей науки
        /// </summary>
        public static readonly string[] ScienceAreas = new[]
        {
            "Computer Science",
            "Information Technology",
            "Applied Mathematics",
            "Software Engineering",
            "Data Science",
            "Artificial Intelligence",
            "Cybersecurity",
            "Network Engineering"
        };

        /// <summary>
        /// Массив названий экзаменов по английскому
        /// </summary>
        public static readonly string[] ExamTitles = new[]
        {
            "IELTS",
            "TOEFL",
            "Cambridge FCE",
            "Cambridge CAE",
            "Cambridge CPE",
            "TOEIC",
            "PTE Academic",
            "Trinity ISE"
        };

        /// <summary>
        /// Получить случайное полное имя (с правильным согласованием мужских/женских имен и фамилий)
        /// </summary>
        public static string GetRandomFullName()
        {
            bool isMale = random.Next(2) == 0;

            if (isMale)
            {
                string firstName = MaleFirstNames[random.Next(MaleFirstNames.Length)];
                string lastName = MaleLastNames[random.Next(MaleLastNames.Length)];
                return $"{lastName} {firstName}";
            }
            else
            {
                string firstName = FemaleFirstNames[random.Next(FemaleFirstNames.Length)];
                string lastName = FemaleLastNames[random.Next(FemaleLastNames.Length)];
                return $"{lastName} {firstName}";
            }
        }

        /// <summary>
        /// Получить случайную зарплату в заданном диапазоне
        /// </summary>
        public static double GetRandomSalary(double min = 30000, double max = 150000)
        {
            return Math.Round(min + (max - min) * random.NextDouble(), 2);
        }

        /// <summary>
        /// Получить случайный тип сотрудника
        /// </summary>
        public static string GetRandomEmployeeType()
        {
            string[] types = { "Engineer", "Manager", "Scientist" };
            return types[random.Next(types.Length)];
        }

        /// <summary>
        /// Получить случайное название диссертации
        /// </summary>
        public static string GetRandomDissertation()
        {
            return DissertationTitles[random.Next(DissertationTitles.Length)];
        }

        /// <summary>
        /// Получить случайную область науки
        /// </summary>
        public static string GetRandomScienceArea()
        {
            return ScienceAreas[random.Next(ScienceAreas.Length)];
        }

        /// <summary>
        /// Получить случайное название экзамена
        /// </summary>
        public static string GetRandomExam()
        {
            return ExamTitles[random.Next(ExamTitles.Length)];
        }

        /// <summary>
        /// Получить случайный год в заданном диапазоне
        /// </summary>
        public static int GetRandomYear(int minYear = 2010, int maxYear = 2024)
        {
            return random.Next(minYear, maxYear + 1);
        }

        /// <summary>
        /// Получить булево значение с заданной вероятностью
        /// </summary>
        /// <param name="probability">Вероятность получить true (от 0 до 1)</param>
        public static bool GetRandomBoolean(double probability = 0.5)
        {
            return random.NextDouble() < probability;
        }

        /// <summary>
        /// Получить случайный номер банка (0 - Sberbank, 1 - Gazprombank)
        /// </summary>
        public static int GetRandomBankIndex()
        {
            return random.Next(2);
        }
    }
}
