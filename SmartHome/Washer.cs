using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class Washer : Appliance {
        private double _energyPrice;
        //public string Brand { get; set; }
        public int CapacityKg { get; set; }

        public Washer(string brand, string room, int capacity)
            : base(brand, room) {
            CapacityKg = capacity;
            _energyPrice = 1.2;
        }

        public override void TurnOn() {
            base.TurnOn();
            Console.WriteLine($"{Brand} washer starts a washing program.");
        }
        //public void TurnOff() {
        //    Console.WriteLine($"{Brand} Washer stopping!");
        //}

        public override string GetInfo() {
            return $"{base.GetInfo()}, capacity: {CapacityKg} kg";
        }
        public override double GetDailyEnergyUsage() {
            return _energyPrice;
        }
        public void PrintWashEnergy() {
            Console.WriteLine($"{Brand} Washer uses {_energyPrice} kWh per day.");
        }
    }
}
