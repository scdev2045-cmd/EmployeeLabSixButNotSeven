using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLab6.Decorators;
using EmployeeLab6.BankServices;

namespace EmployeeLab6.Employees
{
    /// <summary>
    /// Базовый абстрактный класс сотрудника предприятия.
    /// Хранит имя, базовую зарплату, текущую банковскую стратегию и цепочку описания должности.
    /// </summary>
    public abstract class Employee
    {
        private double _baseSalary;
        private IBankService _bankService;
        private IEmployeeInfo _info;

        /// <summary>
        /// Инициализирует базовые данные сотрудника, его должность и начальную банковскую стратегию.
        /// </summary>
        /// <param name="name">Непустое имя сотрудника.</param>
        /// <param name="baseSalary">Конечная неотрицательная базовая месячная зарплата.</param>
        /// <param name="bankService">Начальная стратегия перечисления зарплаты.</param>
        /// <param name="positionTitle">Непустое название должности сотрудника.</param>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если имя или название должности пусты либо состоят из пробелов.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если зарплата отрицательная, бесконечная или равна NaN.
        /// </exception>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если банковский сервис равен <c>null</c>.
        /// </exception>
        protected Employee(string name, double baseSalary, IBankService bankService, string positionTitle)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));
            }

            Name = name.Trim();
            BaseSalary = baseSalary;
            BankService = bankService;
            _info = new PositionInfo(positionTitle);
        }

        /// <summary>
        /// Получает имя сотрудника.
        /// </summary>
        /// <value>Строка с именем сотрудника.</value>
        public string Name { get; }

        /// <summary>
        /// Получает или задаёт базовую месячную зарплату сотрудника.
        /// </summary>
        /// <value>Конечное неотрицательное число.</value>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается при попытке задать отрицательное, бесконечное или NaN-значение.
        /// </exception>
        public double BaseSalary
        {
            get { return _baseSalary; }
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        "Зарплата должна быть конечным неотрицательным числом.");
                }

                _baseSalary = value;
            }
        }

        /// <summary>
        /// Получает или заменяет текущую банковскую стратегию сотрудника «на лету».
        /// </summary>
        /// <value>Текущая реализация интерфейса <see cref="IBankService"/>.</value>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается при попытке присвоить <c>null</c>.
        /// </exception>
        public IBankService BankService
        {
            get { return _bankService; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _bankService = value;
            }
        }

        /// <summary>
        /// Получает текущий компонент описания сотрудника для оборачивания в новый декоратор.
        /// </summary>
        /// <value>Верхний элемент текущей цепочки <see cref="IEmployeeInfo"/>.</value>
        public IEmployeeInfo Info
        {
            get { return _info; }
        }

        /// <summary>
        /// Возвращает строку с названием должности сотрудника и всеми его дополнительными характеристиками.
        /// </summary>
        /// <returns>Полное текстовое описание сотрудника.</returns>
        public virtual string GetInfo()
        {
            return _info.GetInfo();
        }

        /// <summary>
        /// Проверяет, добавлена ли сотруднику характеристика с указанным ключом.
        /// </summary>
        /// <param name="featureKey">Текстовый ключ проверяемой характеристики.</param>
        /// <returns>
        /// Возвращает <c>true</c>, если характеристика уже добавлена; иначе — <c>false</c>.
        /// </returns>
        public virtual bool HasFeature(string featureKey)
        {
            return _info.HasFeature(featureKey);
        }

        /// <summary>
        /// Вычисляет итоговую сумму к перечислению сотруднику с помощью текущей банковской стратегии.
        /// </summary>
        /// <returns>Сумма к перечислению после расчёта банковским сервисом.</returns>
        public virtual double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }

        /// <summary>
        /// Применяет новый декоратор к текущему описанию сотрудника, сохраняя его тип должности и состояние.
        /// </summary>
        /// <param name="decorator">Декоратор, созданный поверх текущего значения свойства <see cref="Info"/>.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="decorator"/> равен <c>null</c>.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если декоратор не оборачивает текущее описание данного сотрудника.
        /// </exception>
        public virtual void ApplyDecorator(EmployeeDecorator decorator)
        {
            if (decorator == null)
            {
                throw new ArgumentNullException(nameof(decorator));
            }

            if (decorator.InnerInfo != _info)
            {
                throw new ArgumentException(
                    "Декоратор должен оборачивать текущее описание данного сотрудника.",
                    nameof(decorator));
            }

            _info = decorator;
        }
    }
}