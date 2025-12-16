# Практическая работа №6 - Паттерны проектирования

## Система управления сотрудниками

Проект демонстрирует применение паттернов проектирования **Decorator** и **Strategy** в C# WinForms приложении.

## Архитектура проекта

### ВАЖНО: Правильная реализация паттернов

Проект реализует **ПРАВИЛЬНУЮ** архитектуру, избегая распространенной ловушки:

- **Employee.CalculateSalary()** - вычисляет базовую зарплату с учетом должности
- **BankService.ProcessPayment()** - вычисляет комиссию банка
- **Employee.GetNetSalary()** - итоговая зарплата = BankService.ProcessPayment(CalculateSalary())
- **Декораторы** модифицируют базовую зарплату (добавляют бонусы)

## Паттерны проектирования

### 1. Паттерн Decorator

Позволяет динамически добавлять новые обязанности объектам.

**Реализация:**
- `EmployeeDecorator` - базовый абстрактный декоратор
- `AcademicDegree` - добавляет бонус 20% за ученую степень
- `IntermediateEnglishCertificate` - добавляет бонус 10% за сертификат английского

**Преимущества:**
- Динамическое добавление функциональности
- Возможность комбинировать декораторы
- Соблюдение Open/Closed принципа

### 2. Паттерн Strategy

Определяет семейство алгоритмов, инкапсулирует каждый из них и делает их взаимозаменяемыми.

**Реализация:**
- `IBankService` - интерфейс стратегии
- `Sberbank` - стратегия с комиссией 1%
- `Gazprombank` - стратегия с комиссией 1.5%

**Преимущества:**
- Легкая смена алгоритма во время выполнения
- Изолирование деталей реализации алгоритма
- Замена наследования композицией

## Структура классов

### Базовые классы

#### Employee (abstract)
```csharp
- Name: string
- BaseSalary: double
- BankService: IBankService
+ CalculateSalary(): double (abstract)
+ GetNetSalary(): double
+ GetInfo(): string
```

#### Подклассы Employee
- **Engineer** - коэффициент зарплаты 1.2
- **Manager** - коэффициент зарплаты 1.5
- **Scientist** - коэффициент зарплаты 1.3

### Декораторы

#### EmployeeDecorator (abstract)
```csharp
+ WrappedEmployee: Employee
+ CalculateSalary(): double
+ GetInfo(): string
```

#### Конкретные декораторы
- **AcademicDegree** - бонус 20%
  - DissertationTitle: string
  - Year: int
  - ScienceArea: string

- **IntermediateEnglishCertificate** - бонус 10%
  - ExaminationTitle: string
  - YearOfCertificate: int

### Стратегии

#### IBankService
```csharp
+ ProcessPayment(amount: double): double
+ BankName: string
+ CommissionRate: double
```

#### Реализации
- **Sberbank** - комиссия 1%
- **Gazprombank** - комиссия 1.5%

## Функционал приложения

### Основные возможности

1. **Создание сотрудников**
   - Выбор типа сотрудника (Engineer/Manager/Scientist)
   - Ввод имени и базовой зарплаты
   - Выбор банковского сервиса

2. **Динамическое добавление декораторов**
   - Ученая степень с деталями
   - Сертификат английского языка

3. **Смена банка**
   - Динамическая смена стратегии обработки выплат
   - Пересчет итоговой зарплаты

4. **Детальное отображение расчетов**
   - Базовая зарплата
   - Коэффициент должности
   - Бонусы от декораторов
   - Комиссия банка
   - Итоговая зарплата

### Дополнительные фичи

5. **Система тем оформления**
   - 4 встроенные темы: Light, Dark, Corporate, Vibrant
   - Автоматическое сохранение выбранной темы
   - Рекурсивное применение к всем контролам формы

6. **Генератор тестовых данных**
   - Генерация случайных сотрудников с реалистичными русскими именами
   - Правильное согласование мужских/женских имен и фамилий
   - Генерация сбалансированного набора (по 3 сотрудника каждого типа)
   - ProgressBar для отображения прогресса генерации
   - Статистика по созданным сотрудникам
   - Случайное применение декораторов (30% ученая степень, 40% сертификат английского)

## Запуск проекта

### Требования
- .NET 8.0 или выше
- Windows OS (WinForms)

### Сборка и запуск
```bash
dotnet build AIS6.sln
dotnet run --project AIS6/AIS6.csproj
```

Или откройте решение в Visual Studio и нажмите F5.

## Пример использования

