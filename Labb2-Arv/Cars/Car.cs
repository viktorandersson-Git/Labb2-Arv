using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb2_Arv.Cars
{
    internal class Car : Vehicle
    {
        public string RunsOn { get; set; } = string.Empty;
        public Car(string brand, string model, int maxSpeed, int amountOfWheels, int amountOfPassengers, string runsOn) 
        {
            Brand = brand;
            Model = model;
            MaxSpeed = maxSpeed;
            AmountOfWheels = amountOfWheels;
            AmountOfPassengers = amountOfPassengers;
            RunsOn = runsOn;
        }

        public override void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model} startar motorn och den låter  \"Bruuuuum\"");
        }

        public void FillUpTheCar()
        {
            bool fuel = false;
            while (!fuel)
            {
                Console.WriteLine($"Vad vill du tanka med? Bensin, diesel eller el?");
                string choice = Console.ReadLine();
                if (choice == RunsOn)
                {
                    switch (choice.ToLower())
                    {
                        case "bensin":
                            Console.WriteLine("Då fyller vi på till bredden med bensin!\n");
                            Console.WriteLine("");
                            Console.WriteLine("Tryck på valfri knapp för att fortsätta");
                            Console.ReadKey();
                            fuel = true;
                            break;
                        case "diesel":
                            Console.WriteLine("Då fyller vi tanken snabbt och lätt med diesel!\n");
                            Console.WriteLine("Tryck på valfri knapp för att fortsätta");
                            Console.ReadKey();
                            fuel = true;
                            break;
                        case "el":
                            Console.WriteLine("Slå dig ner och ta en kaffe medans vi laddar bilen åt dig.\n");
                            Console.WriteLine("Tryck på valfri knapp för att fortsätta");
                            Console.ReadKey();
                            fuel = true;
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ditt val verkar inte stämma med vad bilen vill ha");
                    Console.WriteLine("Tryck på valfri knapp för att fortsätta");
                    Console.ReadKey();
                }

            }
        }
    }

}
