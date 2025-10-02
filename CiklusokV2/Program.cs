using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Random rnd = new Random();
        List<int> szamok = new List<int>();

        for (int i = 0; i < 50; i++)
        {
            int szam = rnd.Next(1, 101);
            szamok.Add(szam);
        }

        Console.WriteLine("Generált számok:");
        for (int i = 0; i < szamok.Count; i++)
        {
            Console.Write(szamok[i]);
            if (i < szamok.Count - 1)
                Console.Write(", ");
        }
        Console.WriteLine("\n");

        int osszeg = 0;
        int max = szamok[0];
        int min = szamok[0];
        bool vanKisebb5 = false;
        int nagyobb90Db = 0;
        List<int> nagyobb90Lista = new List<int>();

        for (int i = 0; i < szamok.Count; i++)
        {
            int szam = szamok[i];
            osszeg += szam;

            if (szam > max)
                max = szam;

            if (szam < min)
                min = szam;

            if (szam < 5)
                vanKisebb5 = true;

            if (szam > 90)
            {
                nagyobb90Db++;
                nagyobb90Lista.Add(szam);
            }
        }

        double atlag = (double)osszeg / szamok.Count;

        Console.WriteLine($"a számok összege: {osszeg}");
        Console.WriteLine($"átlag: {atlag:F2}");
        Console.WriteLine($"legnagyobb érték: {max}");
        Console.WriteLine($"legkisebb érték: {min}");
        Console.WriteLine($"van-e 5-nél kisebb szám? {(vanKisebb5 ? "van" : "nincs")}");
        Console.WriteLine($"90-nél nagyobb számok száma: {nagyobb90Db}");

        if (nagyobb90Db > 0)
        {
            Console.WriteLine("90-nél nagyobb számok:");
            for (int i = 0; i < nagyobb90Lista.Count; i++)
            {
                Console.Write(nagyobb90Lista[i]);
                if (i < nagyobb90Lista.Count - 1)
                    Console.Write(", ");
            }
            Console.WriteLine();
        }
    }
}