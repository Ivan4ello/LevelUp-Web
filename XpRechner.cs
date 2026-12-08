public static class XpRechner
{
    public static int BerechneXp(int minuten, int bonusXp = 0)
    {
        return minuten * 10 + bonusXp; // Beispiel: 10 XP pro Minute
    }

    public static int BerechneLevel(int xp)
    {
        return xp / 500 + 1; // Beispiel: 100 XP pro Level
    }

    public static string BestimmeRang(int level)
    {
        if (level >= 10) return "Legende";
        if (level >= 5) return "Profi";
        if (level >= 2) return "Fortgeschrittener";
        return "Neuling";
    }
}