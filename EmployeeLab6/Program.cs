using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using EmployeeLab6.BankServices;
using EmployeeLab6.Decorators;
using EmployeeLab6.Employees;


namespace EmployeeLab6
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Добавить сотрудника");
                Console.WriteLine("2 - Добавить знание английского Intermediate");
                Console.WriteLine("3 - Добавить учёную степень");
                Console.WriteLine("4 - Сменить банк сотрудника");
                Console.WriteLine("5 - Показать всех сотрудников и выплаты");
                Console.WriteLine("0 - Выход");

                string command = ReadLineTrimmed("Выберите команду: ");
                if (command == null || command == "0")
                {
                    return;
                }

                Console.Clear();

                switch (command)
                {
                    case "1":
                        AddEmployee(employees);
                        break;
                    case "2":
                        AddEnglish(employees);
                        break;
                    case "3":
                        AddAcademicDegree(employees);
                        break;
                    case "4":
                        ChangeBank(employees);
                        break;
                    case "5":
                        ShowEmployees(employees);
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда. Введите число от 0 до 5.");
                        break;
                }

                PauseBeforeClear();
            }
        }

        private static void AddEmployee(List<Employee> employees)
        {
            string name = ReadLineTrimmed("Имя сотрудника: ");
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return;
            }

            Console.WriteLine("Должность: 1 - Инженер, 2 - Менеджер, 3 - Научный сотрудник");
            string positionChoice = ReadLineTrimmed("Ваш выбор: ");
            if (positionChoice != "1" && positionChoice != "2" && positionChoice != "3")
            {
                Console.WriteLine("Неверно выбрана должность.");
                return;
            }

            string salaryInput = ReadLineTrimmed("Месячная зарплата: ");
            if (string.IsNullOrWhiteSpace(salaryInput))
            {
                Console.WriteLine("Зарплата не введена.");
                return;
            }

            string normalizedSalary = salaryInput.Replace(',', '.');
            double salary;
            bool isParsed = double.TryParse(
                normalizedSalary,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out salary);

            if (!isParsed || double.IsNaN(salary) || double.IsInfinity(salary) || salary < 0)
            {
                Console.WriteLine("Введите корректное неотрицательное число.");
                return;
            }

            IBankService bank = ChooseBank();
            if (bank == null)
            {
                return;
            }

            Employee employee;
            if (positionChoice == "1")
            {
                employee = new Engineer(name, salary, bank);
            }
            else if (positionChoice == "2")
            {
                employee = new Manager(name, salary, bank);
            }
            else
            {
                employee = new Scientist(name, salary, bank);
            }

            employees.Add(employee);
            Console.WriteLine("Сотрудник успешно добавлен.");
        }

        private static void AddEnglish(List<Employee> employees)
        {
            Employee employee = ChooseEmployee(employees);
            if (employee == null)
            {
                return;
            }

            string title = ReadLineTrimmed("Наименование сертификата (Enter - пропустить): ");
            if (title == null)
            {
                return;
            }

            string dateText = ReadLineTrimmed("Дата сертификата дд.мм.гггг (Enter - пропустить): ");
            if (dateText == null)
            {
                return;
            }

            DateTime? certificateDate = null;
            if (dateText.Length > 0)
            {
                DateTime parsedDate;
                bool isValidDate = DateTime.TryParseExact(
                    dateText,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate);

                if (!isValidDate || parsedDate > DateTime.Today)
                {
                    Console.WriteLine("Введите корректную дату не позднее сегодняшнего дня.");
                    return;
                }

                certificateDate = parsedDate;
            }

            EmployeeDecorator decorator = new IntermediateEnglishCertificate(employee.Info, title, certificateDate);
            employee.ApplyDecorator(decorator);
            Console.WriteLine("Характеристика английского языка добавлена.");
        }

        private static void AddAcademicDegree(List<Employee> employees)
        {
            Employee employee = ChooseEmployee(employees);
            if (employee == null)
            {
                return;
            }

            string scienceArea = ReadLineTrimmed("Область наук (Enter - пропустить): ");
            if (scienceArea == null)
            {
                return;
            }

            string dissertationTitle = ReadLineTrimmed("Тема диссертации (Enter - пропустить): ");
            if (dissertationTitle == null)
            {
                return;
            }

            string yearText = ReadLineTrimmed("Год защиты (Enter - пропустить): ");
            if (yearText == null)
            {
                return;
            }

            int? year = null;
            if (yearText.Length > 0)
            {
                int parsedYear;
                bool isValidYear = int.TryParse(yearText, out parsedYear);

                if (!isValidYear || parsedYear < 1 || parsedYear > DateTime.Today.Year)
                {
                    Console.WriteLine("Введите корректный год защиты.");
                    return;
                }

                year = parsedYear;
            }

            EmployeeDecorator decorator = new AcademicDegree(employee.Info, scienceArea, dissertationTitle, year);
            employee.ApplyDecorator(decorator);
            Console.WriteLine("Учёная степень добавлена.");
        }

        private static void ChangeBank(List<Employee> employees)
        {
            Employee employee = ChooseEmployee(employees);
            if (employee == null)
            {
                return;
            }

            IBankService newBank = ChooseBank();
            if (newBank == null)
            {
                return;
            }

            employee.BankService = newBank;
            Console.WriteLine("Банк изменён. Новая сумма к выплате: " + employee.CalculateSalary().ToString("F2"));
        }

        private static IBankService ChooseBank()
        {
            Console.WriteLine("Банк: 1 - Сбербанк (комиссия 1%), 2 - Газпромбанк (комиссия 1,5%)");
            string choice = ReadLineTrimmed("Ваш выбор: ");

            if (choice == "1")
            {
                return new Sberbank();
            }

            if (choice == "2")
            {
                return new Gazprombank();
            }

            Console.WriteLine("Неверно выбран банк.");
            return null;
        }

        private static Employee ChooseEmployee(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст. Сначала добавьте сотрудника.");
                return null;
            }

            ShowEmployees(employees);

            string input = ReadLineTrimmed("Введите номер сотрудника: ");
            int number;
            if (!int.TryParse(input, out number) || number < 1 || number > employees.Count)
            {
                Console.WriteLine("Сотрудника с таким номером нет.");
                return null;
            }

            return employees[number - 1];
        }

        private static void ShowEmployees(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст.");
                return;
            }

            for (int i = 0; i < employees.Count; i++)
            {
                Employee employee = employees[i];
                Console.WriteLine((i + 1) + ". " + employee.Name + " - " + employee.GetInfo());
                Console.WriteLine(
                    "   Банк: " + employee.BankService.Name +
                    "; базовая зарплата: " + employee.BaseSalary.ToString("F2") +
                    "; к выплате: " + employee.CalculateSalary().ToString("F2"));
            }
        }

        private static void PauseBeforeClear()
        {
            Console.WriteLine();
            Console.Write("Нажмите Enter, чтобы вернуться в меню...");
            Console.ReadLine();
        }

        private static string ReadLineTrimmed(string prompt)
        {
            Console.Write(prompt);
            string text = Console.ReadLine();
            if (text == null)
            {
                return null;
            }

            return text.Trim();
        }
    }
}