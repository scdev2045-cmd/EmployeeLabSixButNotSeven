using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLab6.BankServices
{
    /// <summary>
    /// Реализует банковскую стратегию Газпромбанка с удержанием комиссии 1,5% от базовой зарплаты.
    /// </summary>
    public class Gazprombank : IBankService
    {
        private const double CommissionRate = 0.015;

        /// <summary>
        /// Получает наименование сервиса Газпромбанк.
        /// </summary>
        /// <value>Строка «Газпромбанк».</value>
        public virtual string Name
        {
            get { return "Газпромбанк"; }
        }

        /// <summary>
        /// Рассчитывает сумму выплаты через Газпромбанк за вычетом комиссии 1,5%.
        /// </summary>
        /// <param name="baseSalary">Базовая месячная зарплата сотрудника.</param>
        /// <returns>Сумма к перечислению, составляющая 98,5% от базовой зарплаты.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если базовая зарплата отрицательная, бесконечная или равна NaN.
        /// </exception>
        public virtual double CalculateSalary(double baseSalary)
        {
            if (double.IsNaN(baseSalary) || double.IsInfinity(baseSalary) || baseSalary < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(baseSalary),
                    "Зарплата должна быть конечным неотрицательным числом.");
            }

            return baseSalary * (1.0 - CommissionRate);
        }
    }
}