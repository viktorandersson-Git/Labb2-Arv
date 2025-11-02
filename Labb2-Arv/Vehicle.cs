using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_Arv
{
    abstract class Vehicle
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int MaxSpeed { get; set; } = 0;
        public int AmountOfWheels { get; set; } = 0;
        public int AmountOfPassengers { get; set; } = 0;
        

        public virtual void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model} startar motorn och den låter  \"hmmmmmmm\"");
        }

        public void DriveMaxSpeed()
        {
            Console.WriteLine($"{Brand} {Model} varvar upp och blåser förbi " +
                $"i sin maxfart på {MaxSpeed} km/h!");
        }

        public virtual void Introduce()
        {
            Console.WriteLine($"Märke: {Brand}\n" +
                $"Modell: {Model}\n" +
                $"Topp fart: {MaxSpeed}\n" +
                $"Modell: {Model}\n" +
                $"Antal passagerare : {AmountOfPassengers}\n" +
                $"_____________________________________\n ");
        }
    }


}
