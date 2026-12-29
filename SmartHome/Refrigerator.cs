using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class Refrigerator : Appliance {
        private double _energyPrice;
        //public string Brand { get; set; }
        public int Temperature { get; set; }

        public Refrigerator(string brand, string room, int temperature)
            : base(brand, room) {
            //Brand = brand;
            Temperature = temperature;
            _energyPrice = 3.6;
        }

        public override void TurnOn() {
            base.TurnOn();
            Console.WriteLine($"{Brand} refrigerator starts cooling.");
        }
        //public void TurnOff() {
        //    Console.WriteLine($"{Brand} Refrigerator stopping!");
        //}
        public override string GetInfo() {
            return $"{base.GetInfo()}, temperature: {Temperature}°C";
        }
        public override double GetDailyEnergyUsage() {
            return _energyPrice;
        }
        public void PrintCoolingEnergy() {
            Console.WriteLine($"{Brand} Refrigerator uses {_energyPrice} kWh per day.");
        }
    }
}
