using Labb2_Arv.Cars;

namespace Labb2_Arv
{
    internal class Program
    {
        static List<Vehicle> garage = new List<Vehicle>();
        static void Main(string[] args)
        {
            Vehicle pCar = new PetrolCar("Audi", "RS Q8", 280, 4, 5, "Bensin", false);
            Vehicle eCar = new ElectricCar("Polestar", "5", 250, 4, 5, "El", false);
            Vehicle mCycle = new Motorcycle("Yamaha", "r6", 260, 2, 2, "599cc");
            Vehicle qBike = new QuadBike("Yamaha", "Kodiak450", 90, 4, 2, 290);
            Vehicle car = new Car("Volkswagen", "Id.4", 160, 4, 5, "El");

            garage.Add(pCar);
            garage.Add(eCar);
            garage.Add(car);
            garage.Add(mCycle);
            garage.Add(qBike);

            foreach(Vehicle c in garage)
            {
                c.StartEngine();
            }

        }
    }
}
