using Microsoft.AspNetCore.Http.HttpResults;

Speicher.Laden();

WebApplication app = WebApplication.CreateBuilder(args).Build();
app.UseDefaultFiles();  // liefert wwwroot/index.html aus
app.UseStaticFiles();   // liefert HTML, CSS, JS aus dem Ordner wwwroot

app.MapGet("/api/aktivitaeten", () => Speicher.Aktivitaeten);

app.MapGet("/api/status", () =>
{
    int xp = Speicher.Aktivitaeten.Sum(a => XpRechner.BerechneXp(a.Minuten, a.BonusXp));
    int level = XpRechner.BerechneLevel(xp);
    return Results.Ok(new
    {
        gesamtXp = xp,
        level = level,
        rang = XpRechner.BestimmeRang(level),
        fortschritt = xp % 500 / 5,
        bisZumNaechstenLevel = 500 - (xp % 500)
    });
});


app.MapPost("/api/aktivitaeten", (NeueAktivitaet eingabe) =>
{   
    if (string.IsNullOrWhiteSpace(eingabe.Hobby) || eingabe.Hobby.Length > 30)
        return Results.BadRequest(new {fehler = "Hobby: 1 bis 30 Zeichen"});
    if (eingabe.Minuten < 1 || eingabe.Minuten > 600)
        return Results.BadRequest(new {fehler = "Minuten: 1 bis 600"});

    Aktivitaet neu = new Aktivitaet
    {
        Hobby = eingabe.Hobby.Trim(),
        Minuten = eingabe.Minuten,
        Datum = DateTime.Now
    };
    Speicher.Aktivitaeten.Add(neu);
    Speicher.Speichern();
    return Results.Ok(neu);
});
app.MapDelete("/api/aktivitaeten/{index}", (int index) =>
{
    if (index < 0 || index >= Speicher.Aktivitaeten.Count)
        return Results.NotFound(new {fehler = "Index ungültig"});

    Speicher.Aktivitaeten.RemoveAt(index);
    Speicher.Speichern();
    return Results.Ok();
});
app.MapGet("/api/challenge", () =>
{
    var heute = Challenge.Heute();
    bool erledigt = Speicher.Aktivitaeten.Any(a => a.BonusXp > 0 && a.Datum.Date == DateTime.Today);
    return Results.Ok(new { text = heute.Text, bonusXp = heute.BonusXp, erledigt });
});

app.MapPost("/api/challenge/geschafft", () =>
{
    bool erledigt = Speicher.Aktivitaeten.Any(a => a.BonusXp > 0 && a.Datum.Date == DateTime.Today);
    if (erledigt)
    {
        return Results.BadRequest(new { fehler = "Challenge wurde heute schon erledigt!"});
    }

    var heute = Challenge.Heute();
    Speicher.Aktivitaeten.Add(new Aktivitaet
    {
        Hobby = $"Challenge: {heute.Text}",
        Minuten = 0,
        BonusXp = heute.BonusXp,
        Datum = DateTime.Now
    });

    Speicher.Speichern();
    return Results.Ok(new { text = heute.Text, bonusXp = heute.BonusXp });
});

app.MapGet("/api/statistik", () =>
{
    var nurHobbys = Speicher.Aktivitaeten.Where(a => a.Minuten > 0).ToList();
    int gesamtMinuten = nurHobbys.Sum(a => a.Minuten);

    var topGruppe = nurHobbys 
        .GroupBy(a => a.Hobby.Trim(), StringComparer.OrdinalIgnoreCase)
        .Select(g => new {Hobby = g.First().Hobby.Trim(), Minuten = g.Sum(x => x.Minuten) })
        .OrderByDescending(x => x.Minuten)
        .FirstOrDefault();
    return Results.Ok(new
    {
        gesamtMinuten,
        topHobby = topGruppe?.Hobby ?? "Noch keine Daten",
        topMinuten = topGruppe?.Minuten ?? 0
    });
});

app.Run();

record NeueAktivitaet(string Hobby, int Minuten);
