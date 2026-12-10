using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLab6.BankServices;

namespace EmployeeLab6.Employees
{
    /// <summary>
    /// Представляет сотрудника на должности научного сотрудника.
    /// Класс подготовлен для дальнейшего добавления уникального функционала этой должности.
    /// </summary>
    public class Scientist : Employee
    {
        /// <summary>
        /// Создаёт нового сотрудника на должности научного сотрудника.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая месячная зарплата.</param>
        /// <param name="bankService">Начальная банковская стратегия.</param>
        public Scientist(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService, "Научный сотрудник")
        {
        }
    }
}