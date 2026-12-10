using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLab6.BankServices;

namespace EmployeeLab6.Employees
{
    /// <summary>
    /// Представляет сотрудника на должности менеджера.
    /// Класс подготовлен для дальнейшего добавления уникального функционала этой должности.
    /// </summary>
    public class Manager : Employee
    {
        /// <summary>
        /// Создаёт нового сотрудника на должности менеджера.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая месячная зарплата.</param>
        /// <param name="bankService">Начальная банковская стратегия.</param>
        public Manager(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService, "Менеджер")
        {
        }
    }
}