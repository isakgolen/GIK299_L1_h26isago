using System.ComponentModel.Design;

namespace GIK299_L1_h26isago;

class Program10
{
    static void Main(string[] args)
    {

        //deklaration av mina variabler
        double t; // temperatur
        double v =0; // vind med startvärde 0, fick det inte att funka utan =0
        double wct; //  wct för att spara värdet av formeln 
        string enhet; // för enhet ms/s eller km/h
        string userInput; // spara värdet ifall användaren vill köra programmet eller avsluta programmet
        string tempInput; // användarens val av temp
        string windInput; // användarens val av vind
        string valueWtc; // vilket värde användarens resultat har i wct-klassifieringen
        bool run = true; // för att köra programmet
        
        
        while (run == true)

        {
             // ett litet välkomstmeddelande
            Console.WriteLine("Hej, Välkommen till mitt program där vi ska beräkna Wind chill-faktorn.");
            Console.WriteLine("");
            
            // Användaren får en meny
            Console.WriteLine("1. Beräkna Wind chill-faktor ");
            Console.WriteLine("2. Avsluta");

            // användarens svar sparas som en variabel
            userInput = (Console.ReadLine());
           
            // en switch för att styra vilket case som ska köras
            // om användaren inte skriver 1 eller 2 så går den vidare till default
            switch (userInput)
            {
                case "1":
                {


                    Console.WriteLine("Då ska vi beräkna Wind chill-faktorn.");

                    // frågar användaren om en temperatur
                    Console.WriteLine("Ange en temperatur i °C: ");
                    
                    // en while loop som gör att användaren måste skriva in siffror
                    // annars för användaren ett felmeddelande om att ange ett numme
                    // break används för att gå ur loopen och fortsätta programmet
                    while (true)
                    {
                       
                         tempInput = Console.ReadLine();
                        
                        if (double.TryParse(tempInput, out t))
                        {
                            Console.WriteLine();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Fel, testa igen och ange ett nummer: ");
                        }
                    }

                    Console.WriteLine("Ange vindhastigheten? ");
                    
                    // en while loop som gör att användaren måste skriva in siffror
                    // annars för användaren ett felmeddelande om att ange ett nummer
                    // jag använder bool = true (run) för att loopen ska fortsätta till ett giltigt svar ges
                    // break används för att gå ur loopen och fortsätta programmet
                    while (run)
                    {
                        windInput = Console.ReadLine();
                        
                        
                        if (double.TryParse(windInput, out v))
                        {
                            Console.WriteLine();
                            break;

                        }
                        else
                        {
                            Console.WriteLine("Fel, testa igen och ange ett nummer ");
                        }


                    }

                    //frågar användaren vilken enhet som används
                    Console.WriteLine("Ange 1 om det är i km/h: ");
                    Console.WriteLine("Ange 2 om det är i m/s: ");
                    
                        // sparar ner användarens svar i en string variabel
                       
                        
                        // en while med en if/else-sats för vilket av alternativen användaren väljer
                        // ifall personen skriver något annat än 1 eller 2 får hen ett felmeddelande
                        // och samma som innan så ska loopen fortsätta tills jag får ett giltigt svar (run)
                        while (run)
                        {
                            
                            // sparar ner användarens svar i en string variabel
                            enhet = Console.ReadLine();

                            // ifall användaren skriver 1
                            // == är för att jämföra med svaret från användaren med 1
                            if (enhet == "1")
                            {
                                break;
                            }
                            //ifall användaren skriver 2
                            else if (enhet == "2")
                            {
                                //ändrar variabeln v till km/h istället för m/s
                                v = v * 3.6;

                                break;

                            }
                            else
                            {       // ifall användaren skriver annat än 1 eller 2
                                Console.WriteLine("ogiltit svar, försök igen. Ange (1) eller (2)");

                            }


                        }
                        
                        // Wind chill formeln där variabeln v har olika värden beroende på vad för enhet användaren valt
                        // antingen v eller v * 3.6
                        wct = 13.12
                              + 0.6215 * t
                              - 11.37 * Math.Pow(v, 0.16)
                              + 0.3965 * t * Math.Pow(v, 0.16);

                         // en if-else för vilka temperaturer den nya wct variabeln ligger mellan i wct-klassifieringen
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
                         valueWtc = " mycket kallt";
                    }
                    else
                    { 
                        valueWtc = "kallt";
                    }
                    
                     // en utskrift till användaren där wct variben konverteras till en string med en decimal (F1)
                    Console.WriteLine("Wind chill-faktorn är " + wct.ToString("F1") + " °C." + " Det är " + valueWtc + ".");
                    Console.WriteLine("");
                    Console.WriteLine("");
                    Console.WriteLine("");
                    break;
                    
                    
                }
                case "2":
                {
                    // bool run = false för att avsluta while loopen
                    // sen break för att avsluta switch-satsen
                    run = false;
                    Console.WriteLine("Tråkigt. Jag hade gärna visat mitt program");
                    break;
                }
                default:
                {
                    // detta blir ifall användaren skriver i annat än 1 eller 2 i switch-satsen
                    Console.WriteLine("Error. Välj (1) eller (2)");
                    break;
                }
            }
        }          //debugga hela programmet med step-over för att se hur värden tilldelades och färändrades
    }
}