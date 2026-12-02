
using System;

namespace Obiekty
{
    public class Auto
    {
        public double Cena { get; set; }
        public string Model { get; set; }
        public string Marka { get; set; }
        public int Przebieg { get; set; }
        public int Rocznik { get; set; }

        private bool CzyJedzie { get; set; } = false;

        private int PrzejechaneKm { get; set; } = 0;

        public Auto(string marka, string model, double cena,
        int przebieg, int rocznik)
        {
            Marka = marka;
            Model = model;
            Cena = cena;
            Przebieg = przebieg;
            Rocznik = rocznik;
        }

        public void Prowadz()
        {
            if (CzyJedzie)
            {
                Przebieg += 100;
                PrzejechaneKm += 100;

                Console.WriteLine("Przejechales 100 km!");
            }
            else
            {
                CzyJedzie = true;

                Przebieg += 100;
                PrzejechaneKm += 100;

                Console.WriteLine("Samochod ruszyl!");
            }
        }

        public void Zatrzymaj()
        {
            if (CzyJedzie)
            {
                CzyJedzie = false;

                Console.WriteLine("Samochod zatrzymany!");
                Console.WriteLine($"Przejechales: {PrzejechaneKm} km");

                PrzejechaneKm = 0;
            }
            else
            {
                Console.WriteLine("Samochod juz stoi!");
            }
        }

        public void Opisz()
        {
            Console.WriteLine($"Marka: {Marka}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Cena: {Cena}");
            Console.WriteLine($"Przebieg: {Przebieg}");
            Console.WriteLine($"Rocznik: {Rocznik}");
        }

        public void Promocja()
        {
            Cena = Cena * 0.9;

            Console.WriteLine("Promocja -10%!");
        }
    }
}
