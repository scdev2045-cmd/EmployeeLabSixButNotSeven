using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLab6.BankServices
{
    /// <summary>
    /// Определяет общий интерфейс стратегии для расчёта выплаты сотруднику через банковский сервис.
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Получает название банковского сервиса для отображения пользователю.
        /// </summary>
        /// <value>Строка с наименованием банка.</value>
        string Name { get; }

        /// <summary>
        /// Вычисляет итоговую сумму к перечислению сотруднику по правилам данного банковского сервиса.
        /// </summary>
        /// <param name="baseSalary">Базовая месячная зарплата сотрудника до расчёта.</param>
        /// <returns>Итоговая сумма к перечислению сотруднику.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если передана отрицательная, бесконечная или некорректная (NaN) сумма.
        /// </exception>
        double CalculateSalary(double baseSalary);
    }
}