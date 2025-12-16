using AIS6.Models;
using AIS6.Services;
using AIS6.Decorators;
using System.Collections.Generic;

namespace AIS6.Utils
{
    /// <summary>
    /// Статический класс для генерации случайных сотрудников
    /// </summary>
    public static class EmployeeGenerator
    {
        /// <summary>
        /// Генерирует одного случайного сотрудника
        /// </summary>
        /// <returns>Случайный сотрудник с возможными декораторами</returns>
        public static Employee GenerateRandomEmployee()
        {
            string name = MockData.GetRandomFullName();
            double baseSalary = MockData.GetRandomSalary();
            IBankService bankService = MockData.GetRandomBankIndex() == 0
                ? new Sberbank()
                : new Gazprombank();

            string employeeType = MockData.GetRandomEmployeeType();

            Employee employee = employeeType switch
            {
                "Engineer" => new Engineer(name, baseSalary, bankService),
                "Manager" => new Manager(name, baseSalary, bankService),
                "Scientist" => new Scientist(name, baseSalary, bankService),
                _ => new Engineer(name, baseSalary, bankService)
            };

            if (MockData.GetRandomBoolean(0.30))
            {
                string dissertationTitle = MockData.GetRandomDissertation();
                int year = MockData.GetRandomYear(2010, 2023);
                string scienceArea = MockData.GetRandomScienceArea();

                employee = new AcademicDegree(employee, dissertationTitle, year, scienceArea);
            }

            if (MockData.GetRandomBoolean(0.40))
            {
                string examTitle = MockData.GetRandomExam();
                int year = MockData.GetRandomYear(2015, 2024);

                employee = new IntermediateEnglishCertificate(employee, examTitle, year);
            }

            return employee;
        }

        /// <summary>
        /// Генерирует несколько случайных сотрудников
        /// </summary>
        /// <param name="count">Количество сотрудников для генерации</param>
        /// <returns>Список случайных сотрудников</returns>
        public static List<Employee> GenerateMultiple(int count)
        {
            List<Employee> employees = new List<Employee>();

            for (int i = 0; i < count; i++)
            {
                employees.Add(GenerateRandomEmployee());
            }

            return employees;
        }

        /// <summary>
        /// Генерирует сбалансированное количество сотрудников каждого типа
        /// </summary>
        /// <param name="perType">Количество сотрудников каждого типа</param>
        /// <returns>Список сбалансированных сотрудников</returns>
        public static List<Employee> GenerateBalanced(int perType = 3)
        {
            List<Employee> employees = new List<Employee>();
            string[] types = { "Engineer", "Manager", "Scientist" };

            foreach (string type in types)
            {
                for (int i = 0; i < perType; i++)
                {
                    string name = MockData.GetRandomFullName();
                    double baseSalary = MockData.GetRandomSalary();
                    IBankService bankService = MockData.GetRandomBankIndex() == 0
                        ? new Sberbank()
                        : new Gazprombank();

                    Employee employee = type switch
                    {
                        "Engineer" => new Engineer(name, baseSalary, bankService),
                        "Manager" => new Manager(name, baseSalary, bankService),
                        "Scientist" => new Scientist(name, baseSalary, bankService),
                        _ => new Engineer(name, baseSalary, bankService)
                    };

                    if (MockData.GetRandomBoolean(0.30))
                    {
                        string dissertationTitle = MockData.GetRandomDissertation();
                        int year = MockData.GetRandomYear(2010, 2023);
                        string scienceArea = MockData.GetRandomScienceArea();

                        employee = new AcademicDegree(employee, dissertationTitle, year, scienceArea);
                    }

                    if (MockData.GetRandomBoolean(0.40))
                    {
                        string examTitle = MockData.GetRandomExam();
                        int year = MockData.GetRandomYear(2015, 2024);

                        employee = new IntermediateEnglishCertificate(employee, examTitle, year);
                    }

                    employees.Add(employee);
                }
            }

            return employees;
        }

        /// <summary>
        /// Получает статистику по типам сотрудников
        /// </summary>
        /// <param name="employees">Список сотрудников</param>
        /// <returns>Словарь с количеством сотрудников каждого типа</returns>
        public static Dictionary<string, int> GetStatistics(List<Employee> employees)
        {
            Dictionary<string, int> stats = new Dictionary<string, int>
            {
                { "Engineer", 0 },
                { "Manager", 0 },
                { "Scientist", 0 }
            };

            foreach (Employee employee in employees)
            {
                Employee current = employee;

                while (current is EmployeeDecorator decorator)
                {
                    current = decorator.WrappedEmployee;
                }

                string type = current.GetType().Name;
                if (stats.ContainsKey(type))
                {
                    stats[type]++;
                }
            }

            return stats;
        }
    }
}