1. Выберите тип сотрудника: "Engineer"
2. Введите имя: "Иванов Иван"
3. Введите базовую зарплату: 50000
4. Отметьте "Ученая степень":
   - Диссертация: "Исследование алгоритмов машинного обучения"
   - Год: 2020
   - Область: "Computer Science"
5. Отметьте "Сертификат английского":
   - Экзамен: "IELTS"
   - Год: 2021
6. Выберите банк: "Сбербанк"
7. Нажмите "Создать сотрудника"

**Расчет:**
- Базовая зарплата: 50,000 руб.
- Коэффициент инженера (x1.2): 60,000 руб.
- Бонус за степень (+20%): 12,000 руб. → 72,000 руб.
- Бонус за сертификат (+10%): 7,200 руб. → 79,200 руб.
- Комиссия Сбербанка (1%): -792 руб.
- **Итого: 78,408 руб.**

## Ключевые особенности реализации

### Best Practices
✅ PascalCase для публичных членов
✅ XML-комментарии для всех публичных методов
✅ Валидация пользовательского ввода
✅ Обработка исключений
✅ Правильное применение паттернов
✅ Разделение ответственности (SRP)
✅ Открыт для расширения, закрыт для модификации (OCP)

### Организация кода
```
AIS6/
├── Models/              # Базовые классы сотрудников
│   ├── Employee.cs
│   ├── Engineer.cs
│   ├── Manager.cs
│   └── Scientist.cs
├── Decorators/          # Реализация паттерна Decorator
│   ├── EmployeeDecorator.cs
│   ├── AcademicDegree.cs
│   └── IntermediateEnglishCertificate.cs
├── Services/            # Реализация паттерна Strategy
│   ├── IBankService.cs
│   ├── Sberbank.cs
│   └── Gazprombank.cs
├── UI/                  # Компоненты пользовательского интерфейса
│   ├── Theme.cs         # Класс темы оформления
│   └── ThemeManager.cs  # Менеджер применения тем
├── Utils/               # Утилиты и вспомогательные классы
│   ├── MockData.cs      # Тестовые данные (имена, фамилии, темы диссертаций)
│   └── EmployeeGenerator.cs  # Генератор случайных сотрудников
├── Properties/          # Настройки приложения
│   └── Settings.settings     # Хранение выбранной темы
├── Form1.cs            # Главная форма
└── Form1.Designer.cs   # Дизайнер формы
```

## Технические детали

### Система тем

**Класс Theme** содержит:
- Цвета для формы, кнопок, текстовых полей, меток
- 4 предустановленные темы с готовыми цветовыми схемами
- Метод GetThemeByName() для получения темы по названию

**Класс ThemeManager** обеспечивает:
- Рекурсивное применение темы ко всем контролам формы
- Сохранение выбранной темы в Settings
- Загрузку темы при запуске приложения

### Генератор тестовых данных

**MockData** содержит:
- 18 мужских имен и 16 женских имен
- 24 мужские фамилии и 24 женские фамилии (с правильными окончаниями)
- 12 тем диссертаций на русском языке
- 8 областей науки
- 8 типов экзаменов по английскому языку

**EmployeeGenerator** предоставляет:
- `GenerateRandomEmployee()` - случайный сотрудник с декораторами
- `GenerateMultiple(count)` - указанное количество случайных сотрудников
- `GenerateBalanced(perType)` - сбалансированная генерация (равное количество каждого типа)
- `GetStatistics(employees)` - статистика по типам сотрудников

## Расширение функционала

Благодаря правильному применению паттернов, систему легко расширить:

### Добавить новый тип сотрудника
```csharp
public class Developer : Employee
{
    private const double SalaryCoefficient = 1.4;

    public Developer(string name, double baseSalary, IBankService bankService)
        : base(name, baseSalary, bankService) { }

    public override double CalculateSalary()
    {
        return BaseSalary * SalaryCoefficient;
    }
}
```

### Добавить новый декоратор
```csharp
public class MBADegree : EmployeeDecorator
{
    private const double BonusCoefficient = 0.15;

    public MBADegree(Employee employee, string university)
        : base(employee)
    {
        University = university;
    }

    public string University { get; set; }

    public override double CalculateSalary()
    {
        return WrappedEmployee.CalculateSalary() * (1 + BonusCoefficient);
    }
}
```

### Добавить новый банк
```csharp
public class Tinkoff : IBankService
{
    private const double Commission = 0.008;

    public string BankName => "Тинькофф";
    public double CommissionRate => Commission * 100;

    public double ProcessPayment(double amount)
    {
        return amount * (1 - Commission);
    }
}
```

## Автор

Практическая работа №6 по дисциплине "Паттерны проектирования"

## Лицензия

Учебный проект для образовательных целей.
