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
    string imie = "Ruslan";
    char symbol = '$';
    int poziom = 1;
    int zloto = 0;
    double wagaPlecaka = 0.3;
    bool maMape = false;

    Console.WriteLine("\n=== Ekwipunek ===");
    Console.WriteLine($"Imie: {imie}");
    Console.WriteLine($"Symbol: {symbol}");
    Console.WriteLine($"Poziom: {poziom}");
    Console.WriteLine($"Zloto: {zloto}");
    Console.WriteLine($"Waga plecaka: {wagaPlecaka}");
    Console.WriteLine($"Ma mapę: {maMape}");

    poziom = 2;
    zloto = 100;

    Console.WriteLine("=== Ekwipunek po zmianach ===");
    Console.WriteLine($"Imie: {imie}");
    Console.WriteLine($"Symbol: {symbol}");
    Console.WriteLine($"Poziom: {poziom}");
    Console.WriteLine($"Zloto: {zloto}");
    Console.WriteLine($"Waga plecaka: {wagaPlecaka}");
    Console.WriteLine($"Ma mapę: {maMape}");
}
void Zadanie2()
{
    int doswiadczenie = 0;
    int zloto = 50;
    int numerTreningu = 1;

    Console.WriteLine($"\n=== Stan początkowy ===");
    Console.WriteLine($"Doświadczenie: {doswiadczenie}");
    Console.WriteLine($"Złoto: {zloto}");
    Console.WriteLine($"Numer treningu: {numerTreningu}");

    doswiadczenie += 25;
    doswiadczenie *= 2;
    zloto -= 8;
    zloto += 15;
    numerTreningu++;

    Console.WriteLine($"=== Stan po zmianach ===");
    Console.WriteLine($"Doświadczenie: {doswiadczenie}");
    Console.WriteLine($"Złoto: {zloto}");
    Console.WriteLine($"Numer treningu: {numerTreningu}");
}

void Zadanie3()
{
    Console.Write("\nPodaj liczbę racji: ");
    int racje = int.Parse(Console.ReadLine()!);
    Console.Write("Podaj liczbę członków: ");
    int czlonkowie = int.Parse(Console.ReadLine()!);
    Console.Write("Podaj liczbę dni wyprawy: ");
    int dniWyprawy = int.Parse(Console.ReadLine()!);

    Console.WriteLine($" Kady członek drużyny otrzyma {racje / czlonkowie} racji");
    Console.WriteLine($"Po podziale zostanie {racje % czlonkowie} racji");
    Console.WriteLine($"Dziennie na drużynę przypadnie {racje / dniWyprawy} racji");
    Console.WriteLine($"Średnio dziennie przypadnie {racje / czlonkowie / dniWyprawy} racji na osobę");
}

void Zadanie4()
{
    Console.WriteLine("\nPodaj liczbę zycia: ");
    int zycie = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Podaj liczbę mikstur: ");
    int mikstury = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Czy masz klucz? (tak/nie): ");
    bool maKlucz = Console.ReadLine()!.ToLower() == "tak";
    Console.WriteLine("Czy masz mapę? (tak/nie): ");
    bool maMape =  Console.ReadLine()!.ToLower() == "tak";

    bool zyje = zycie > 0;
    bool maPelneZdrowie = zycie == 100;
    bool maZaopatrzenie = mikstury > 0;
    bool maPrzedmiotNawigazyjny = maKlucz || maMape;
    bool gotowyDoWyprawy = zyje && maPelneZdrowie && maZaopatrzenie && maPrzedmiotNawigazyjny;

    Console.WriteLine($"\n=== Stan postaci ===");
    Console.WriteLine($"Żyje: {zyje}");
    Console.WriteLine($"Wymaga leczenia {!maPelneZdrowie}");
    Console.WriteLine($"Ma zaopatrzenie: {maZaopatrzenie}");
    Console.WriteLine($"Ma klucz lub mapę: {maPrzedmiotNawigazyjny}");
    Console.WriteLine($"Gotowy do wyprawy: {gotowyDoWyprawy}");
}

