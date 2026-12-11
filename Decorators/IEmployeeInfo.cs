using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLab6.Decorators
{
    /// <summary>
    /// Определяет общий интерфейс для компонента описания сотрудника и его декораторов.
    /// Позволяет динамически добавлять неограниченное число слоёв описания без подмены объекта должности.
    /// </summary>
    public interface IEmployeeInfo
    {
        /// <summary>
        /// Возвращает текстовую информацию о должности сотрудника и всех добавленных характеристиках.
        /// </summary>
        /// <returns>Строка с названием должности и дополнительными сведениями.</returns>
        string GetInfo();
    }
}