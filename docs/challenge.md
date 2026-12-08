# Feature: Challenge des Tages

## Beschreibung 
Auf der Startseite wird eine zufällige "Challenge des Tages" mit Text und Bonus-XP angezeigt (z.B. "30 Minuten ohne Handy draußen", + 150 Bonus-XP).
Daneben gibt es einen Knopf "Geschafft!".

## Akzeptanzkriterien 
1. **Anzeige:** Beim Laden der Seite ruft der Browser `GET /api/challenge` auf und zeigt Text, Bonus-XP sowie den Knopf "Geschafft!" an.
2. **XP-Vergabe:** Nach Klick auf "Geschafft!" sendet der Browser `POST /api/challenge/geschafft`. Die Gesamt-XP steigern um die Bonus-XP der Challenge, und Status sowie Logbuch aktualisieren sich sofort.
3. **Einmal pro Tag:** Der Server prüft, ob heute (`DateTime.Today`) bereits eine Challenge abgeschlossen wurde. Bei einem zweiten Klick am selben Tag lehnt der Server die Anfrage mit HTTP 400 (`fehler`) ab, und der Knopf wird deaktiviert.
4. **Neustart-Sicherheit:** Der Abschluss wird in `levelup.json` gespeichert. Nach einem Neustart des Servers(`Ctrl + c`, `dotnet run`) bleibt der Bonus erhalten und die Challenge gilt für heute weiterhin als erledigt.

## Architekturentscheidung (Bonus-XP speichern)
- **Gewält:** **Variante 1** -Neues Feld `public int BonusXp { get; set; } = 0;` in der Klase `Aktivitaet`.
- **Begründung:** Das Datenmodell bleibt sauber, weil Bonus-XP nicht als falsche Minuten getarnt werden müssen. Alte Eintäge in `levelup.json` ohne das Feld `BonusXp` funktionieren trotzdem problemlos, da C# für `int` automatisch den Standartwert `0` setzt.