
using System.Security.Cryptography;
List<string> dateien = new List<string>();
dateien.Add("test.txt");
dateien.Add("test2.txt");

List<string> ergebnisZeilen = new List<string>();
bool weiterlaufen = true;

while (weiterlaufen)
{
    Console.WriteLine("1 = Baseline erstellen, 2 = Prüfen, 3 = Beenden");
    string eingabe = Console.ReadLine();

    switch (eingabe)
    {
        case "1":
            {


                foreach (string dateiname in dateien)
                {
                    byte[] dateiInhalt = File.ReadAllBytes(dateiname);
                    byte[] hash = SHA256.HashData(dateiInhalt);
                    string hashText = Convert.ToHexString(hash);

                    ergebnisZeilen.Add(dateiname + ": " + hashText);

                }


                File.WriteAllLines("hashes.txt", ergebnisZeilen);




                break;
            }
        case "2":
            {



                string[] gespeicherteZeilen = File.ReadAllLines("hashes.txt");

                foreach (string zeile in gespeicherteZeilen)
                {
                    string[] teile = zeile.Split(':');

                    byte[] dateiInhalt2 = File.ReadAllBytes(teile[0]);
                    byte[] istHash = SHA256.HashData(dateiInhalt2);
                    string istHashText = Convert.ToHexString(istHash);

                    Console.WriteLine(teile[0] + teile[1]);
                    if (teile[1].Trim() == istHashText)
                    {
                        Console.WriteLine("OK: " + teile[0]);
                    }


                    else
                    {
                        Console.WriteLine("Verändert: " + teile[0]);
                    }



                }




                break;
            }
        case "3":
            {
                weiterlaufen = false;
                break;
            }
    }
}