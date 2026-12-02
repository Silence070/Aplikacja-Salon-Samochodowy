
using System;
using Obiekty;

Auto auto_1 = new Auto("BMW", "M4", 250000, 50000, 2022);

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
    wybor = int.Parse(Console.ReadLine() ?? "0");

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

        case 0:
            Console.WriteLine("Koniec programu!");
            break;

        default:
            Console.WriteLine("Nie ma takiej opcji!");
            break;
    }

} while (wybor != 0);


Auto DodajAuto()
{
    Console.WriteLine("\n--- DODAWANIE AUTA ---");

    Console.WriteLine("Podaj marke:");
    string marka = Console.ReadLine() ?? "";

    Console.WriteLine("Podaj model:");
    string model = Console.ReadLine() ?? "";

    Console.WriteLine("Podaj cene:");
    double cena = double.Parse(Console.ReadLine() ?? "0");

    Console.WriteLine("Podaj przebieg:");
    int przebieg = int.Parse(Console.ReadLine() ?? "0");

    Console.WriteLine("Podaj rocznik:");
    int rocznik = int.Parse(Console.ReadLine() ?? "0");

    Auto noweAuto = new Auto(marka, model, cena, przebieg, rocznik);

    Console.WriteLine("Dodano samochod!");

    return noweAuto;
}
