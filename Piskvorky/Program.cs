using System;
using System.Collections.Generic;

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
        // Začínající hráč, po opakování se střídá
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
        bool zpetDoMenu = false; // hráč stiskl Esc
        bool[,] vyherne = new bool[velikost, velikost]; // pole vítězné řady
        // Nejmenší okno, do kterého se hra vejde
        int minSirka = Math.Max(velikost * 3, 56);
        int minVyska = velikost + 10;

        Console.CursorVisible = false; // schová blikající kurzor
        Console.Clear();
        while (konec == false)
        {
            // Dokud je okno malé, hra čeká
            while (Console.WindowWidth < minSirka || Console.WindowHeight < minVyska)
            {
                Console.Clear();
                Console.WriteLine("Okno konzole je příliš malé!");
                Console.WriteLine("Potřeba: " + minSirka + " x " + minVyska);
                Console.WriteLine("Aktuálně: " + Console.WindowWidth + " x " + Console.WindowHeight);
                Console.WriteLine("Zvětšete okno a stiskněte klávesu.");
                Console.WriteLine("Esc = menu");

                if (Console.ReadKey(true).Key == ConsoleKey.Escape)
                {
                    zpetDoMenu = true;
                    konec = true;
                    break;
                }
                Console.Clear(); // smaže varování, aby nezůstalo pod plochou
            }
            if (zpetDoMenu) break;
            bool polozeno = false; // kontroluje, zda byl 

            if (protiPocitaci && hrac == 'O')
            {
                // Tah počítače, kurzor se přesune na jeho pole
                (int r, int s) tah = TahPocitace(plocha, velikost, delka);
                radek = tah.r;
                sloupec = tah.s;
                plocha[radek, sloupec] = hrac;
                zprava = "Počítač zahrál: řádek " + (radek + 1) + ", sloupec " + (sloupec + 1);
                polozeno = true;
            }
            else
            {
                VykresliPlochu(plocha, velikost, radek, sloupec, vyherne);
                Console.WriteLine("Skóre - X: " + vyhryX + ", O: " + vyhryO + ", remízy: " + remizy);
                Console.WriteLine("Na tahu je hráč " + hrac);
                Console.WriteLine("K výhře je potřeba " + delka + " v řadě");
                Console.WriteLine("Pohyb: šipky/WASD, položení: Enter/Mezerník, Esc: menu");
                Console.WriteLine(zprava);
                Console.Write("                                        \r"); // smaže starou zprávu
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
                        // Návrat do menu
                        case ConsoleKey.Escape:
                        zpetDoMenu = true;
                        konec = true;
                        break;
                }
            }

            // Vyhodnocení tahu 
            if (polozeno)
            {
                pocetTahu++;

                if (Vyhra(plocha, velikost, radek, sloupec, delka))
                {
                    OznacVyhru(plocha, velikost, radek, sloupec, delka, vyherne);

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
        if (zpetDoMenu)
        {
            hratZnovu = false; // do menu, skóre se nemění
            continue;
        }
        Console.Clear();
        VykresliPlochu(plocha, velikost, radek, sloupec, vyherne);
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

// Vykreslí plochu, pole s kurzorem je v hranatých závorkách (Navíc barevne)
static void VykresliPlochu(char[,] plocha, int velikost, int radek, int sloupec, bool[,] vyherne)
{
    Console.SetCursorPosition(0, 0); // přepisujeme od začátku, neblikne to

    for (int r = 0; r < velikost; r++)
    {
        for (int s = 0; s < velikost; s++)
        {
            string levy = " ";
            string pravy = " ";
            if (r == radek && s == sloupec)
            {
                levy = "[";
                pravy = "]";
            }

            if (vyherne[r, s])
            {
                // Vítězné pole: černý text na zeleném pozadí
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write(levy + plocha[r, s] + pravy);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow; // levá závorka
                Console.Write(levy);

                if (plocha[r, s] == 'X') Console.ForegroundColor = ConsoleColor.Cyan;
                else if (plocha[r, s] == 'O') Console.ForegroundColor = ConsoleColor.Red;
                else Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(plocha[r, s]);

                Console.ForegroundColor = ConsoleColor.Yellow; // pravá závorka
                Console.Write(pravy);
            }

            Console.ResetColor();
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

// Označí všechna pole vítězné řady
static void OznacVyhru(char[,] plocha, int velikost, int radek, int sloupec, int delka, bool[,] vyherne)
{
    // Směry: vodorovně, svisle, šikmo \, šikmo /
    int[,] smery = { { 0, 1 }, { 1, 0 }, { 1, 1 }, { 1, -1 } };

    for (int i = 0; i < 4; i++)
    {
        int posunR = smery[i, 0];
        int posunS = smery[i, 1];
        int vpred = Spocitej(plocha, velikost, radek, sloupec, posunR, posunS);
        int vzad = Spocitej(plocha, velikost, radek, sloupec, -posunR, -posunS);

        if (1 + vpred + vzad >= delka)
        {
            // k = 0 je poslední tah, záporné k je jedna strana, kladné druhá
            for (int k = -vzad; k <= vpred; k++)
            {
                vyherne[radek + k * posunR, sloupec + k * posunS] = true;
            }
        }
    }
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

// Vybírá tah počítače: vyhrát, blokovat, náhodně vedle položených znaků
static (int r, int s) TahPocitace(char[,] plocha, int velikost, int delka)
{
    // Nejdřív zkoušíme 'O' vlastní výhra, potom 'X' blokování
    char[] znaky = { 'O', 'X' };

    foreach (char znak in znaky)
    {
        for (int r = 0; r < velikost; r++)
        {
            for (int s = 0; s < velikost; s++)
            {
                if (plocha[r, s] == '.')
                {
                    plocha[r, s] = znak; // zkusíme položit znak
                    bool vyhra = Vyhra(plocha, velikost, r, s, delka);
                    plocha[r, s] = '.'; // hned vrátíme zpět

                    if (vyhra)
                    {
                        return (r, s);
                    }
                }
            }
        }
    }

    // Seznam volných polí, která sousedí s nějakým znakem
    List<(int r, int s)> kandidati = new List<(int r, int s)>();

    for (int r = 0; r < velikost; r++)
    {
        for (int s = 0; s < velikost; s++)
        {
            if (plocha[r, s] == '.' && MaSouseda(plocha, velikost, r, s))
            {
                kandidati.Add((r, s));
            }
        }
    }

    // Žádný kandidát = deska je prázdná, hrajeme do středu
    if (kandidati.Count == 0)
    {
        return (velikost / 2, velikost / 2);
    }

    return kandidati[Random.Shared.Next(kandidati.Count)];
}

// Zjistí, jestli je v okolí pole nějaký položený znak
static bool MaSouseda(char[,] plocha, int velikost, int radek, int sloupec)
{
    for (int r = radek - 1; r <= radek + 1; r++)
    {
        for (int s = sloupec - 1; s <= sloupec + 1; s++)
        {
            if (r >= 0 && r < velikost && s >= 0 && s < velikost && plocha[r, s] != '.')
            {
                return true;
            }
        }
    }

    return false;
}