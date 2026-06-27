using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Lab07.Challenges
{
    public static class LeniwyCsvReader
    {
        public static IEnumerable<Dictionary<string, string>> CzytajWiersze(string sciezka)
        {
            using var reader = new StreamReader(sciezka);
            var headerLine = reader.ReadLine();
            if (headerLine == null) yield break;
            var headers = headerLine.Split(';');

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                if (line == null) break;
                var values = line.Split(';');
                var rec = new Dictionary<string, string>();
                for (int j = 0; j < headers.Length && j < values.Length; j++)
                    rec[headers[j].Trim()] = values[j].Trim();
                yield return rec;
            }
        }
    }

    public class CsvStreamEtl : Lab07.Patterns.EtlPipeline
    {
        public CsvStreamEtl(Microsoft.Extensions.Logging.ILogger<CsvStreamEtl> logger) : base(logger) { }

        protected override async Task<IReadOnlyList<Dictionary<string, string>>> ExtractAsync(string source, System.Threading.CancellationToken ct)
        {
            return await Task.FromResult(LeniwyCsvReader.CzytajWiersze(source).ToList());
        }

        protected override Lab07.Patterns.ImportedRecord Transform(Dictionary<string, string> raw) =>
            new(raw.GetValueOrDefault("Id", Guid.NewGuid().ToString()), 
               raw.GetValueOrDefault("Kategoria", "Nieznana"), 
               raw.ToDictionary(kv => kv.Key, kv => (object)kv.Value), 
               DateTime.UtcNow);

        public static IEnumerable<string> PrzetwarzajStrumien(IEnumerable<Dictionary<string, string>> wiersze)
        {
            foreach (var wiersz in wiersze)
                yield return JsonSerializer.Serialize(wiersz);
        }
    }
}
