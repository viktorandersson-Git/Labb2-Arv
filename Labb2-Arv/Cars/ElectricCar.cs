using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_Arv.Cars
{
    internal class ElectricCar : Car 
    {
        public bool SelfDriving { get; set; }
        public ElectricCar
        (string brand,
        string model,
        int maxSpeed,
        int amountOfWheels,
        int amountOfPassengers,
        string runsOn,
        bool selfDriving) : 
        base(brand, model, maxSpeed, amountOfWheels, amountOfPassengers, runsOn)
        {
            SelfDriving = selfDriving;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model} startar motorn och den låter  \"Bzzzzzzz\"");
        }

        public void SelfDrivingMode()
        {
            Console.WriteLine("*Föraren*\n" +
                "Hej bilen, ta över körning!\n");

            if (SelfDriving == true)
            {
                Console.WriteLine("Auto-pilot är nu aktiverat. Luta dig tillbaka och njut!");
            }
            else
            {
                Console.WriteLine("Auto-pilot är inte tillgängligt. Du får glatt köra själv");
            }


        }

    }

}
