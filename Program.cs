using Obiekty;

Auto auto_1 = new Auto("BMW", "M4", 250000, 50000, 2022);

Console.WriteLine($"Cena: {auto_1.Cena}");

auto_1.Prowadz();
auto_1.Prowadz();
auto_1.Zatrzymaj();

auto_1.Opisz();

auto_1.Promocja();

Console.WriteLine($"Nowa cena: {auto_1.Cena}");

int wybor;

do
{
    Console.WriteLine("\n=== SALON SAMOCHODOWY ===");
    Console.WriteLine("1. Prowadz");
    Console.WriteLine("2. Zatrzymaj");
    Console.WriteLine("3. Opisz");
    Console.WriteLine("4. Promocja");
    Console.WriteLine("5. Dodaj auto");
    Console.WriteLine("0. Wyjscie");

    Console.Write("Wybierz: ");
    wybor = int.Parse(Console.ReadLine());

    switch (wybor)
    {
        case 1:
            auto_1.Prowadz();
            break;

        case 2:
            auto_1.Zatrzymaj();
            break;

        case 3:
            auto_1.Opisz();
            break;

        case 4:
            auto_1.Promocja();
            break;

        case 5:
            auto_1 = DodajAuto();
            break;
    }

} while (wybor != 0);


Auto DodajAuto()
{
    Console.WriteLine("Podaj marke:");
    string marka = Console.ReadLine();

    Console.WriteLine("Podaj model:");
    string model = Console.ReadLine();

    Console.WriteLine("Podaj cene:");
    double cena = double.Parse(Console.ReadLine());

    Console.WriteLine("Podaj przebieg:");
    int przebieg = int.Parse(Console.ReadLine());

    Console.WriteLine("Podaj rocznik:");
    int rocznik = int.Parse(Console.ReadLine());

    Auto noweAuto = new Auto(marka, model, cena, przebieg, rocznik);

    return noweAuto;
}

using Auto;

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