using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLab6.Decorators
{
    /// <summary>
    /// Декоратор, добавляющий сотруднику сведения об учёной степени и защите диссертации.
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Уникальный ключ характеристики наличия учёной степени.
        /// </summary>
        public const string FeatureKeyName = "AcademicDegree";

        /// <summary>
        /// Получает область наук, по которой защищена диссертация.
        /// </summary>
        /// <value>Название области наук либо пустая строка, если оно не указано.</value>
        public string ScienceArea { get; }

        /// <summary>
        /// Получает тему диссертационной работы.
        /// </summary>
        /// <value>Тема диссертации либо пустая строка, если она не указана.</value>
        public string DissertationTitle { get; }

        /// <summary>
        /// Получает год защиты диссертации.
        /// </summary>
        /// <value>Год защиты от 1 до текущего года включительно либо <c>null</c>.</value>
        public int? Year { get; }

        /// <summary>
        /// Создаёт декоратор учёной степени с необязательными сведениями о диссертации.
        /// </summary>
        /// <param name="innerInfo">Предыдущее описание сотрудника.</param>
        /// <param name="scienceArea">Область наук (может быть пустой или <c>null</c>).</param>
        /// <param name="dissertationTitle">Тема диссертационной работы (может быть пустой или <c>null</c>).</param>
        /// <param name="year">Год защиты диссертации либо <c>null</c>.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="innerInfo"/> равен <c>null</c>.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если указанный год меньше 1 или больше текущего года.
        /// </exception>
        public AcademicDegree(
            IEmployeeInfo innerInfo,
            string scienceArea,
            string dissertationTitle,
            int? year)
            : base(innerInfo, FeatureKeyName)
        {
            if (year.HasValue && (year.Value < 1 || year.Value > DateTime.Today.Year))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(year),
                    "Год защиты должен быть в пределах от 1 до текущего года.");
            }

            if (scienceArea == null)
            {
                ScienceArea = string.Empty;
            }
            else
            {
                ScienceArea = scienceArea.Trim();
            }

            if (dissertationTitle == null)
            {
                DissertationTitle = string.Empty;
            }
            else
            {
                DissertationTitle = dissertationTitle.Trim();
            }

            Year = year;
        }

        /// <summary>
        /// Формирует строку о наличии учёной степени и заполненных сведениях о защите диссертации.
        /// </summary>
        /// <returns>Текст характеристики для добавления в общее описание сотрудника.</returns>
        protected override string GetDetails()
        {
            string text = "есть учёная степень";

            if (ScienceArea.Length > 0)
            {
                text = text + ", область наук: " + ScienceArea;
            }

            if (DissertationTitle.Length > 0)
            {
                text = text + ", тема диссертации: " + DissertationTitle;
            }

            if (Year.HasValue)
            {
                text = text + ", год защиты: " + Year.Value;
            }

            return text;
        }
    }
}