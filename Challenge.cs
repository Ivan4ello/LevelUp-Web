public class Challenge
{
    public string Text { get; set; } = "";
    public int BonusXp { get; set; }

    private static readonly List<Challenge> Liste = new()
    {
        new Challenge { Text = "30 Minuten ohne Handy draußen verbringen", BonusXp = 150},
        new Challenge { Text = "Bring jemandem einen Trick bei", BonusXp = 200},
        new Challenge { Text = "Probiere ein Hobby, das du noch nie gemacht hast", BonusXp = 250},
        new Challenge { Text = "Trainiere 45 Minuten am Stück", BonusXp = 180},
        new Challenge { Text = "Lies 20 Seiten in einem Buch", BonusXp = 120},
        new Challenge { Text = "Mach eine kurze Pause und trink ein Glass Wasser", BonusXp = 50},
        new Challenge { Text = "Übe eine schwierige Stelle 15 Minuten lang", BonusXp = 140},
        new Challenge { Text = "Teile deinen Fortschritt mit einem Freund", BonusXp = 100},
        new Challenge { Text = "Mache einen 20-minütigen Spaziergang", BonusXp = 120},
        new Challenge { Text = "Schreibe 30 Minuten lang neuen Code ohne Pause", BonusXp = 180}
    };

    public static Challenge Heute()
        {
        int index = DateTime.Today.DayOfYear % Liste.Count;
        return Liste[index];
    }
    
}