using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class CsvRecord
{
    private readonly char delimiter;
    private readonly bool hasHeaders;
    private readonly string[] headers;

    public CsvRecord(char delimiter = ',', bool hasHeaders = false, string[] headers = null)
    {
        this.delimiter = delimiter;
        this.hasHeaders = hasHeaders;
        this.headers = headers;
    }

    public List<List<object>> Parse(string csvLine)
    {
        var records = new List<List<object>>();
        var currentRecord = new List<object>();
        var currentField = new StringBuilder();
        bool inQuotes = false;
        bool escapeNextChar = false;

        for (int i = 0; i < csvLine.Length; i++)
        {
            char c = csvLine[i];

            if (escapeNextChar)
            {
                currentField.Append(c);
                escapeNextChar = false;
                continue;
            }

            switch (c)
            {
                case '\\':
                    escapeNextChar = true;
                    break;

                case '"':
                    if (inQuotes && i < csvLine.Length - 1 && csvLine[i + 1] == '"')
                    {                      
                        currentField.Append('"');
                        i++; 
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                    break;

                default:
                    if (c == delimiter && !inQuotes)
                    {
                        currentRecord.Add(ConvertField(currentField.ToString()));
                        currentField.Clear();
                    }
                    else
                    {
                        currentField.Append(c);
                    }
                    break;
            }
        }

        currentRecord.Add(ConvertField(currentField.ToString()));
        records.Add(currentRecord);

        return records;
    }

    private object ConvertField(string field)
    {
        if (string.IsNullOrWhiteSpace(field))
            return null;

        if (int.TryParse(field, out int intValue))
            return intValue;
        if (decimal.TryParse(field, out decimal decimalValue))
            return decimalValue;
        if (double.TryParse(field, out double doubleValue))
            return doubleValue;

        return field;
    }
}

namespace CSV_Line_Parser_with_Quotes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CSV Parser");
            Console.WriteLine("Enter your CSV line (include quoted fields containing commas):");
            string csvLine = Console.ReadLine();

            Console.Write("Enter delimiter character (default is comma): ");
            char delimiter = Console.ReadLine().FirstOrDefault();
            if (delimiter == '\0')
                delimiter = ',';

            var parser = new CsvRecord(delimiter);
            var result = parser.Parse(csvLine);

            Console.WriteLine("\nParsed Results:");
            foreach (var record in result)
            {
                Console.WriteLine($"Field count: {record.Count}");
                for (int i = 0; i < record.Count; i++)
                {
                    Console.WriteLine($"[{i}] {record[i]} ({record[i]?.GetType().Name ?? "null"})");
                }
            }
        }
    }
}
