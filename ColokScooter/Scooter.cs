using System;

namespace ColokScooter
{
    public enum ScooterType
    {
        Electric,Mechanical,Kids,Sport
    }

    public class Scooter
    {
        public string Model { get; set; }
        public string BatteryCharge { get; set; }
        public ScooterType ScooterType { get; set; }
        public int Quantity { get; set; } = 1;


        public Scooter(string model, string batteryCharge, ScooterType type, int quantity = 1)
        {
            Model = model;
            BatteryCharge = batteryCharge;
            ScooterType = type;
            Quantity = quantity;
        }
        public void Upgrade()
        {
            if (string.IsNullOrEmpty(BatteryCharge)) return;

            switch (BatteryCharge)
            {
                case "50%":
                    BatteryCharge = "75%";
                    break;
                case "75%":
                    BatteryCharge = "100%";
                    break;
                case "100%":
                    BatteryCharge = "FastCharge";
                    break;
                default:
                    break;
            }
        }
    }
}
