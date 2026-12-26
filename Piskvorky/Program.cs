using System;

Console.OutputEncoding = System.Text.Encoding.UTF8; // kvůli češtině
Console.Clear();
string again = "a";
while (again.ToLower() == "a")
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("**********************************************");
    Console.WriteLine("************** Piškvorky *********************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("************** Jan Vébr **********************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("**********************************************");

    // Vstup první hodnoty
    Console.Write("Zadejte velikost plochy (celé číslo 5-20): ");
    int velikost;
    while (!int.TryParse(Console.ReadLine(), out velikost) || velikost < 5 || velikost > 20)
    {
        Console.Write("Neplatný vstup! Zadejte velikost plochy znovu (celé číslo 5-20): ");
    }

    // Vstup další hodnoty
    Console.Write("Zadejte, kdo začíná (1 = X, 2 = O): ");
    int zacina;
    while (!int.TryParse(Console.ReadLine(), out zacina) || zacina < 1 || zacina > 2)
    {
        Console.Write("Neplatný vstup! Zadejte, kdo začíná (1 = X, 2 = O): ");
    }
    // Výběr zda budeme začínat
    char hrac = 'X';
    if (zacina == 2)
    {
        hrac = 'O'; 
    }

    // Vytvoříme 2D pole a naplníme ho tečkami
    char[,] plocha = new char[velikost, velikost];
    for (int r = 0; r < velikost; r++)
    {
        for (int s = 0; s < velikost; s++)
        {
            plocha[r, s] = '.';
        }
    }

    int delka = 5; // kolik znaků v řadě vyhrává
    if (velikost <= 6)
    {
        delka = 4;
    }

    int radek = velikost / 2; // kurzor začíná uprostřed
    int sloupec = velikost / 2;

    VykresliPlochu(plocha, velikost, radek, sloupec);

    int pocetTahu = 0;
    string zprava = "";
    bool konec = false;

    Console.CursorVisible = false; // schová blikající kurzor

    while (konec == false)
    {
        VykresliPlochu(plocha, velikost, radek, sloupec);
        Console.WriteLine("Na tahu je hráč " + hrac);
        Console.WriteLine("K výhře je potřeba " + delka + " v řadě");
        Console.WriteLine("Pohyb: šipky/WASD, položení: Enter/Mezerník");
        Console.WriteLine(zprava);
        zprava = "";

        ConsoleKey klavesa = Console.ReadKey(true).Key; // true = klávesa se nevypíše

        switch (klavesa)
        {
            // Pohyb kurzoru, podmínky hlídají okraje plochy
            case ConsoleKey.UpArrow:
            case ConsoleKey.W:
                if (radek > 0) radek--;
                break;
            case ConsoleKey.DownArrow:
            case ConsoleKey.S:
                if (radek < velikost - 1) radek++;
                break;
            case ConsoleKey.LeftArrow:
            case ConsoleKey.A:
                if (sloupec > 0) sloupec--;
                break;
            case ConsoleKey.RightArrow:
            case ConsoleKey.D:
                if (sloupec < velikost - 1) sloupec++;
                break;
        }
    }

    Console.CursorVisible = true;

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}
        //Pomocné metody 
    // Vykreslí plochu, pole s kurzorem je v hranatých závorkách
    static void VykresliPlochu(char[,] plocha, int velikost, int radek, int sloupec)
{
    Console.Clear();

    for (int r = 0; r < velikost; r++)
    {
        for (int s = 0; s < velikost; s++)
        {
            if (r == radek && s == sloupec)
            {
                Console.Write("[" + plocha[r, s] + "]");
            }
            else
            {
                Console.Write(" " + plocha[r, s] + " ");
            }
        }
        Console.WriteLine(); 
    }
}
