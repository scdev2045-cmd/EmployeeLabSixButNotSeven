using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeLab6.Decorators
{
    /// <summary>
    /// Представляет базовый компонент описания сотрудника, содержащий только название его должности.
    /// </summary>
    public class PositionInfo : IEmployeeInfo
    {
        private readonly string _positionTitle;

        /// <summary>
        /// Инициализирует базовое описание сотрудника названием его должности.
        /// </summary>
        /// <param name="positionTitle">Непустое название должности сотрудника.</param>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если название должности пустое или состоит только из пробелов.
        /// </exception>
        public PositionInfo(string positionTitle)
        {
            if (string.IsNullOrWhiteSpace(positionTitle))
            {
                throw new ArgumentException("Название должности не может быть пустым.", nameof(positionTitle));
            }

            _positionTitle = positionTitle.Trim();
        }

        /// <summary>
        /// Возвращает название должности сотрудника без дополнительных характеристик.
        /// </summary>
        /// <returns>Строка с названием должности.</returns>
        public virtual string GetInfo()
        {
            return _positionTitle;
        }

        /// <summary>
        /// Проверяет наличие характеристики в базовом описании должности.
        /// </summary>
        /// <param name="featureKey">Текстовый ключ проверяемой характеристики.</param>
        /// <returns>Всегда возвращает <c>false</c>, так как базовое описание не содержит декораторов.</returns>
        public virtual bool HasFeature(string featureKey)
        {
            return false;
        }
    }
}