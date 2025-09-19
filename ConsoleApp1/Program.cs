using System;
namespace ConsoleApp1
{
    
    class Alkalmazott
    {
        //private adattagok
        private string  nev { get; set;}
        private int fizetes { get; set; }



        public Alkalmazott(string nev, int fizetes)
        {
            this.nev = nev;
            this.fizetes = fizetes;
        }

        
        public void fizetesEmeles(int osszeg)
        {
            fizetes += osszeg;
        }

        public string adatok()
        {
            return $"név: {nev}, fizetés: {fizetes}";
        }

        public double ado()
        {
            return fizetes * 0.16;
        }

        public bool NagyobbMint(Alkalmazott masik)
        {
            return this.fizetes > masik.fizetes;
        }
    }
    internal class Program
    {
         static void Main(string[] args)
         {
            Alkalmazott[] alkalmazottak = new Alkalmazott[2];

            for (int i = 0;i < alkalmazottak.Length; i++)
            {
                Console.WriteLine($"adja meg az {i+1}. alkalmazott nevet");
                string nev = Console.ReadLine();
                Console.WriteLine($"adja meg a {nev} fizeteset");
                int fizetes = int.Parse(Console.ReadLine());

                alkalmazottak[i] = new Alkalmazott(nev, fizetes);
            }



            //Átlag fizetés
            double atlagFizetes = 0;
            foreach (var Alkalmazot in alkalmazottak)
            {
                atlagFizetes += Alkalmazot.getFizetes();
            }

            atlagFizetes /= alkalmazottak.Length;
            Console.WriteLine($"Átlagfizu: {atlagFizetes}");

         }
    }
}
