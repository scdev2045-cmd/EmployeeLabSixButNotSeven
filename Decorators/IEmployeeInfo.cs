using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLab6.Decorators
{
    /// <summary>
    /// Определяет общий интерфейс для компонента описания сотрудника и его декораторов.
    /// Позволяет расширять описание сотрудника без подмены самого объекта должности.
    /// </summary>
    public interface IEmployeeInfo
    {
        /// <summary>
        /// Возвращает текстовую информацию о должности сотрудника и всех добавленных характеристиках.
        /// </summary>
        /// <returns>Строка с названием должности и дополнительными сведениями.</returns>
        string GetInfo();

        /// <summary>
        /// Проверяет, добавлена ли в цепочку описания характеристика с указанным ключом.
        /// </summary>
        /// <param name="featureKey">Текстовый ключ проверяемой характеристики.</param>
        /// <returns>
        /// Возвращает <c>true</c>, если характеристика уже есть в цепочке; иначе — <c>false</c>.
        /// </returns>
        bool HasFeature(string featureKey);
    }
}