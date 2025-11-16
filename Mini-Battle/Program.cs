using System;

class Karaktar
{
    public string Namn;
    public int MaxHp;
    public int NuvarandeHp;
    public int Attackkraft;
    public int HealKraft;
    public bool RageLage = false;

    Random rng = new Random();

    public Karaktar(string namn, int maxHp, int attackkraft, int healKraft)
    {
        Namn = namn;
        MaxHp = maxHp;
        NuvarandeHp = maxHp;
        Attackkraft = attackkraft;
        HealKraft = healKraft;
    }

    public void TaSkada(int amount)
    {
        NuvarandeHp -= amount;
    }

    public void Heala()
    {
        int fore = NuvarandeHp;
        NuvarandeHp += HealKraft;
        if (NuvarandeHp > MaxHp)
            NuvarandeHp = MaxHp;

        Console.WriteLine($"{Namn} healar +{NuvarandeHp - fore} HP.");
    }

    public int BeraknaSkada()
    {
        bool crit = new Random().Next(1, 101) <= 20; // 20% chans på crit
        double multiplikator = crit ? 1.25 : 1.0;

        int skada = (int)Math.Round(Attackkraft * multiplikator);

        // ⭐ Viktigt: ENBART SPELAREN får +50% skada i Rage
        if (RageLage && Namn != "Fiende")
            skada = (int)Math.Round(skada * 1.5);

        if (crit)
            Console.Write(" (KRITISK)");

        if (RageLage && Namn != "Fiende")
            Console.Write(" [RAGE]");

        return skada;
    }

    public void Attackera(Karaktar mal)
    {
        int skada = BeraknaSkada();
        Console.WriteLine($"{Namn} attackerar {mal.Namn} och gör {skada} skada!");
        mal.TaSkada(skada);
    }

    public void KollaRage()
    {
        if (!RageLage && NuvarandeHp <= MaxHp / 2)
        {
            RageLage = true;

            // Bara spelaren ska få skadaboosten – inte fienden
            if (Namn != "Fiende")
            {
                Console.WriteLine($">>> {Namn} går in i RAGE MODE (+50% skada) <<<");
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Skriv ditt namn: ");
        string spelarNamn = Console.ReadLine();

        Karaktar spelare = new Karaktar(spelarNamn, 100, 20, 15);
        Karaktar fiende = new Karaktar("Fiende", 100, 20, 15);

        Random rng = new Random();

        Console.WriteLine("\n=== Mini-Battle: Spelare vs Fiende ===\n");

        while (spelare.NuvarandeHp > 0 && fiende.NuvarandeHp > 0)
        {
            Console.WriteLine($"{spelare.Namn}: {spelare.NuvarandeHp}/{spelare.MaxHp} HP");
            Console.WriteLine($"{fiende.Namn}: {fiende.NuvarandeHp}/{fiende.MaxHp} HP");
            Console.WriteLine("-----------------------------------------");

            // ========== SPELARENS TUR ==========
            char val;
            while (true)
            {
                Console.Write("Välj [A]ttackera / [H]eala: ");
                string input = Console.ReadLine().ToLower();

                if (input == "a" || input == "h")
                {
                    val = input[0];
                    break;
                }
                Console.WriteLine("Ogiltigt val. Försök igen.");
            }

            if (val == 'a')
                spelare.Attackera(fiende);
            else
                spelare.Heala();

            if (fiende.NuvarandeHp <= 0)
                break;

            // Rage-kontroll
            spelare.KollaRage();
            fiende.KollaRage(); // fiende får ingen skadaboost

            Console.WriteLine();

            // ========== FIENDENS TUR ==========
            bool fiendenAttackerar = rng.Next(2) == 0; // 0 = attackera, 1 = heala

            if (fiendenAttackerar)
                fiende.Attackera(spelare);
            else
                fiende.Heala();

            if (spelare.NuvarandeHp <= 0)
                break;

            Console.WriteLine();
        }

        Console.WriteLine("\n===== SPELET ÄR SLUT =====");
        if (spelare.NuvarandeHp <= 0 && fiende.NuvarandeHp <= 0)
            Console.WriteLine("Båda dog samtidigt. Oavgjort!");
        else if (spelare.NuvarandeHp <= 0)
            Console.WriteLine("Du dog. Fienden vann.");
        else
            Console.WriteLine("Fienden dog. Du vann!");

        Console.WriteLine("Tryck på valfri tangent för att avsluta...");
        Console.ReadKey();
    }
}
