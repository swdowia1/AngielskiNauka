using System.Globalization;
using System.Runtime.InteropServices;

namespace AngielskiNauka.Extensions
{
    public static class DateTimeExtensions
    {
        private static readonly CultureInfo PlCulture = CultureInfo.GetCultureInfo("pl-PL");
        /// <summary>
        /// Czas w strefie Warszawa
        /// </summary>
        /// <param name="utcDate"></param>
        /// <returns></returns>
        public static DateTime ToWarsawTime(this DateTime utcDate)
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                    ? "Central European Standard Time"
                    : "Europe/Warsaw");

            return TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(utcDate, DateTimeKind.Utc),
                timeZone);
        }
      
        /// <summary>
        /// Konwertuje datę z UTC na czas warszawski i formatuje w polskiej kulturze
        /// </summary>
        public static string ToWarsawPlString(
            this DateTime utcDate,
            string format = "yyyyMMdd")
        {
            return utcDate
                .ToWarsawTime()
                .ToString(format, PlCulture);
        }
        public static string ToWarsawPlStringNameDay(this DateTime utcDate)
        {
            return utcDate.ToWarsawPlString("yyyyMMdd dddd");
        }
        public static string ToWarsawString(
            this DateTime utcDate,
            string format = "yyyy-MM-dd HH:mm")
        {
            return utcDate
                .ToWarsawTime()
                .ToString(format);
        }
        /// <summary>
        /// Względny opis daty liczony w dniach kalendarzowych czasu warszawskiego
        /// </summary>
        /// <param name="utcDate">Data w UTC</param>
        /// <param name="utcNow">Bieżący czas w UTC (opcjonalnie, np. do testów)</param>
        public static string ToWarsawRelativeString(
            this DateTime utcDate,
            DateTime? utcNow = null)
        {
            var date = utcDate.ToWarsawTime().Date;
            var today = (utcNow ?? DateTime.UtcNow).ToWarsawTime().Date;
            var days = (today - date).Days;

            return days switch
            {
                < 0 => utcDate.ToWarsawString(), // data z przyszłości
                0 => "dzisiaj",
                1 => "wczoraj",
                2 => "przedwczoraj",
                <= 7 => $"{days} dni wcześniej",
                _ => "ponad tydzień wcześniej"
            };
        }
    }
}
