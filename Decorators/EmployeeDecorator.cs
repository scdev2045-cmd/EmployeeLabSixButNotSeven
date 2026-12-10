using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLab6.Decorators
{
    /// <summary>
    /// Базовый абстрактный декоратор описания сотрудника.
    /// Добавляет новую характеристику поверх уже существующего описания, не затрагивая состояние сотрудника.
    /// </summary>
    public abstract class EmployeeDecorator : IEmployeeInfo
    {
        private readonly IEmployeeInfo _innerInfo;
        private readonly string _featureKey;

        /// <summary>
        /// Получает ссылку на предыдущий компонент описания, который оборачивает данный декоратор.
        /// </summary>
        /// <value>Оборачиваемый компонент <see cref="IEmployeeInfo"/> (доступен только для чтения).</value>
        public IEmployeeInfo InnerInfo
        {
            get { return _innerInfo; }
        }

        /// <summary>
        /// Инициализирует базовый декоратор ссылкой на предыдущее описание и ключом характеристики.
        /// </summary>
        /// <param name="innerInfo">Оборачиваемый компонент описания (должность или предыдущий декоратор).</param>
        /// <param name="featureKey">Строковый ключ добавляемой характеристики.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="innerInfo"/> равен <c>null</c>.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если ключ характеристики пуст или состоит из пробелов.
        /// </exception>
        protected EmployeeDecorator(IEmployeeInfo innerInfo, string featureKey)
        {
            if (innerInfo == null)
            {
                throw new ArgumentNullException(nameof(innerInfo));
            }

            if (string.IsNullOrWhiteSpace(featureKey))
            {
                throw new ArgumentException("Ключ характеристики не может быть пустым.", nameof(featureKey));
            }

            _innerInfo = innerInfo;
            _featureKey = featureKey.Trim();
        }

        /// <summary>
        /// Получает строковый ключ характеристики, добавляемой данным декоратором.
        /// </summary>
        /// <value>Непустой идентификатор характеристики.</value>
        public string FeatureKey
        {
            get { return _featureKey; }
        }

        /// <summary>
        /// Возвращает описание предыдущего компонента, дополненное текстом текущего декоратора.
        /// </summary>
        /// <returns>Полная строка описания с учётом всех добавленных характеристик.</returns>
        public virtual string GetInfo()
        {
            return _innerInfo.GetInfo() + "; " + GetDetails();
        }

        /// <summary>
        /// Проверяет, присутствует ли характеристика с указанным ключом в текущем или вложенных декораторах.
        /// </summary>
        /// <param name="featureKey">Текстовый ключ искомой характеристики.</param>
        /// <returns>
        /// Возвращает <c>true</c>, если характеристика найдена; иначе — <c>false</c>.
        /// </returns>
        public virtual bool HasFeature(string featureKey)
        {
            if (string.IsNullOrWhiteSpace(featureKey))
            {
                return false;
            }

            if (string.Equals(_featureKey, featureKey.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return _innerInfo.HasFeature(featureKey);
        }

        /// <summary>
        /// Формирует текстовое описание только для текущей характеристики.
        /// </summary>
        /// <returns>Строка с данными конкретной характеристики.</returns>
        protected abstract string GetDetails();
    }
}