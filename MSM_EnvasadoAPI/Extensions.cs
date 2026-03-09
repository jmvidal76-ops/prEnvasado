using System;

namespace MSM_EnvasadoAPI
{
    public static class Extensions
    {
        public static DateTime KindUTC(this DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Utc)
            {
                return dt;
            }

            return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        }

        public static DateTime? KindUTC(this DateTime? dt)
        {
            if (dt == null || ((DateTime)dt).Kind == DateTimeKind.Utc)
            {
                return dt;
            }

            return (DateTime?)DateTime.SpecifyKind((DateTime)dt, DateTimeKind.Utc);
        }

        public static DateTime PrimerDiaSemana(int year, int weekOfYear, System.Globalization.CultureInfo ci)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = (int)ci.DateTimeFormat.FirstDayOfWeek - (int)jan1.DayOfWeek;
            DateTime firstWeekDay = jan1.AddDays(daysOffset);
            int firstWeek = ci.Calendar.GetWeekOfYear(jan1, ci.DateTimeFormat.CalendarWeekRule, ci.DateTimeFormat.FirstDayOfWeek);
            if ((firstWeek <= 1 || firstWeek >= 52) && daysOffset >= -3)
            {
                weekOfYear -= 1;
            }
            return firstWeekDay.AddDays(weekOfYear * 7);
        }
    }
}
