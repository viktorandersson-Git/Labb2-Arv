using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_Arv
{
    internal class QuadBike : Vehicle
    {
        public int Weight { get; set; } = 0;
        public QuadBike(string brand, string model, int maxSpeed, int amountOfWheels, int amountOfPassengers, int weight)
        {
            Brand = brand;
            Model = model;
            MaxSpeed = maxSpeed;
            AmountOfWheels = amountOfWheels;
            AmountOfPassengers = amountOfPassengers;
            Weight = weight;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model} startar motorn och den låter  \"dub dub dub dub dub\"");
        }
        public void AddTrailer()
        {
            Weight = Weight + 100;
            AmountOfWheels = AmountOfWheels + 2;
            Console.WriteLine($"Fyrhjulingen väger nu {Weight} och har totalt {AmountOfWheels} hjul.");

        }


    }
}
