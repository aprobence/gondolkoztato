namespace gondolkoztato;
using System;

class Program
{
    static void Main(string[] args)
    {
        
        // 1. feladat
        int jelenlegiKor = 10;
        Console.WriteLine("Ha felcserélném a testvérem jelenlegi életkorában (két számjegyű életkor) a számokat, akkor egy évvel idősebb korának kétszeresét kapnám. Mennyi idős lehet most?\n");
        while (jelenlegiKor < 100)
        {
            int tizesek = jelenlegiKor / 10;
            int egyesek = jelenlegiKor % 10;
            int felcsereltKor = egyesek * 10 + tizesek; 
            if (felcsereltKor == 2 * (jelenlegiKor + 1))
            {
                Console.WriteLine($"A testvérem jelenlegi életkora: {jelenlegiKor} év.");
            }

            jelenlegiKor++;
        }
        
        // 2. feladat
        jelenlegiKor = 10;
        Console.WriteLine("Ha a testvérem jelenlegi életkorának számjegyeit összeadnám, majd az összeget megszoroznám kettővel, majd hozzáadnám a jelenlegi életkorához,akkor az eredmény kétszerese lenne a jelenlegi életkorának.\n");
        while (jelenlegiKor < 100)
        {
            int tizesek = jelenlegiKor / 10;
            int egyesek = jelenlegiKor % 10;
            int osszeg = tizesek + egyesek;
            if (jelenlegiKor + 2*osszeg == 2 * jelenlegiKor)
            {
                Console.WriteLine($"A testvérem jelenlegi életkora: {jelenlegiKor} év.");
            }
            jelenlegiKor++;
        }
    }
}