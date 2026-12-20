# WARP – Ściąga Git

## Podstawowe polecenia

| Polecenie | Opis | Przykład |
|---|---|---|
| `git clone` | Pobiera repozytorium na komputer. | `git clone URL` |
| `git status` | Pokazuje stan plików i aktualną gałąź. | `git status` |
| `git add` | Przygotowuje pliki do commita. | `git add docs/warp/git.md` |
| `git commit` | Zapisuje przygotowane zmiany. | `git commit -m "docs: add Git cheatsheet"` |
| `git push` | Wysyła commity do repozytorium zdalnego. | `git push -u origin feature/git-cheatsheet` |
| `git pull` | Pobiera i integruje zmiany. Opcja --ff-only pozwala uniknąć tworzenia dodatkowego merge commita. | `git pull --ff-only origin main` |
| `git fetch` | Pobiera informacje ze zdalnego repozytorium bez zmiany plików roboczych. | `git fetch origin` |
| `git branch` | Wyświetla lokalne gałęzie. | `git branch` |
| `git switch` | Przełącza lub tworzy gałąź z opcją -c. | `git switch -c feature/nazwa` |
| `git log` | Wyświetla historię commitów. | `git log --oneline -5` |

## Przykładowy przebieg pracy

```bash
git switch main
git pull --ff-only origin main |||/       Opcja --ff-only pozwala uniknąć tworzenia dodatkowego merge commita.
git switch -c feature/nazwa
git status
git add docs/warp/git.md
git commit -m "docs: updated meow meow meow"
git push -u origin feature/nazwa
```