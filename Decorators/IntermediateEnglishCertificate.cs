using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace EmployeeLab6.Decorators
{
    /// <summary>
    /// Декоратор, добавляющий сотруднику знание английского языка на уровне Intermediate
    /// и необязательные сведения о подтверждающем сертификате.
    /// </summary>
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        /// Уникальный ключ характеристики знания английского языка уровня Intermediate.
        /// </summary>
        public const string FeatureKeyName = "EnglishIntermediate";

        /// <summary>
        /// Получает наименование подтверждающего сертификата.
        /// </summary>
        /// <value>Название сертификата либо пустая строка, если оно не указано.</value>
        public string ExaminationTitle { get; }

        /// <summary>
        /// Получает полную дату выдачи подтверждающего сертификата.
        /// </summary>
        /// <value>Дата сертификата без времени либо <c>null</c>, если дата не указана.</value>
        public DateTime? CertificateDate { get; }

        /// <summary>
        /// Получает год выдачи сертификата на основе полной даты.
        /// </summary>
        /// <value>Год выдачи либо <c>null</c>, если дата сертификата не указана.</value>
        public int? YearOfCertificate
        {
            get
            {
                if (CertificateDate.HasValue)
                {
                    return CertificateDate.Value.Year;
                }

                return null;
            }
        }

        /// <summary>
        /// Создаёт декоратор знания английского языка уровня Intermediate.
        /// </summary>
        /// <param name="innerInfo">Предыдущее описание сотрудника.</param>
        /// <param name="examinationTitle">Наименование сертификата (может быть пустым или <c>null</c>).</param>
        /// <param name="certificateDate">Дата выдачи сертификата не позднее сегодняшнего дня либо <c>null</c>.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="innerInfo"/> равен <c>null</c>.
        /// </exception>
        /// <exception cref="System.InvalidOperationException">
        /// Выбрасывается, если характеристика английского Intermediate уже добавлена сотруднику.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если указанная дата находится в будущем.
        /// </exception>
        public IntermediateEnglishCertificate(
            IEmployeeInfo innerInfo,
            string examinationTitle,
            DateTime? certificateDate)
            : base(innerInfo, FeatureKeyName)
        {
            if (innerInfo.HasFeature(FeatureKeyName))
            {
                throw new InvalidOperationException(
                    "Сотруднику уже добавлено знание английского языка уровня Intermediate.");
            }

            if (certificateDate.HasValue && certificateDate.Value.Date > DateTime.Today)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(certificateDate),
                    "Дата сертификата не может быть позже сегодняшнего дня.");
            }

            if (examinationTitle == null)
            {
                ExaminationTitle = string.Empty;
            }
            else
            {
                ExaminationTitle = examinationTitle.Trim();
            }

            if (certificateDate.HasValue)
            {
                CertificateDate = certificateDate.Value.Date;
            }
            else
            {
                CertificateDate = null;
            }
        }

        /// <summary>
        /// Формирует строку с уровнем английского языка и заполненными данными сертификата.
        /// </summary>
        /// <returns>Текст характеристики для добавления в общее описание сотрудника.</returns>
        protected override string GetDetails()
        {
            string text = "английский: Intermediate";

            if (ExaminationTitle.Length > 0)
            {
                text = text + ", сертификат: " + ExaminationTitle;
            }

            if (CertificateDate.HasValue)
            {
                string dateString = CertificateDate.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
                text = text + ", дата: " + dateString;
            }

            return text;
        }
    }
}