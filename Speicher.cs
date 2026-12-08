using System.Text.Json;

public static class Speicher
{
    private const string Datei = "levelup.json";
    public static List<Aktivitaet> Aktivitaeten { get; private set; } = new List<Aktivitaet>();

    public static void Laden()
    {
        if (!File.Exists(Datei)) return;
        try
        {
            string json = File.ReadAllText(Datei);
            Aktivitaeten = JsonSerializer.Deserialize<List<Aktivitaet>>(json) ?? new List<Aktivitaet>();
        }
        catch (JsonException)
        {
            Console.WriteLine("levelup.json ist kaputt - starte mit leerer Liste");
        }
    }

    public static void Speichern()
    {
       JsonSerializerOptions optionen = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(Datei, JsonSerializer.Serialize(Aktivitaeten, optionen));
    }
}