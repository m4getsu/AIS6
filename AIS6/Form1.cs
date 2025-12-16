using AIS6.Models;
using AIS6.Services;
using AIS6.Decorators;
using AIS6.UI;
using AIS6.Utils;
using System.Text;

namespace AIS6
{
    /// <summary>
    /// Главная форма приложения для управления сотрудниками.
    /// Демонстрирует применение паттернов:
    /// - Decorator: динамическое добавление ученой степени и сертификата
    /// - Strategy: выбор банковского сервиса для обработки выплат
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Список всех созданных сотрудников
        /// </summary>
        private List<Employee> employees = new List<Employee>();

        public Form1()
        {
            InitializeComponent();
            comboBoxEmployeeType.SelectedIndex = 0;
            InitializeTheme();
        }

        /// <summary>
        /// Инициализирует тему при загрузке формы
        /// </summary>
        private void InitializeTheme()
        {
            Theme savedTheme = ThemeManager.LoadTheme();
            comboBoxTheme.SelectedItem = savedTheme.Name;
            ThemeManager.ApplyTheme(this, savedTheme);
        }

        /// <summary>
        /// Обработчик изменения состояния чекбокса "Ученая степень"
        /// Включает/выключает поля для ввода данных об ученой степени
        /// </summary>
        private void checkBoxAcademicDegree_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = checkBoxAcademicDegree.Checked;
            labelDissertationTitle.Enabled = enabled;
            textBoxDissertationTitle.Enabled = enabled;
            labelYear.Enabled = enabled;
            textBoxYear.Enabled = enabled;
            labelScienceArea.Enabled = enabled;
            textBoxScienceArea.Enabled = enabled;
        }

        /// <summary>
        /// Обработчик изменения состояния чекбокса "Сертификат английского"
        /// Включает/выключает поля для ввода данных о сертификате
        /// </summary>
        private void checkBoxEnglishCert_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = checkBoxEnglishCert.Checked;
            labelExamTitle.Enabled = enabled;
            textBoxExamTitle.Enabled = enabled;
            labelCertYear.Enabled = enabled;
            textBoxCertYear.Enabled = enabled;
        }

        /// <summary>
        /// Создает выбранный банковский сервис (паттерн Strategy)
        /// </summary>
        private IBankService CreateBankService()
        {
            if (radioButtonSberbank.Checked)
                return new Sberbank();
            else
                return new Gazprombank();
        }

        /// <summary>
        /// Обработчик кнопки "Создать сотрудника"
        /// Создает базового сотрудника и применяет декораторы при необходимости
        /// </summary>
        private void buttonCreateEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxName.Text))
                {
                    MessageBox.Show("Введите имя сотрудника!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(textBoxBaseSalary.Text, out double baseSalary) || baseSalary <= 0)
                {
                    MessageBox.Show("Введите корректную базовую зарплату (положительное число)!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                IBankService bankService = CreateBankService();

                Employee employee;
                string? employeeType = comboBoxEmployeeType.SelectedItem?.ToString();

                switch (employeeType)
                {
                    case "Engineer":
                        employee = new Engineer(textBoxName.Text, baseSalary, bankService);
                        break;
                    case "Manager":
                        employee = new Manager(textBoxName.Text, baseSalary, bankService);
                        break;
                    case "Scientist":
                        employee = new Scientist(textBoxName.Text, baseSalary, bankService);
                        break;
                    default:
                        MessageBox.Show("Выберите тип сотрудника!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                if (checkBoxAcademicDegree.Checked)
                {
                    if (string.IsNullOrWhiteSpace(textBoxDissertationTitle.Text) ||
                        string.IsNullOrWhiteSpace(textBoxScienceArea.Text))
                    {
                        MessageBox.Show("Заполните все поля для ученой степени!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!int.TryParse(textBoxYear.Text, out int year) || year < 1900 || year > DateTime.Now.Year)
                    {
                        MessageBox.Show("Введите корректный год защиты диссертации!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    employee = new AcademicDegree(employee, textBoxDissertationTitle.Text, year, textBoxScienceArea.Text);
                }

                if (checkBoxEnglishCert.Checked)
                {
                    if (string.IsNullOrWhiteSpace(textBoxExamTitle.Text))
                    {
                        MessageBox.Show("Заполните все поля для сертификата!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!int.TryParse(textBoxCertYear.Text, out int certYear) || certYear < 1900 || certYear > DateTime.Now.Year)
                    {
                        MessageBox.Show("Введите корректный год получения сертификата!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    employee = new IntermediateEnglishCertificate(employee, textBoxExamTitle.Text, certYear);
                }

                employees.Add(employee);
                listBoxEmployees.Items.Add(employee);

                MessageBox.Show("Сотрудник успешно создан!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Очищает все поля формы
        /// </summary>
        private void ClearForm()
        {
            textBoxName.Clear();
            textBoxBaseSalary.Clear();
            checkBoxAcademicDegree.Checked = false;
            textBoxDissertationTitle.Clear();
            textBoxYear.Clear();
            textBoxScienceArea.Clear();
            checkBoxEnglishCert.Checked = false;
            textBoxExamTitle.Clear();
            textBoxCertYear.Clear();
            comboBoxEmployeeType.SelectedIndex = 0;
            radioButtonSberbank.Checked = true;
        }

        /// <summary>
        /// Обработчик изменения выбора сотрудника в списке
        /// Отображает детальную информацию о выбранном сотруднике
        /// </summary>
        private void listBoxEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxEmployees.SelectedIndex >= 0)
            {
                Employee employee = employees[listBoxEmployees.SelectedIndex];
                DisplayEmployeeDetails(employee);
            }
        }

        /// <summary>
        /// Отображает детальную информацию о сотруднике с расчетами
        /// </summary>
        private void DisplayEmployeeDetails(Employee employee)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine("          ИНФОРМАЦИЯ О СОТРУДНИКЕ");
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine();

            sb.AppendLine($"Имя: {employee.Name}");
            sb.AppendLine($"Должность: {GetEmployeeBaseType(employee)}");
            sb.AppendLine($"Банк: {employee.BankService.BankName}");
            sb.AppendLine();

            sb.AppendLine("───────────────────────────────────────────");
            sb.AppendLine("           РАСЧЕТ ЗАРПЛАТЫ");
            sb.AppendLine("───────────────────────────────────────────");
            sb.AppendLine();

            sb.AppendLine($"Базовая зарплата:     {employee.BaseSalary:N2} руб.");

            double salaryWithPosition = GetBaseSalary(employee);
            double positionCoefficient = salaryWithPosition / employee.BaseSalary;
            sb.AppendLine($"Коэффициент должности: x{positionCoefficient:F1}");
            sb.AppendLine($"Зарплата должности:   {salaryWithPosition:N2} руб.");
            sb.AppendLine();

            DisplayDecoratorBonuses(employee, sb);

            double grossSalary = employee.CalculateSalary();
            sb.AppendLine("───────────────────────────────────────────");
            sb.AppendLine($"Зарплата с бонусами:  {grossSalary:N2} руб.");
            sb.AppendLine();

            double bankCommission = grossSalary * (employee.BankService.CommissionRate / 100);
            sb.AppendLine($"Комиссия банка ({employee.BankService.CommissionRate}%): -{bankCommission:N2} руб.");
            sb.AppendLine();

            double netSalary = employee.GetNetSalary();
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine($"ИТОГОВАЯ ЗАРПЛАТА:    {netSalary:N2} руб.");
            sb.AppendLine("═══════════════════════════════════════════");

            richTextBoxDetails.Text = sb.ToString();
        }

        /// <summary>
        /// Получает базовый тип сотрудника (без декораторов)
        /// </summary>
        private string GetEmployeeBaseType(Employee employee)
        {
            Employee current = employee;
            while (current is EmployeeDecorator decorator)
            {
                current = decorator.WrappedEmployee;
            }

            return current.GetType().Name switch
            {
                "Engineer" => "Инженер",
                "Manager" => "Менеджер",
                "Scientist" => "Ученый",
                _ => current.GetType().Name
            };
        }

        /// <summary>
        /// Получает базовую зарплату без декораторов
        /// </summary>
        private double GetBaseSalary(Employee employee)
        {
            Employee current = employee;
            while (current is EmployeeDecorator decorator)
            {
                current = decorator.WrappedEmployee;
            }
            return current.CalculateSalary();
        }

        /// <summary>
        /// Отображает бонусы от декораторов
        /// </summary>
        private void DisplayDecoratorBonuses(Employee employee, StringBuilder sb)
        {
            List<string> decorators = new List<string>();
            double baseSalary = GetBaseSalary(employee);
            double currentSalary = baseSalary;

            Employee current = employee;

            while (current is EmployeeDecorator decorator)
            {
                if (current is AcademicDegree academicDegree)
                {
                    double bonus = currentSalary * 0.20;
                    currentSalary += bonus;
                    sb.AppendLine($"Бонус (Ученая степень): +{bonus:N2} руб. (+20%)");
                    sb.AppendLine($"  Диссертация: {academicDegree.DissertationTitle}");
                    sb.AppendLine($"  Область: {academicDegree.ScienceArea}");
                    sb.AppendLine($"  Год: {academicDegree.Year}");
                }
                else if (current is IntermediateEnglishCertificate cert)
                {
                    double bonus = currentSalary * 0.10;
                    currentSalary += bonus;
                    sb.AppendLine($"Бонус (Сертификат англ.): +{bonus:N2} руб. (+10%)");
                    sb.AppendLine($"  Экзамен: {cert.ExaminationTitle}");
                    sb.AppendLine($"  Год: {cert.YearOfCertificate}");
                }

                current = decorator.WrappedEmployee;
            }

            if (currentSalary > baseSalary)
            {
                sb.AppendLine();
            }
        }

        /// <summary>
        /// Обработчик кнопки "Сменить банк"
        /// Демонстрирует динамическую смену стратегии (паттерн Strategy)
        /// </summary>
        private void buttonChangeBank_Click(object sender, EventArgs e)
        {
            if (listBoxEmployees.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите сотрудника из списка!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee employee = employees[listBoxEmployees.SelectedIndex];
            IBankService newBankService = CreateBankService();

            ChangeBankServiceRecursive(employee, newBankService);

            MessageBox.Show($"Банк успешно изменен на {newBankService.BankName}!", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DisplayEmployeeDetails(employee);
        }

        /// <summary>
        /// Рекурсивно меняет банковский сервис для сотрудника и всех его декораторов
        /// </summary>
        private void ChangeBankServiceRecursive(Employee employee, IBankService newBankService)
        {
            employee.BankService = newBankService;

            if (employee is EmployeeDecorator decorator)
            {
                ChangeBankServiceRecursive(decorator.WrappedEmployee, newBankService);
            }
        }

        /// <summary>
        /// Обработчик загрузки формы
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Обработчик изменения выбора темы
        /// </summary>
        private void comboBoxTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxTheme.SelectedItem == null)
                return;

            string themeName = comboBoxTheme.SelectedItem.ToString();
            Theme newTheme = Theme.GetThemeByName(themeName!);

            ThemeManager.ApplyTheme(this, newTheme);

            ThemeManager.SaveTheme(themeName!);
        }

        /// <summary>
        /// Обработчик кнопки генерации случайных сотрудников
        /// </summary>
        private void buttonGenerateRandom_Click(object sender, EventArgs e)
        {
            int count = (int)numericUpDownCount.Value;

            progressBar.Visible = true;
            progressBar.Value = 0;
            progressBar.Maximum = count;

            buttonGenerateRandom.Enabled = false;
            buttonGenerateBalanced.Enabled = false;

            try
            {
                List<Employee> newEmployees = new List<Employee>();

                for (int i = 0; i < count; i++)
                {
                    Employee employee = EmployeeGenerator.GenerateRandomEmployee();
                    newEmployees.Add(employee);
                    employees.Add(employee);
                    listBoxEmployees.Items.Add(employee);

                    progressBar.Value = i + 1;
                }

                Dictionary<string, int> stats = EmployeeGenerator.GetStatistics(newEmployees);

                string message = $"Создано {count} сотрудников:\n" +
                                $"Engineers: {stats["Engineer"]}\n" +
                                $"Managers: {stats["Manager"]}\n" +
                                $"Scientists: {stats["Scientist"]}";

                MessageBox.Show(message, "Генерация завершена",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                progressBar.Visible = false;

                buttonGenerateRandom.Enabled = true;
                buttonGenerateBalanced.Enabled = true;
            }
        }

        /// <summary>
        /// Обработчик кнопки генерации сбалансированных сотрудников
        /// </summary>
        private void buttonGenerateBalanced_Click(object sender, EventArgs e)
        {
            int perType = 3;
            int totalCount = perType * 3;

            progressBar.Visible = true;
            progressBar.Value = 0;
            progressBar.Maximum = totalCount;

            buttonGenerateRandom.Enabled = false;
            buttonGenerateBalanced.Enabled = false;

            try
            {
                List<Employee> newEmployees = EmployeeGenerator.GenerateBalanced(perType);

                for (int i = 0; i < newEmployees.Count; i++)
                {
                    Employee employee = newEmployees[i];
                    employees.Add(employee);
                    listBoxEmployees.Items.Add(employee);

                    progressBar.Value = i + 1;
                }

                string message = $"Создано {totalCount} сбалансированных сотрудников:\n" +
                                $"Engineers: {perType}\n" +
                                $"Managers: {perType}\n" +
                                $"Scientists: {perType}";

                MessageBox.Show(message, "Генерация завершена",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                progressBar.Visible = false;

                buttonGenerateRandom.Enabled = true;
                buttonGenerateBalanced.Enabled = true;
            }
        }
    }
}