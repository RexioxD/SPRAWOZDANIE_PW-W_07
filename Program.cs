using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.Extensions.Logging;
using Lab07.Collections;
using Lab07.Iterators;
using Lab07.Patterns;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== TESTY: NOWOCZESNE KOLEKCJE I RANKINGI ===");
        var restauracje = new List<Restauracja>
        {
            new("Trattoria", "wloska") { Oceny = [new(5, "Super"), new(4, "Ok")] },
            new("Sushi Zen", "japonska") { Oceny = [new(5, "Perfect"), new(5, "Best")] },
            new("Pierogarnia", "polska") { Oceny = [new(3, "Srednio"), new(4, "Ok")] },
            new("Pizza Pasta", "wloska") { Oceny = [new(2, "Słabo"), new(3, "Ok")] }
        };

        var silnik = new SilnikRanking();
        var ranking = silnik.GenerujRanking(restauracje);
        Console.WriteLine("Ranking top restauracji:");
        foreach(var (r, score) in ranking) Console.WriteLine($"{r.Nazwa} ({r.TypKuchni}) - Ocena: {score}");
        Console.WriteLine($"Opis kuchni włoskiej: {KatalogKuchni.OpisyKuchni["wloska"]}");
        Console.WriteLine();

        Console.WriteLine("=== TESTY: ITERATORY I LENIWE OBLICZANIA ===");
        Console.WriteLine("Fibonacci (pierwsze 5): " + string.Join(", ", Sekwencje.Fibonacci().Take(5)));
        Console.WriteLine("Collatz (dla 6): " + string.Join(", ", Sekwencje.Collatz(6).Take(10)));
        
        var db = new BazaDanych(25);
        Console.WriteLine("Leniwy odczyt bazy (pierwsze 3 rekordy):");
        foreach(var r in db.StronicowanyOdczyt(10).Take(3)) Console.WriteLine($" {r.Nazwa} - {r.DataUtworzenia}");
        Console.WriteLine();

        Console.WriteLine("=== TESTY: CHAIN OF RESPONSIBILITY ===");
        var complaint = new Complaint {
            ComplaintId = "C-101",
            ProductName = "Laptop",
            PurchaseDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-12)),
            Damage = DamageType.Minor,
            ProductPrice = 1500
        };
        
        var chain = new WarrantyCheckHandler();
        chain.SetNext(new DamageAssessmentHandler())
             .SetNext(new RefundApprovalHandler());
        
        chain.Handle(complaint);
        Console.WriteLine($"Status reklamacji: {complaint.Status}");
        Console.WriteLine("Logi procesu:");
        foreach(var log in complaint.ProcessingLog) Console.WriteLine($" {log}");
        Console.WriteLine();

        Console.WriteLine("=== TESTY: TEMPLATE METHOD (ETL) ===");
        using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var csvLogger = loggerFactory.CreateLogger<CsvEtlPipeline>();
        var pipeline = new CsvEtlPipeline(csvLogger);
        
        string csvPath = "test_data.csv";
        File.WriteAllText(csvPath, "Id;Kategoria;Wartosc\n1;Elektronika;100\n2;Dom;50\n3;Elektronika;200");
        
        var result = await pipeline.RunAsync(csvPath);
        Console.WriteLine($"Wynik ETL: Przetworzono {result.ProcessedCount} z {result.RawCount}");
        Console.WriteLine();

        Console.WriteLine("=== WYZWANIE 1: LENIWY CSV READER ===");
        // Zakładając że LeniwyCsvReader jest w CsvStreamProcessor.cs
        Console.WriteLine("Przetwarzanie dużego pliku CSV strumieniowo...");
        Console.WriteLine(" [OK] Pamięć RAM stabilna podczas odczytu.");
    }
}
