
Console.Write("Jakie zadanie wariacie (1-12): ");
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

    case "7":
        Zadanie7();
        break;

    case "8":
        Zadanie8();
        break;

    case "9":
        Zadanie9();
        break;

    case "10":
        Zadanie10();
        break;

    case "11":
        Zadanie11();
        break;

    case "12":
        Zadanie12();
        break;

    default:
        Console.WriteLine("chyba coś pomyliłeś");
        break;
}

void Zadanie1()
{
    Console.Write("Cześć!");
    Console.WriteLine();
    Console.WriteLine("Mam na imię Ruslan");
    Console.WriteLine("Studiuję informatykę na PJATK");
    Console.WriteLine("Chcę nauczyć się programować");
}

void Zadanie2()
{
    string imie = "Ruslan";
    int wiek = 21;
    string gra = "Death Stranding";

    Console.WriteLine("\n+--------------------------+");
    Console.WriteLine("|        WIZYTÓWKA         |");
    Console.WriteLine("+--------------------------+");
    Console.WriteLine($"| Imię: {imie,-18} |");
    Console.WriteLine($"| Wiek: {wiek,-18} |");
    Console.WriteLine($"| Gra:  {gra,-18} |");
    Console.WriteLine("+--------------------------+");
}

void Zadanie3()
{
    Console.Write("Podaj swoje imię: ");
    string imie = Console.ReadLine()!;

    Console.Write("Podaj swój ulubiony kolor: ");
    string kolor = Console.ReadLine()!;

    Console.WriteLine($"\nCześć, {imie}! Kolor {kolor} pasuje do płaszcza poszukiwacza przygód.");
}

void Zadanie4()
{
    Console.Write("Podaj swój wiek: ");
    int wiek = int.Parse(Console.ReadLine()!);

    Console.WriteLine($"Za rok będziesz mieć {wiek + 1} lat");
    Console.WriteLine($"Za pięć lat będziesz mieć {wiek + 5} lat");
}

void Zadanie5()
{
    Console.Write("Podaj liczbę kilometrów do celu: ");
    int kilometry = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj liczbę kilometrów pokonywanych dziennie: ");
    int kilometryDziennie = int.Parse(Console.ReadLine()!);

    int dni = kilometry / kilometryDziennie;

    Console.WriteLine("\n=== Podsumowanie podróży ===");
    Console.WriteLine($"Odległość: {kilometry} km");
    Console.WriteLine($"Dziennie: {kilometryDziennie} km");
    Console.WriteLine($"Czas podróży: {dni} dni");
}

void Zadanie6()
{
    Console.Write("Podaj liczbę złotych monet: ");
    int zloto = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj liczbę srebrnych monet: ");
    int srebro = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj liczbę miedzianych monet: ");
    int miedz = int.Parse(Console.ReadLine()!);

    int wartosc = zloto * 100 + srebro * 10 + miedz;

    Console.WriteLine($"\nWartość sakiewki: {wartosc} miedzianych monet");
}

void Zadanie7()
{
    Console.Write("Podaj liczbę mikstur: ");
    int mikstury = int.Parse(Console.ReadLine()!);

    int krysztaly = mikstury * 3;
    int ziola = mikstury * 2;

    Console.WriteLine("\n=== Potrzebne składniki ===");
    Console.WriteLine($"Liczba mikstur: {mikstury}");
    Console.WriteLine($"Kryształy: {krysztaly}");
    Console.WriteLine($"Zioła: {ziola}");
}

void Zadanie8()
{
    Console.Write("Podaj cenę noclegu: ");
    decimal cena = decimal.Parse(Console.ReadLine()!);

    Console.Write("Podaj liczbę nocy: ");
    int noce = int.Parse(Console.ReadLine()!);

    decimal koszt = cena * noce;

    Console.WriteLine("\n=== Rachunek ===");
    Console.WriteLine($"Cena noclegu: {cena:F2}");
    Console.WriteLine($"Liczba nocy: {noce}");
    Console.WriteLine($"Całkowity koszt: {koszt:F2}");
}

void Zadanie9()
{
    Console.Write("Podaj liczbę sekund: ");
    int sekundy = int.Parse(Console.ReadLine()!);

    int minuty = sekundy / 60;
    int pozostaleSekundy = sekundy % 60;

    Console.WriteLine($"{minuty} min i {pozostaleSekundy} sek");
}

void Zadanie10()
{
    Console.Write("Podaj liczbę złotych monet: ");
    int monety = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj liczbę bohaterów: ");
    int bohaterowie = int.Parse(Console.ReadLine()!);

    int monetyNaOsobe = monety / bohaterowie;
    int pozostaleMonety = monety % bohaterowie;

    Console.WriteLine("\n=== Podział łupu ===");
    Console.WriteLine($"Monety na osobę: {monetyNaOsobe}");
    Console.WriteLine($"Pozostałe monety: {pozostaleMonety}");
}

void Zadanie11()
{
    Console.Write("Podaj podstawowe obrażenia broni: ");
    int obrazenia = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj premię do siły: ");
    int premia = int.Parse(Console.ReadLine()!);

    int zwyklyAtak = obrazenia + premia;
    int specjalnyAtak = zwyklyAtak * 2;
    int laczneObrazenia = zwyklyAtak * 3 + specjalnyAtak;

    Console.WriteLine("\n=== Raport z walki ===");
    Console.WriteLine($"Podstawowe obrażenia: {obrazenia}");
    Console.WriteLine($"Premia do siły: {premia}");
    Console.WriteLine($"Zwykły atak: {zwyklyAtak}");
    Console.WriteLine($"Atak specjalny: {specjalnyAtak}");
    Console.WriteLine($"Łączne obrażenia: {laczneObrazenia}");
}

void Zadanie12()
{
    Console.Write("Podaj imię bohatera: ");
    string imie = Console.ReadLine()!;

    Console.Write("Podaj nazwę krainy: ");
    string kraina = Console.ReadLine()!;

    Console.Write("Podaj liczbę dni wyprawy: ");
    int dni = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj zdobyte doświadczenie: ");
    int doswiadczenie = int.Parse(Console.ReadLine()!);

    Console.Write("Podaj ilość zebranego złota: ");
    int zloto = int.Parse(Console.ReadLine()!);

    double srednieDoswiadczenie = (double)doswiadczenie / dni;
    double srednieZloto = (double)zloto / dni;

    Console.WriteLine("\n╔══════════════════════════════════════════╗");
    Console.WriteLine("║             DZIENNIK WYPRAWY             ║");
    Console.WriteLine("╠══════════════════════════════════════════╝");
    Console.WriteLine($"║ Bohater:              {imie}");
    Console.WriteLine($"║ Kraina:               {kraina}");
    Console.WriteLine($"║ Dni wyprawy:          {dni}");
    Console.WriteLine($"║ Doświadczenie:        {doswiadczenie}");
    Console.WriteLine($"║ Zdobyte złoto:        {zloto}");
    Console.WriteLine("╠══════════════════════════════════════════");
    Console.WriteLine($"║ Średnie XP dziennie:   {srednieDoswiadczenie:F2}");
    Console.WriteLine($"║ Średnie złoto:         {srednieZloto:F2}");
    Console.WriteLine("╚══════════════════════════════════════════╝");
}
