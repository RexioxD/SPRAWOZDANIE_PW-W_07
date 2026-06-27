using System;
using System.Collections.Generic;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Linq;

namespace Lab07.Collections
{
    public record Danie(string Nazwa, decimal Cena, string Typ, string[] Alergeny);

    public class Restauracja(string nazwa, string typKuchni)
    {
        public string Nazwa { get; } = nazwa;
        public string TypKuchni { get; } = typKuchni;
        public List<Danie> Menu { get; init; } = [];
        public List<Ocena> Oceny { get; init; } = [];
        public double SredniaOcen => Oceny.Count > 0 ? Oceny.Average(o => o.Gwiazdki) : 0;
    }

    public record Ocena(int Gwiazdki, string Komentarz);

    public static class KatalogKuchni
    {
        public static readonly FrozenDictionary<string, string> OpisyKuchni = 
            new Dictionary<string, string>
            {
                ["wloska"] = "Makarony, pizze, risotta",
                ["japonska"] = "Sushi, ramen, tempura",
                ["polska"] = "Pierogi, bigos, zurek"
            }.ToFrozenDictionary();

        public static readonly FrozenSet<string> Alergeny = 
            new HashSet<string> { "gluten", "laktoza", "orzechy", "jajka", "ryba" }.ToFrozenSet();
    }

    public class SilnikRanking
    {
        public List<(Restauracja, double)> GenerujRanking(List<Restauracja> restauracje)
        {
            var kolejka = new PriorityQueue<Restauracja, double>();
            foreach (var r in restauracje)
                kolejka.Enqueue(r, -r.SredniaOcen);

            var ranking = new List<(Restauracja, double)>();
            while (kolejka.Count > 0 && ranking.Count < 5)
            {
                if (kolejka.TryDequeue(out var r, out double negWynik))
                    ranking.Add((r, -negWynik));
            }
            return ranking;
        }
    }

    public class MenuNiezmienne
    {
        public ImmutableArray<Danie> Dania { get; init; }
    }
}
