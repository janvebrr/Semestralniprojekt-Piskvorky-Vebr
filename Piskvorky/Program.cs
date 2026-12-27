using System;

Console.OutputEncoding = System.Text.Encoding.UTF8; // kvůli češtině
Console.Clear();
// Skóre se pamatuje po celou dobu behu programu
int vyhryX = 0;
int vyhryO = 0;
int remizy = 0;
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
    // Hlavní menu, přesun kvůli snadnejšímu ukončení programu
    Console.WriteLine();
    Console.WriteLine("1 = Hráč vs. Hráč");
    Console.WriteLine("2 = Hráč vs. Počítač (vy jste X, počítač je O)");
    Console.WriteLine("3 = Konec programu");
    Console.Write("Vaše volba: ");
    int volba;
    while (!int.TryParse(Console.ReadLine(), out volba) || volba < 1 || volba > 3)
    {
        Console.Write("Neplatný vstup! Zadejte 1, 2 nebo 3: ");
    }
    if (volba == 3)
    {
        break;
    }
    bool protiPocitaci = volba == 2;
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
    // Výběr, kdo začíná
    char hrac = 'X';
    if (zacina == 2)
    {
        hrac = 'O';
    }

    int delka = 5; // kolik znaků v řadě vyhrává
    if (velikost <= 6)
    {
        delka = 4;
    }

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Velikost plochy: {velikost}; Začíná hráč: {hrac}");
    Console.WriteLine("==================================");
    Console.WriteLine();
    Console.WriteLine("Stiskněte libovolnou klávesu pro start hry...");
    Console.ReadKey(true);

    bool hratZnovu = true;
    while (hratZnovu) // jeden průchod = jedna partie
    {
        // Začínající hráč, po opakování se 
        hrac = 'X';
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

        int radek = velikost / 2; // kurzor začíná uprostřed
        int sloupec = velikost / 2;
        int pocetTahu = 0;
        string zprava = "";
        string vysledek = "";
        bool konec = false;

        Console.CursorVisible = false; // schová blikající kurzor

        while (konec == false)
        {
            bool polozeno = false; // kontroluje, zda byl 

            VykresliPlochu(plocha, velikost, radek, sloupec);
            Console.WriteLine("Skóre - X: " + vyhryX + ", O: " + vyhryO + ", remízy: " + remizy);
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

                // Položení znaku
                case ConsoleKey.Enter:
                case ConsoleKey.Spacebar:
                    if (plocha[radek, sloupec] == '.')
                    {
                        plocha[radek, sloupec] = hrac;
                        polozeno = true;
                    }
                    else
                    {
                        zprava = "Toto pole je už obsazené!";
                    }
                    break;
            }

            // Vyhodnocení tahu (v dalším commitu se použije i pro počítač)
            if (polozeno)
            {
                pocetTahu++;

                if (Vyhra(plocha, velikost, radek, sloupec, delka))
                {
                    if (hrac == 'X') vyhryX++;
                    else vyhryO++;

                    vysledek = "Vyhrál hráč " + hrac + "!";
                    konec = true;
                }
                else if (pocetTahu == velikost * velikost)
                {
                    remizy++;
                    vysledek = "Remíza, plocha je plná.";
                    konec = true;
                }
                else
                {
                    // Střídání hráčů
                    if (hrac == 'X') hrac = 'O';
                    else hrac = 'X';
                }
            }
        }

        // Konec partie, kurzor zůstává na posledním tahu
        Console.CursorVisible = true;
        VykresliPlochu(plocha, velikost, radek, sloupec);
        Console.WriteLine(zprava);
        Console.WriteLine(vysledek);
        Console.WriteLine("Skóre - X: " + vyhryX + ", O: " + vyhryO + ", remízy: " + remizy);

        // Volba, jak se bude  pokračovat ve hře 
        Console.WriteLine();
        Console.WriteLine("1 = Hrát znovu (začne druhý hráč)");
        Console.WriteLine("2 = Hlavní menu");
        Console.WriteLine("3 = Konec");
        Console.Write("Vaše volba: ");
        int dalsi;
        while (!int.TryParse(Console.ReadLine(), out dalsi) || dalsi < 1 || dalsi > 3)
        {
            Console.Write("Neplatný vstup! Zadejte 1, 2 nebo 3: ");
        }

        if (dalsi == 1)
        {
            // Vystřídáme začínajícího hráče
            if (zacina == 1) zacina = 2;
            else zacina = 1;
        }
        else
        {
            hratZnovu = false; // zpět do menu
            if (dalsi == 3) again = "n"; // ukončí program
        }
    }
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

// Zjistí, jestli poslední tah vytvořil vítěznou řadu
static bool Vyhra(char[,] plocha, int velikost, int radek, int sloupec, int delka)
{
    // V každém směru sečteme obě strany a přičteme 1 za právě položený znak
    int vodorovne = 1 + Spocitej(plocha, velikost, radek, sloupec, 0, 1)
                      + Spocitej(plocha, velikost, radek, sloupec, 0, -1);
    int svisle = 1 + Spocitej(plocha, velikost, radek, sloupec, 1, 0)
                   + Spocitej(plocha, velikost, radek, sloupec, -1, 0);
    int sikmo1 = 1 + Spocitej(plocha, velikost, radek, sloupec, 1, 1)
                   + Spocitej(plocha, velikost, radek, sloupec, -1, -1);
    int sikmo2 = 1 + Spocitej(plocha, velikost, radek, sloupec, 1, -1)
                   + Spocitej(plocha, velikost, radek, sloupec, -1, 1);

    if (vodorovne >= delka || svisle >= delka || sikmo1 >= delka || sikmo2 >= delka)
    {
        return true;
    }

    return false;
}

// Spočítá stejné znaky jedním směrem (posunR a posunS určují směr)
static int Spocitej(char[,] plocha, int velikost, int radek, int sloupec, int posunR, int posunS)
{
    int pocet = 0;
    int r = radek + posunR;
    int s = sloupec + posunS;

    // Nejdřív kontrola, že jsme pořád v poli, až potom porovnání znaku
    while (r >= 0 && r < velikost && s >= 0 && s < velikost && plocha[r, s] == plocha[radek, sloupec])
    {
        pocet++;
        r = r + posunR;
        s = s + posunS;
    }

    return pocet;
}