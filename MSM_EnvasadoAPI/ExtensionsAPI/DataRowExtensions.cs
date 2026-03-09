using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.ExtensionsAPI
{
    public static class DataRowExtensions
    {
        private static bool HasColumn(this HashSet<string> set, string columnName)
        {
            return set.Contains(columnName);
        }

        public static T GetValue<T>(this DataRow row, string columnName, HashSet<string> columns, T defaultValue = default)
        {
            try
            {
                if (!columns.HasColumn(columnName) || row.IsNull(columnName))
                    return defaultValue;

                object value = row[columnName];

                // Si ya es el tipo correcto
                if (value is T typedValue)
                    return typedValue;

                Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
                return (T)Convert.ChangeType(value, targetType);
            }
            catch
            {
                return defaultValue;
            }
        }

        public static string GetStringValue(this DataRow row, string columnName, HashSet<string> columns, string defaultValue = "")
        {
            if (!columns.HasColumn(columnName) || row.IsNull(columnName))
                return defaultValue;

            return row[columnName]?.ToString()?.Trim() ?? defaultValue;
        }


        public static DateTime? GetDateTimeValue(this DataRow row, string columnName, HashSet<string> columns)
        {
            if (!columns.HasColumn(columnName) || row.IsNull(columnName))
                return null;

            if (row[columnName] is DateTime dt)
                return dt;

            if (DateTime.TryParse(row[columnName]?.ToString(), out var parsed))
                return parsed;

            return null;
        }
    }
}
