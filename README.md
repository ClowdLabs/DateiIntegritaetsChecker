# DateiIntegritaetsChecker

Ein Integritätschecker: Hashwerte von Dateien werden erstellt und gespeichert, 
und später überprüft, ob sich der Inhalt dieser Dateien verändert hat. 
Das passiert mit `SHA256.HashData`.

## Voraussetzung

.NET SDK muss installiert sein (siehe `DateiIntegritaetsChecker.csproj`, 
z.B. `<TargetFramework>net10.0</TargetFramework>`).

## Installation

1. Repo klonen: `git clone https://github.com/ClowdLabs/DateiIntegritaetsChecker.git`
2. In den Ordner wechseln: `cd DateiIntegritaetsChecker`
3. Starten: `dotnet run`

## Wie funktioniert es?

Nach dem Start erscheint ein Menü mit 3 Punkten:

1. **Baseline erstellen** – erstellt die Hashwerte der Dateien
2. **Prüfen** – prüft, ob die Dateien verändert wurden oder unverändert sind
3. **Beenden** – beendet das Programm