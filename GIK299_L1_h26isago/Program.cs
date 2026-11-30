using System.ComponentModel.Design;

namespace GIK299_L1_h26isago;

class Program10
{
    static void Main(string[] args)
    {

        //deklaration av mina variabler
        double T;
        double V;
        double WCT;
        string Enhet;
        double Vkmh;
        string Choice;
        bool runprogram = true;


        while (runprogram == true)

        {
            Console.WriteLine("1. Beräkna Wind chill-faktor ");
            Console.WriteLine("2. Avsluta");

            Choice = (Console.ReadLine());

            switch (Choice)
            {
                case "1":
                {


                    Console.WriteLine("Då ska vi beräkna Wind chill-faktorn.");


                    Console.WriteLine("Ange en temperatur i °C: ");

                    while (true)
                    {
                        if (double.TryParse(Console.ReadLine(), out T))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Fel, testa igen och ange en siffra: ");
                        }
                    }

                    Console.WriteLine("Ange vindhastigheten? ");

                    while (true)
                    {
                        if (double.TryParse(Console.ReadLine(), out V))
                        {
                            break;

                        }
                        else
                        {
                            Console.WriteLine("Fel testa igen, ange (1) eller (2): ");
                        }


                    }

                    //frågar använderan vilken enhet som används
                    Console.WriteLine("Ange 1 om det är i km/h: ");
                    Console.WriteLine("Ange 2 om det är i m/s: ");


                    while (true)
                    {
                        Enhet = Console.ReadLine();

                        if (Enhet == "1")
                        {
                            break;
                        }
                        //ifall användaren skriver
                        else if (Enhet == "2")
                        {
                            //ändrar variabeln V till km/h istället för m/s
                            V = V * 3.6;

                            break;

                        }
                        else
                        {
                            Console.WriteLine("ogiltit svar, försök igen.");

                        }

                    }

                    WCT = 13.12
                          + 0.6215 * T
                          - 11.37 * Math.Pow(V, 0.16)
                          + 0.3965 * T * Math.Pow(V, 0.16);

                    Console.WriteLine("Temperaturen känns som " + WCT.ToString("F1") + " °C");
                    break;



                }
                case "2":
                {
                    runprogram = false;
                    Console.WriteLine("Tråkigt. Jag hade gärna visat mitt program");
                    break;
                }
                default:
                {
                    Console.WriteLine("Error. Välj (1) eller (2)");
                    break;
                }
            }
        }
    }
}