# UKOS – Ściąga Bash

## Podstawowe polecenia

| Polecenie | Opis | Przykład |
|---|---|---|
| `pwd` | Pokazuje aktualną ścieżkę. | `pwd` |
| `ls` | Wyświetla zawartość katalogu. | `ls -la` |
| `cd` | Zmienia bieżący katalog. | `cd docs/ukos` |
| `mkdir` | Tworzy katalogi. | `mkdir -p docs/ukos` |
| `touch` | Tworzy plik lub aktualizuje jego czas modyfikacji. | `touch bash.md` |
| `cp` | Kopiuje pliki. Opcja -r kopiuje katalogi. | `cp bash.md bash-backup.md` |
| `mv` | Przenosi pliki lub zmienia ich nazwy. | `mv bash-backup.md archive.md` |
| `rm` | Usuwa pliki bez przenoszenia ich do kosza. __Należy zachować ostrożność!__ | `rm archive.md` |
| `cat` | Wyświetla zawartość pliku. | `cat bash.md` |
| `clear` | Czyści ekran terminala bez usuwania historii. | `clear` |

## Przykład nav

```bash
pwd
ls -la
cd docs/ukos
cd ..
```

## Przykład pracy z plikiem

```bash
mkdir -p test
cd test
touch bash.md
cp bash.md bash-backup.md
mv bash-backup.md archive.md
cat bash.md
rm archive.md
clear
``` 