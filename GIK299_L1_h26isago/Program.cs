using System.ComponentModel.Design;

namespace GIK299_L1_h26isago;

class Program10
{
    static void Main(string[] args)
    {

        //deklaration av mina variabler
        double t;
        double v;
        double wct;
        string enhet;
        string userInput;
        string valueWtc;
        bool runProgram = true;
        while (runProgram == true)

        {     // Användaren får en meny
            Console.WriteLine("1. Beräkna Wind chill-faktor ");
            Console.WriteLine("2. Avsluta");

            // användarens svar sparas som en variabel
            userInput = (Console.ReadLine());

            // en switch för att styra vilket case som ska köras
            // om användaren inte skriver 1 eller 2 så går den vidare till def
            switch (userInput)
            {
                case "1":
                {


                    Console.WriteLine("Då ska vi beräkna Wind chill-faktorn.");


                    Console.WriteLine("Ange en temperatur i °C: ");

                    while (true)
                    {
                        if (double.TryParse(Console.ReadLine(), out t))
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
                        if (double.TryParse(Console.ReadLine(), out v))
                        {
                            break;

                        }
                        else
                        {
                            Console.WriteLine("Fel testa igen: ");
                        }


                    }

                    //frågar använderan vilken enhet som används
                    Console.WriteLine("Ange 1 om det är i km/h: ");
                    Console.WriteLine("Ange 2 om det är i m/s: ");


                    while (true)
                    {
                        enhet = Console.ReadLine();

                        if (enhet == "1")
                        {
                            break;
                        }
                        //ifall användaren skriver
                        else if (enhet == "2")
                        {
                            //ändrar variabeln V till km/h istället för m/s
                            v = v * 3.6;

                            break;

                        }
                        else
                        {
                            Console.WriteLine("ogiltit svar, försök igen. Ange (1) eller (2)");

                        }
                        
                    }

                    wct = 13.12
                          + 0.6215 * t
                          - 11.37 * Math.Pow(v, 0.16)
                          + 0.3965 * t * Math.Pow(v, 0.16);

                    if (wct <= -60)
                    { 
                        valueWtc = "stor risk för frostskada";
                    }
                    else if (wct <= -35)
                    {
                         valueWtc = "risk för frostskada";
                    }
                    else if (wct <= -25)
                    {
                         valueWtc = "det är mycket kallt";
                    }
                    else
                    { 
                        valueWtc = "det är kallt";
                    }
                    
                    
                    Console.WriteLine("Temperaturen känns som " + wct.ToString("F1") + " °C" + ", och " + valueWtc);
                    break;
                }
                case "2":
                {
                    runProgram = false;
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