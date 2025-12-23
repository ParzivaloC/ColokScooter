using System.Collections.Generic;
using System.Linq;

namespace ColokScooter
{
    public class RentalPoint
    {
        public string Name { get; set; }
        public List<Scooter> Scooters { get; set; } = new List<Scooter>();

        public RentalPoint(string name)
        {
            Name = name;
        }

        public void AddScooter(Scooter scooter)
        {
            var existing = Scooters.Find(s => s.Model == scooter.Model && s.BatteryCharge == scooter.BatteryCharge && s.ScooterType == scooter.ScooterType);
            if (existing != null)
            {
                existing.Quantity += scooter.Quantity;
            }
            else
            {
                Scooters.Add(scooter);
            }
        }

        public int TotalScooters()
        {
            return Scooters.Sum(s => s.Quantity);
        }
    }
}
