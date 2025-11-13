using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace konsolowaGraZgadywanieLiczb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Losowanie();
            Kontynuacja();
        }
        static void Losowanie()
        {
            Random random = new Random();
            int liczba = random.Next(1, 101);
            Console.WriteLine("Spróbuj zgadnąć liczbę od 1 do 100");
            int zgadywanie = int.Parse(Console.ReadLine());

            while (zgadywanie != liczba)
            {
                if (zgadywanie > liczba)
                {
                    Console.WriteLine("Liczba jest mniejsza!");
                }
                else if (zgadywanie < liczba)
                {
                    Console.WriteLine("Liczba jest większa");
                }
                zgadywanie = int.Parse(Console.ReadLine());
            }

            if (zgadywanie == liczba)
            {
                Console.WriteLine("Brawo, udało Ci się! Liczba to: " + liczba);
            }
        }

        static void Kontynuacja()
        {
            Console.WriteLine("Czy chcesz kontynuować grę? Tak (1)/Nie (2)");
            int czyKontynuowac = int.Parse(Console.ReadLine());

            while (czyKontynuowac == 1)
            {
                Losowanie();
                Console.WriteLine("Czy chcesz kontynuować grę? Tak (1)/Nie (2)");
                czyKontynuowac = int.Parse(Console.ReadLine());
            }
            if (czyKontynuowac == 2)
            {
                Console.WriteLine("Dziękuję za grę");
            }
        }




    }
}