void Zadanie5()
{
    Console.WriteLine("Podaj imię bohatera: ");
    string imie = Console.ReadLine()!;
    Console.WriteLine("Podaj maksymalne punkty życia: ");
    int maxZycie = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Podaj aktualne punkty życia: ");
    int aktualneZycie = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Podaj podstawowe obrażenia broni");
    int obrazenia = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Podaj premię do siły: ");
    int premia = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Podaj mnożnik ataku spejcalnego: ");
    double mnoznik = double.Parse(Console.ReadLine()!);
    Console.WriteLine("Podaj liczbę wykonywanych zwykłych ataków: ");
    int liczbaAtakow = int.Parse(Console.ReadLine()!);

    Console.WriteLine($"\n=== Raport z walki ===");
    Console.WriteLine($"Bohater: {imie}");
    Console.WriteLine($"Zdrowie: {aktualneZycie}/{maxZycie} {(aktualneZycie / (double)maxZycie * 100):F2}%");
    Console.WriteLine($"Żyje: {aktualneZycie > 0} ");
    Console.WriteLine($"Pełne zdrowie: {aktualneZycie == maxZycie}");
}

void Zadanie6()
{
    const double MaxWagaPlecaka = 30.0;

    Console.Write("Podaj imię bohatera: ");
    string imie = Console.ReadLine()!;
    Console.Write("Podaj klasę bohatera: ");
    string Klasa = Console.ReadLine()!;
    Console.Write("Podaj maksymalne punkty życia: ");
    int maxZdrowie = int.Parse(Console.ReadLine()!);
    Console.Write("Podaj aktualne punkty życia: ");
    int zdrowie = int.Parse(Console.ReadLine()!);
    Console.Write("Podaj podstawowe obrażenia broni: ");
    int obrazenia = int.Parse(Console.ReadLine()!);
    Console.Write("Podaj mnożnik ataku specjalnego: ");
    double mnoznikAtaku = double.Parse(Console.ReadLine()!);
    Console.Write("Podaj wagę ekwipunku: ");
    double wagaEkwipunku = double.Parse(Console.ReadLine()!);
    Console.Write("Podaj ilość doświadczenia: ");
    decimal doswiadczenie = decimal.Parse(Console.ReadLine()!);
    Console.Write("Czy bohater ma tarczę? (tak/nie): ");
    bool maTarcze = Console.ReadLine()!.Trim().ToLower() == "tak";

    if (zdrowie <= 0)
    {
        Console.WriteLine("Maksymalne zdrowie musi być większe od zera, umierasz powoli w mękach");
        return;
    }

    double obrazeniaSpecjalne = obrazenia * mnoznikAtaku;
    double procentZdrowia = (double)zdrowie / maxZdrowie * 100;
    double wolneMiejsce = MaxWagaPlecaka - wagaEkwipunku;

    bool maPelneZdrowie = zdrowie == maxZdrowie;
    bool mozeWyruszyc = wolneMiejsce >= 0 && (maTarcze || obrazenia > 0);


    Console.WriteLine("\n╔══════════════════════════════════════════╗");
    Console.WriteLine("║              KARTA POSTACI               ║");
    Console.WriteLine("╠══════════════════════════════════════════╝");
    Console.WriteLine($"║ Bohater:              {imie}");
    Console.WriteLine($"║ Symbol klasy:         {Klasa}");
    Console.WriteLine($"║ Zdrowie:              {zdrowie}/{maxZdrowie}");
    Console.WriteLine($"║ Procent zdrowia:      {procentZdrowia:F2}% ");
    Console.WriteLine($"║ Obrażenia całkowite:  {obrazenia}");
    Console.WriteLine($"║ Obrażenia specjalne:  {obrazeniaSpecjalne:F2}");
    Console.WriteLine($"║ Wolne miejsce:        {wolneMiejsce:F2} kg");
    Console.WriteLine($"║ Doświadczenie:        {doswiadczenie:F2}");
    Console.WriteLine("╠══════════════════════════════════════════");
    Console.WriteLine($"║ Ma pełne zdrowie:     {maPelneZdrowie}");
    Console.WriteLine($"║ Ma aktywną tarczę:    {maTarcze}");
    Console.WriteLine($"║ Może wyruszyć:        {mozeWyruszyc}");
    Console.WriteLine("╚══════════════════════════════════════════╝");
}