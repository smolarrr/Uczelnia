Plik yml znajduje się w katalogu domowym repozytorium :>>

# Continuous Integration

Projekt korzysta z .NET (wersja SDK: X.X) oraz GitHub Actions.

Workflow uruchamia się przy pushu i pull requeście do gałęzi `main`. Sprawdza strukturę repozytorium i plik README, pobiera zależności, kompiluje i publikuje aplikację.

Artefakt `app-<sha>` jest przechowywany przez 7 dni.

Logi oraz artefakty można znaleźć w zakładce Actions na GitHubie, wybierając odpowiednie uruchomienie workflow.