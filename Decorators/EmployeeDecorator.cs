using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeLab6.Decorators
{
    /// <summary>
    /// Базовый абстрактный декоратор описания сотрудника.
    /// Позволяет оборачивать описание новым слоем неограниченное число раз, не затрагивая состояние сотрудника.
    /// </summary>
    public abstract class EmployeeDecorator : IEmployeeInfo
    {
        private readonly IEmployeeInfo _innerInfo;

        /// <summary>
        /// Получает ссылку на предыдущий компонент описания, который оборачивает данный декоратор.
        /// </summary>
        /// <value>Оборачиваемый компонент <see cref="IEmployeeInfo"/> (доступен только для чтения).</value>
        public IEmployeeInfo InnerInfo
        {
            get { return _innerInfo; }
        }

        /// <summary>
        /// Инициализирует базовый декоратор ссылкой на предыдущий компонент описания.
        /// </summary>
        /// <param name="innerInfo">Оборачиваемый компонент описания (должность или предыдущий декоратор).</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="innerInfo"/> равен <c>null</c>.
        /// </exception>
        protected EmployeeDecorator(IEmployeeInfo innerInfo)
        {
            if (innerInfo == null)
            {
                throw new ArgumentNullException(nameof(innerInfo));
            }

            _innerInfo = innerInfo;
        }

        /// <summary>
        /// Возвращает описание предыдущего компонента, дополненное текстом текущего декоратора.
        /// </summary>
        /// <returns>Полная строка описания с учётом всех вложенных декораторов.</returns>
        public virtual string GetInfo()
        {
            return _innerInfo.GetInfo() + "; " + GetDetails();
        }

        /// <summary>
        /// Формирует текстовое описание только для текущей характеристики.
        /// </summary>
        /// <returns>Строка с данными конкретной характеристики.</returns>
        protected abstract string GetDetails();
    }
}