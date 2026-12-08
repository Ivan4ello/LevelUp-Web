# LevelUp Web

Eine einfache Web-Anwendung (ASP.NET Core Minimal API, .NET 10) mit HTML, CSS und JavaScript zum Tracken von Hobbys, Sammeln von Erfahrungspunkten (XP) und Abschließen einer täglichen Challenge.

## Projektstart

1. Terminal im Ordner `LevelUp.Web` öffnen.
2. Anwendung starten:
    ```bach
    dotnet run
    ```
3. Im Browser die angezeigte Adresse öffnen (z.B. `http://localhost:5243`).

## Projektstruktur

- `Program.cs` - Backend-Server mit allen REST-API-Endpunkten und Eingabeprüfung.
- `Aktivitset.cs` - Datenmodell für Aktivitäten (`Hobby`, `Minuten`, `BonesXp`, `Datum`).
- `XpRechner.cs` - Berechnung von XP, aktuellem Level, Rang und Fortschritt zum nächsten Level.
- `Challenge.cs` - Liste der täglichen Challenges und Auswahl der heutigen Challenge.
- `Speicher.cs` - Laden und Speichern der Daten in `levelup.json`.
- `wwwroot/index.html` - Aufbau der Webseite.
- `wwwroot/style.css` - Gestaltung (Karten, Fortschrittsbalken, Knöpfe).
- `wwwroot/app.js` - Kommunikation mit dem Server (`fetch`) und Aktualisierung der Oberfläche.
- `docs/challenge.md` - Spezifikation und Akzeptanzkriteri für das Feature "Challenge des Tages".

## API-Endpunkte

- `GET /api/status` - Liefert Gesamt-XP, aktuelles Level, Rang und Fortschritt.
- `GET /api/aktivitaeten` - Gibt alle gespeicherten Aktivitäten zurück.
- `POST /api/aktivitaeten` - Fügt eine neue Aktivität hinzu (mit Server-Validierung).
- `DELETE api/aktivitaeten/{index}` - Löscht einen Eintrag anhand seines Index.
- `GET /api/challenge` - Gibt die heutige Challenge und ihren Status (`erledigt`) zurück.
- `POST /api/challenge/geschafft` - Markiert die heutige Challenge als erledigt und schreibt Bonus-XP gut (maximal einmal pro Tag). 