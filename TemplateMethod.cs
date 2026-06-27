using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Lab07.Patterns
{
    public record ImportedRecord(string Id, string Category, Dictionary<string, object> Data, DateTime ImportedAt);
    public record ImportResult(int RawCount, int ProcessedCount, bool Success);

    public abstract class EtlPipeline(ILogger logger)
    {
        public async Task<ImportResult> RunAsync(string source, CancellationToken ct = default)
        {
            await OnBeforeExtractAsync(source, ct);
            var rawRecords = await ExtractAsync(source, ct);
            var transformed = new List<ImportedRecord>();
            foreach (var raw in rawRecords)
            {
                var record = Transform(raw);
                if (ValidateRecord(record)) transformed.Add(record);
            }
            await LoadAsync(transformed, ct);
            await OnAfterLoadAsync(source, ct);
            return new ImportResult(rawRecords.Count, transformed.Count, true);
        }

        protected abstract Task<IReadOnlyList<Dictionary<string, string>>> ExtractAsync(string source, CancellationToken ct);
        protected abstract ImportedRecord Transform(Dictionary<string, string> raw);
        protected virtual Task OnBeforeExtractAsync(string source, CancellationToken ct) => Task.CompletedTask;
        protected virtual Task OnAfterLoadAsync(string source, CancellationToken ct) => Task.CompletedTask;
        protected virtual bool ValidateRecord(ImportedRecord record) => true;
        protected virtual Task LoadAsync(List<ImportedRecord> records, CancellationToken ct) => Task.CompletedTask;
    }

    public class CsvEtlPipeline(ILogger<CsvEtlPipeline> logger) : EtlPipeline(logger)
    {
        protected override async Task<IReadOnlyList<Dictionary<string, string>>> ExtractAsync(string source, CancellationToken ct)
        {
            var records = new List<Dictionary<string, string>>();
            var lines = await File.ReadAllLinesAsync(source, ct);
            if (lines.Length == 0) return records;
            var headers = lines[0].Split(';');
            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(';');
                var rec = new Dictionary<string, string>();
                for (int j = 0; j < headers.Length && j < values.Length; j++)
                    rec[headers[j].Trim()] = values[j].Trim();
                records.Add(rec);
            }
            return records;
        }

        protected override ImportedRecord Transform(Dictionary<string, string> raw) =>
            new(raw.GetValueOrDefault("Id", Guid.NewGuid().ToString()), 
               raw.GetValueOrDefault("Kategoria", "Nieznana"), 
               raw.ToDictionary(kv => kv.Key, kv => (object)kv.Value), 
               DateTime.UtcNow);

        protected override async Task OnAfterLoadAsync(string source, CancellationToken ct)
        {
            var archiveDir = Path.Combine(Path.GetDirectoryName(source)!, "archive");
            Directory.CreateDirectory(archiveDir);
            File.Move(source, Path.Combine(archiveDir, $"{DateTime.UtcNow:yyyyMMdd}_{Path.GetFileName(source)}"));
            await Task.CompletedTask;
        }
    }
}
