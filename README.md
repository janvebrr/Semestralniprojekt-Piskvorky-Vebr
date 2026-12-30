# Semestrální projekt - Piškvorky Vébr

Semestrální projekt **Piškvorky** v jazyce C#

- **Autor:** Jan Vébr
- **Dokumentace, diagram, omezení, ukázky běhu a využití AI:** [Wiki projektu](https://github.com/janvebrr/Semestralniprojekt-Piskvorky-Vebr/wiki/Seminární-Práce-na-téma-Piškvorky-v-C%23)

## Hlavní funkce
- Režimy **Hráč vs. Hráč** a **Hráč vs. Počítač** (hráč je `X`, počítač `O`).
- Volitelná velikost hrací plochy **5×5 až 20×20** (4 v řadě pro `5×5-6×6`, 5 v řadě pro `7×7` a větší).
- Výběr začínajícího hráče, průběžné skóre napříč partiemi a ošetření všech číselných vstupů přes `int.TryParse`.
- Kontrola minimální velikosti okna konzole, plynulé překreslování bez blikání a návrat do menu přes `Esc`.
- Barevné odlišení znaků i kurzoru a zelené zvýraznění výherní řady.

## Ovládání
- **Menu a volba po partii:** `1-3` + `Enter`
- **Pohyb kurzoru `[ ]`:** šipky nebo `W` `A` `S` `D`
- **Položení znaku:** `Enter` nebo `Mezerník`
- **Návrat do menu během hry:** `Esc`
