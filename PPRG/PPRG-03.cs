
Console.Write("Jakie zadanie wariacie (1-6): ");
string wybor = Console.ReadLine()!;

switch (wybor)
{
    case "1":
        Zadanie1();
        break;

    case "2":
        Zadanie2();
        break;

    case "3":
        Zadanie3();
        break;

    case "4":
        Zadanie4();
        break;

    case "5":
        Zadanie5();
        break;

    case "6":
        Zadanie6();
        break;

    default:
        Console.WriteLine("chyba coś pomyliłeś");
        break;
}

void Zadanie1()
{
    Console.Write("Podaj liczbę: ");
    int liczba = int.Parse(Console.ReadLine()!);

    if (liczba % 2 == 0)
    {
        Console.WriteLine("Liczba jest parzysta.");
    }
    else
    {
        Console.WriteLine("Liczba jest nieparzysta.");
    }
}

void Zadanie2()
{
    Console.Write("Podaj kierunek wyprawy: ");
    string kierunek = Console.ReadLine()!.Trim().ToLower();

    switch (kierunek)
    {
        case "północ":
            Console.WriteLine("Wyruszasz w stronę gór.");
            break;

        case "południe":
            Console.WriteLine("Wyruszasz w stronę pustyni.");
            break;

        case "wschód":
            Console.WriteLine("Wyruszasz w stronę lasu.");
            break;

        case "zachód":
            Console.WriteLine("Wyruszasz w stronę morza.");
            break;

        default:
            Console.WriteLine("Nieznany kierunek.");
            break;
    }
}

void Zadanie3()
{
    Console.Write("Podaj swój wiek: ");
    int wiek = int.Parse(Console.ReadLine()!);

    if (wiek < 0)
    {
        Console.WriteLine("Niepoprawny wiek.");
    }
    else if (wiek <= 12)
    {
        Console.WriteLine("Dziecko");
    }
    else if (wiek <= 17)
    {
        Console.WriteLine("Nastolatek");
    }
    else if (wiek <= 64)
    {
        Console.WriteLine("Osoba dorosła");
    }
    else
    {
        Console.WriteLine("Senior");
    }
}

void Zadanie4()
{
    Console.Write("Podaj punkty życia: ");
    int zycie = int.Parse(Console.ReadLine()!);

    Console.Write("Czy masz klucz? (tak/nie): ");
    bool maKlucz = Console.ReadLine()!.ToLower() == "tak";

    Console.Write("Czy znasz hasło? (tak/nie): ");
    bool znaHaslo = Console.ReadLine()!.ToLower() == "tak";

    Console.BackgroundColor = ConsoleColor.DarkBlue;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("\n=== Wejście do lochu ===");
    Console.ResetColor();

    if (zycie <= 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Bohater nie może wejść, ponieważ nie żyje.");
    }
    else if (zycie > 0 && (maKlucz || znaHaslo))
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Bohater może wejść do lochu.");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Bohater nie ma sposobu otwarcia drzwi.");
    }

    Console.ResetColor();
}

void Zadanie5()
{
    Console.Write("Podaj aktualne punkty życia: ");
    int zycie = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj obrażenia broni: ");
    int obrazenia = int.Parse(Console.ReadLine()!);

    Console.Write("Czy masz miksturę? (tak/nie): ");
    bool maMiksture = Console.ReadLine()!.ToLower() == "tak";

    Console.WriteLine("\n=== Wybierz akcję ===");
    Console.WriteLine("1. Atak");
    Console.WriteLine("2. Leczenie");
    Console.WriteLine("3. Ucieczka");

    Console.Write("Akcja: ");
    string akcja = Console.ReadLine()!;

    Console.WriteLine("\n=== Raport z walki ===");

    if (zycie <= 0)
    {
        Console.WriteLine("Przegrałeś walkę, bohater nie żyje.");
    }
    else
    {
        switch (akcja)
        {
            case "1":
                Console.WriteLine($"Zadano {obrazenia} obrażeń.");
                break;

            case "2":
                if (maMiksture)
                {
                    Console.WriteLine("Bohater używa mikstury leczenia.");
                }
                else
                {
                    Console.WriteLine("Nie masz mikstury.");
                }

                break;

            case "3":
                Console.WriteLine("Bohater ucieka z walki.");
                break;

            default:
                Console.WriteLine("Nieznana akcja.");
                break;
        }

        if (zycie < 20)
        {
            Console.WriteLine("Uwaga! Niski poziom zdrowia.");
        }
    }
}

