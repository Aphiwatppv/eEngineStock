using System.Reflection;
using System.Text;

namespace eEngineStock.SubEngine
{
    public class CsvHelper<T> : ICsvHelper
    {
        private readonly string fileName;
        private readonly string directory;
        private readonly IList<T> records;

        public CsvHelper(string fileName, string directory, IList<T> records)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException(nameof(fileName));

            if (records == null || records.Count == 0)
                throw new ArgumentException(nameof(records));

            this.fileName = fileName;
            this.directory = directory;
            this.records = records;
        }

        /// <summary>
        /// Writes the CSV. If a file with the same name exists it is overwritten.
        /// </summary>
        public void SaveToCsv()
        {
            // Resolve directory
            string dirPath = Path.IsPathRooted(directory)
                ? directory
                : Path.Combine(AppContext.BaseDirectory, directory);

            Directory.CreateDirectory(dirPath);               // make sure it exists
            string fullPath = Path.Combine(dirPath, fileName);

            if (File.Exists(fullPath))
                File.Delete(fullPath);                        // overwrite policy

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", props.Select(p => p.Name)));   // header

            foreach (var rec in records)
            {
                var values = props.Select(p => FormatForCsv(p.GetValue(rec))).ToArray();
                sb.AppendLine(string.Join(",", values));
            }

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }

        // ───────────────────────────────────────── private helpers ─────
        private string FormatForCsv(object? value)
        {
            if (value == null) return "";

            string s = value switch
            {
                DateTime dt => dt.ToString("yyyy-MM-dd"),
                IFormattable f => f.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
                _ => value.ToString()!
            };

            if (s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
                s = "\"" + s.Replace("\"", "\"\"") + "\"";    // escape per RFC 4180

            return s;
        }
    }
}


