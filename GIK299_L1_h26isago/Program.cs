using System.ComponentModel.Design;

namespace GIK299_L1_h26isago;

class Program10
{
    static void Main(string[] args)
    {
        bool startaprogram = true;
        
        //deklaration av mina variabler
        double t;
        double v;
        double wct;
        string enhet;
        double vkmh;

        //frågar användaren om en temperatur
        Console.WriteLine("Ange en temperatur i °C ");
        
        //läser in temperaturen
        t = double.Parse(Console.ReadLine());
        
        //frågar användaren om en vindhastighet
        Console.WriteLine("Ange vindhastigheten? ");
       
        //läser in vindtemperaturen
        v = double.Parse(Console.ReadLine());
        
        //frågar använderan vilken enhet som används
        Console.WriteLine("Ange 1 om det är i km/h: ");
        Console.WriteLine("Ange 2 om det är i m/s: ");
        
        //läser in svar från användaren
        enhet = Console.ReadLine();
        
        // ifall användaren skriver 1
        if (enhet == "1")
        {
            //beröknar wct-formeln
            wct = 13.12
                  + 0.6215 * t
                  - 11.37 * Math.Pow(v, 0.16)
                  + 0.3965 * t * Math.Pow(v, 0.16);
            Console.WriteLine("Temperaturen känns som " + wct.ToString("F1") + " °C");
        }
            
            //ifall användaren skriver 2
        else if (enhet == "2") 
        {    
            //gör om v till km/h istället för m/s
               vkmh = v * 3.6;
               wct = 13.12
                     + 0.6215 * t
                     - 11.37 * Math.Pow(vkmh, 0.16)
                     + 0.3965 * t * Math.Pow(vkmh, 0.16);
               
               Console.WriteLine("Temperaturen känns som " + wct.ToString("F1") + " °C");
        }
            
            //else så användaren får ett felmeddelande ifall hen skriver in annat än 1 eller 2
        else
        {
                
                Console.WriteLine("ogiltit svar, starta om programet.");
        }






    
    }
    
}