void Zadanie6()
{
    Console.Write("Podaj imię bohatera: ");
    string imie = Console.ReadLine()!;

    Console.Write("Podaj punkty życia: ");
    int zycie = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj poziom bohatera: ");
    int poziom = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj ilość złota: ");
    int zloto = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj liczbę mikstur: ");
    int mikstury = int.Parse(Console.ReadLine()!);

    Console.Write("Czy masz mapę? (tak/nie): ");
    bool maMape = Console.ReadLine()!.ToLower() == "tak";

    Console.Write("Czy masz kompas? (tak/nie): ");
    bool maKompas = Console.ReadLine()!.ToLower() == "tak";

    bool zyje = zycie > 0;
    bool maNiskiPoziomZdrowia = zyje && zycie < 25;
    bool mozeWyruszyc = zyje && (maMape || maKompas);
    bool jestBogaty = zloto >= 100;
    bool gotowyDoWalki = zyje && mikstury > 0;

    string stan = zyje ? "Żyje" : "Nie żyje";
    string mapa = maMape ? "TAK" : "NIE";
    string kompas = maKompas ? "TAK" : "NIE";

    Console.WriteLine();

    Console.BackgroundColor = ConsoleColor.DarkBlue;
    Console.ForegroundColor = ConsoleColor.White;

    Console.WriteLine("╔══════════════════════════════════════════╗");
    Console.WriteLine("║              KARTA BOHATERA              ║");
    Console.WriteLine("╠══════════════════════════════════════════╝");

    Console.ResetColor();

    Console.WriteLine($"║ Bohater:              {imie}");
    Console.WriteLine($"║ Poziom:               {poziom}");

    if (!zyje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    else if (maNiskiPoziomZdrowia)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }

    Console.WriteLine($"║ Zdrowie:              {zycie}");
    Console.ResetColor();

    Console.WriteLine($"║ Złoto:                {zloto}");
    Console.WriteLine($"║ Mikstury:             {mikstury}");
    Console.WriteLine($"║ Ma mapę:              {mapa}");
    Console.WriteLine($"║ Ma kompas:            {kompas}");
    Console.WriteLine("╠══════════════════════════════════════════");
    Console.WriteLine($"║ Stan:                 {stan}");
    Console.WriteLine($"║ Niskie zdrowie:       {maNiskiPoziomZdrowia}");
    Console.WriteLine($"║ Może wyruszyć:        {mozeWyruszyc}");
    Console.WriteLine($"║ Jest bogaty:          {jestBogaty}");
    Console.WriteLine($"║ Gotowy do walki:      {gotowyDoWalki}");
    Console.WriteLine("╚══════════════════════════════════════════╝");

    if (!zyje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Bohater nie żyje.");
    }
    else if (maNiskiPoziomZdrowia)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Bohater jest ranny.");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Bohater jest w dobrej formie.");
    }

    Console.ResetColor();

    Console.WriteLine("\n=== Wybierz akcję ===");
    Console.WriteLine("1. Sprawdź stan");
    Console.WriteLine("2. Rozpocznij wyprawę");
    Console.WriteLine("3. Przygotuj miksturę");
    Console.WriteLine("4. Odpocznij");

    Console.Write("Akcja: ");
    string akcja = Console.ReadLine()!;

    switch (akcja)
    {
        case "1":
            Console.WriteLine($"Stan bohatera: {stan}");
            Console.WriteLine($"Punkty życia: {zycie}");
            break;

        case "2":
            if (mozeWyruszyc)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Bohater rozpoczyna wyprawę.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;

                if (!zyje)
                {
                    Console.WriteLine("Nie możesz wyruszyć, nie żyjesz.");
                }
                else
                {
                    Console.WriteLine("Nie masz mapy ani kompasu.");
                }
            }

            Console.ResetColor();
            break;

        case "3":
            if (!zyje)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Bohater nie żyje.");
            }
            else if (mikstury > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Mikstura jest gotowa do użycia.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Nie masz żadnej mikstury.");
            }

            Console.ResetColor();
            break;

        case "4":
            if (zyje)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Bohater odpoczywa.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Bohater odpoczywa już na zawsze.");
            }

            Console.ResetColor();
            break;

        default:
            Console.WriteLine("Nieznana akcja.");
            break;
    }
}
