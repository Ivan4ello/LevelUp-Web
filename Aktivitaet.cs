public class Aktivitaet
{
    public string Hobby { get; set; } = "";
    public int Minuten { get; set; }
    public int BonusXp {get; set;} = 0;
    public DateTime Datum { get; set; } = DateTime.Now;
}