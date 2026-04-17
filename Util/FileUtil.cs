using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace FightKeepLLMGenerator.Util
{
    public static class FileUtil
    {
        public static string ListToCsv<T>(List<T> data, string fileName = null) where T : class
        {
            if (data == null || data.Count == 0)
                throw new ArgumentException("Data list cannot be null or empty");

            fileName = fileName ?? $"{typeof(T).Name}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, fileName);

            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                // Write header
                var header = string.Join(",", properties.Select(p => EscapeCsvField(p.Name)));
                writer.WriteLine(header);

                // Write data rows
                foreach (var item in data)
                {
                    var values = properties.Select(p => EscapeCsvField(p.GetValue(item)?.ToString() ?? string.Empty));
                    var row = string.Join(",", values);
                    writer.WriteLine(row);
                }
            }

            return filePath;
        }

        private static string EscapeCsvField(string field)
        {
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }
    }
}
