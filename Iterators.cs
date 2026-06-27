using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab07.Iterators
{
    public static class Sekwencje
    {
        public static IEnumerable<long> Fibonacci()
        {
            long a = 0, b = 1;
            while (true)
            {
                yield return a;
                (a, b) = (b, a + b);
            }
        }

        public static IEnumerable<int> Zakres(int start, int koniec, int krok = 1)
        {
            for (int i = start; i < koniec; i += krok)
                yield return i;
        }

        public static IEnumerable<int> Collatz(int n)
        {
            while (true)
            {
                yield return n;
                if (n == 1) yield break;
                n = n % 2 == 0 ? n / 2 : 3 * n + 1;
            }
        }
    }

    public record Rekord(int Id, string Nazwa, DateTime DataUtworzenia);

    public class BazaDanych(int liczbaRekordow)
    {
        private readonly List<Rekord> _dane = Enumerable.Range(1, liczbaRekordow)
            .Select(i => new Rekord(i, $"Element-{i:D4}", DateTime.Today.AddDays(-i)))
            .ToList();

        private List<Rekord> PobierzStrone(int offset, int limit)
        {
            Console.WriteLine($" [DB] Pobieranie rekordow {offset}..{offset + limit}");
            return _dane.Skip(offset).Take(limit).ToList();
        }

        public IEnumerable<Rekord> StronicowanyOdczyt(int rozmiarStrony = 10)
        {
            int offset = 0;
            while (true)
            {
                var strona = PobierzStrone(offset, rozmiarStrony);
                if (strona.Count == 0) yield break;
                foreach (var rekord in strona)
                    yield return rekord;
                offset += rozmiarStrony;
            }
        }
    }
}
