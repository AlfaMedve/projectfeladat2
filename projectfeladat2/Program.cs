using System;

class Program
{
    static void Main()
    {
        Console.Title = "Gamersupps Adventure";
        Console.ForegroundColor = ConsoleColor.Cyan;

        string[] tarHely = new string[5];
        int itemIndex = 0;

        Console.WriteLine("Feladat: Szerezd meg a GamerSups Deme Cup-ot.\n");

        Console.WriteLine("Fel kelsz az ágybol? (I/N)");
        string valasz = Console.ReadLine().ToLower();

        switch (valasz)
        {
            case "i":
                Console.WriteLine("Fel keltél.");
                break;
            case "n":
                jatekVege("Nem keltél fel.");
                return;
        }

        Console.WriteLine("\nEszel valamit? (I/N)");
        valasz = Console.ReadLine().ToLower();

        if (valasz == "i")
        {
            Console.WriteLine("Ettél egy szendvicset.");
            tarHely[itemIndex++] = "Szendvics";
        }
        else if (valasz == "n")
        {
            Console.WriteLine("Nem ettél semmit.");
        }

        Console.WriteLine("\nKimész a házból? (I/N)");
        valasz = Console.ReadLine().ToLower();

        if (valasz != "i")
        {
            jatekVege("Bent maradtál.");
            return;
        }

        Console.WriteLine("Kimentél az utcára.");

        string[] helyek = { "Bolt", "Park", "Elhagyatott ház", "Sikátor" };

        for (int i = 0; i < helyek.Length; i++)
        {
            Console.WriteLine($"\nElmész ide: {helyek[i]}");

            switch (helyek[i])
            {
                case "Bolt":
                    Console.WriteLine("Találtál egy energiaitalt.");
                    tarHely[itemIndex++] = "Energiaital";
                    break;

                case "Park":
                    Console.WriteLine("Egy ember megszólít.");
                    Console.WriteLine("Elfogadod a feladatot? (I/N)");
                    valasz = Console.ReadLine().ToLower();

                    if (valasz == "i")
                    {
                        Console.WriteLine("Kaptál egy kulcsot.");
                        tarHely[itemIndex++] = "Kulcs";
                    }
                    break;

                case "Elhagyatott ház":
                    Console.WriteLine("Bemész? (I/N)");
                    valasz = Console.ReadLine().ToLower();

                    if (valasz == "i")
                    {
                        bool vanKulcs = false;

                        for (int j = 0; j < itemIndex; j++)
                        {
                            if (tarHely[j] == "Kulcs")
                            {
                                vanKulcs = true;
                            }
                        }

                        if (vanKulcs)
                        {
                            Console.WriteLine("Kinyitottál egy ládát és találtál pénzt.");
                            tarHely[itemIndex++] = "arany";
                        }
                        else if (!vanKulcs)
                        {
                            jatekVege("Nem tudtad kinyitni, csapda volt.");
                            return;
                        }
                    }
                    break;

                case "Sikátor":
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Találtál egy gyanús alakot.");
                    Console.ResetColor();

                    Console.WriteLine("Megveszed a Deme Cup-ot? (I/N)");
                    valasz = Console.ReadLine().ToLower();

                    if (valasz == "i")
                    {
                        bool vanArany = false;

                        for (int j = 0; j < itemIndex; j++)
                        {
                            if (tarHely[j] == "arany")
                            {
                                vanArany = true;
                            }
                        }

                        if (vanArany)
                        {
                            tarHely[itemIndex++] = "Deme Cup";
                            Win(tarHely, itemIndex);
                        }
                        else if (!vanArany
                            )
                        {
                            jatekVege("Nincs elég pénzed.");
                        }
                    }
                    else
                    {
                        jatekVege("Nem vetted meg.");
                    }
                    return;
            }
        }

        jatekVege("Nem találtad meg amit kerestél.");
    }

    static void jatekVege(string uzenet)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\nJáték vége: " + uzenet);
        Console.ResetColor();
    }

    static void Win(string[] tarHely, int count)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nSiker!");
        Console.WriteLine("Megszerezted a Deme Cup-ot.");

        Console.WriteLine("\nInventory:");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("- " + tarHely[i]);
        }

        Console.ResetColor();
    }
}