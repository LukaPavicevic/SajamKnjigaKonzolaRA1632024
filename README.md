# Sajam knjiga (OISISI Projekat)

Desktop aplikacija za upravljanje sajmom knjiga, razvijena u okviru predmeta Osnove informacionih sistema i softverskog inženjerstva (RA163/2024).

## Struktura projekta
- **KT1 (`SajamKnjigaKonzolaRA1632024`)**: Konzolna aplikacija sa CSV serijalizacijom i DAO slojem.
- **KT2 (`SajamKnjigaWPFRA1632024`)**: WPF aplikacija sa MVC arhitekturom, Observer paternom, DTO validacijom (`INotifyPropertyChanged`, `IDataErrorInfo`) i lokalizacijom (Srpski / English).

## Funkcionalnosti (KT2)
- Pregled, dodavanje, izmena i brisanje entiteta: **Posetilac**, **Autor**, **Knjiga**
- Pretraga zapisa u realnom vremenu preko Toolbar-a
- Prečice na tastaturi: `Ctrl+N` (novo), `Ctrl+E` (izmena), `Ctrl+D` (brisanje), `Ctrl+S` (čuvanje)
- Promena jezika u letu (Srpski / English)

## Pokretanje
1. Otvoriti `.sln` fajl u Visual Studio-u.
2. Postaviti `SajamKnjigaWPFRA1632024` kao **Startup Project**.
3. Pokrenuti preko `F5` (`Ctrl+F5`).
