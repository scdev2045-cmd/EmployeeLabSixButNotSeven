using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeLab6.BankServices
{
    /// <summary>
    /// Реализует банковскую стратегию Сбербанка с удержанием комиссии 1% от базовой зарплаты.
    /// </summary>
    public class Sberbank : IBankService
    {
        private const double CommissionRate = 0.01;

        /// <summary>
        /// Получает наименование сервиса Сбербанк.
        /// </summary>
        /// <value>Строка «Сбербанк».</value>
        public virtual string Name
        {
            get { return "Сбербанк"; }
        }

        /// <summary>
        /// Рассчитывает сумму выплаты через Сбербанк за вычетом комиссии 1%.
        /// </summary>
        /// <param name="baseSalary">Базовая месячная зарплата сотрудника.</param>
        /// <returns>Сумма к перечислению, составляющая 99% от базовой зарплаты.</returns>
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