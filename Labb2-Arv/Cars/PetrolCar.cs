using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_Arv.Cars
{
    internal class PetrolCar : Car
    {
        public bool SportMode { get; set; } = false;
        public PetrolCar
       (string brand,
       string model,
       int maxSpeed,
       int amountOfWheels,
       int amountOfPassengers,
       string runsOn,
       bool sportmode) :
       base(brand, model, maxSpeed, amountOfWheels, amountOfPassengers, runsOn)
        {
            SportMode = sportmode;
        }
        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model} startar motorn och den låter  \"Vroooom\"");
        }
        public void ActivateSportMode()
        {
            Console.WriteLine("\"Vill du aktivera sportläget?\" ja/nej: ");
            string wannaGoFast = Console.ReadLine();


            if (wannaGoFast.ToLower() == "ja")
            {
                Console.Clear();
                Console.WriteLine("Sport-läge är nu aktiverat. Kör så det ryker!");
                SportMode = true;
            }
            else 
            {
                Console.WriteLine("Okej... Fortätt kör som en tråkmåns då.");
                SportMode = false;
            }


                
        }
    }
}
