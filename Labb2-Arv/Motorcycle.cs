using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Labb2_Arv
{
    internal class Motorcycle : Vehicle
    {
        public string Motor { get; set; }= string.Empty;
        public Motorcycle(string brand, string model, int maxSpeed, int amountOfWheels, int amountOfPassengers, string motor)
        {
            Brand = brand;
            Model = model;
            MaxSpeed = maxSpeed;
            AmountOfWheels = amountOfWheels;
            AmountOfPassengers = amountOfPassengers;
            Motor = motor;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model} startar motorn och den låter  \"Vruuun nunununun\"");
        }

        public void AddSideCar()
        {
            AmountOfPassengers++;
            AmountOfWheels++;
        }
    }
}
