# PRG1 – Ściąga .NET CLI

## Podstawowe polecenia

| Polecenie | Opis | Przykład |
|---|---|---|
| `dotnet --version` | Pokazuje aktualnie używaną wersję SDK. | `dotnet --version` |
| `dotnet --list-sdks` | Wyświetla zainstalowane wersje SDK. | `dotnet --list-sdks` |
| `dotnet new list` | Pokazuje dostępne szablony. | `dotnet new list` |
| `dotnet new console` | Tworzy aplikację konsolową. | `dotnet new console` |
| `dotnet new console -n` | Tworzy projekt o podanej nazwie. | `dotnet new console -n MyApp` |
| `dotnet restore` | Przywraca zależności projektu. | `dotnet restore` |
| `dotnet build` | Kompiluje projekt. | `dotnet build` |
| `dotnet run` | Buduje i uruchamia aplikację. | `dotnet run --project MyApp` |
| `dotnet clean` | Usuwa pliki wygenerowane podczas kompilacji. | `dotnet clean` |

## Przykład utworzenia i uruchomienia projektu

```bash
dotnet new console -n MyApp
cd MyApp
dotnet restore
dotnet build
dotnet run
dotnet clean
```