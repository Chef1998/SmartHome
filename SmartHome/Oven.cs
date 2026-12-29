using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class Oven : Appliance {
        private double _energyPrice;
        //public string Brand { get; set; }
        public int MaxTemperature { get; set; }

        public Oven(string brand, string room, int max)
            : base(brand, room) {
            //Brand = brand;
            MaxTemperature = max;
            _energyPrice = 2.5;
        }

        public override void TurnOn() {
            base.TurnOn();
            Console.WriteLine($"{Brand} oven starts heating.");
        }
        public override void TurnOff() {
            base.TurnOff();
            Console.WriteLine($"{Brand} oven stops heating.");
        }
        public override double GetDailyEnergyUsage() {
            return _energyPrice;
        }
        public void PrintHeatingEnergy() {
            Console.WriteLine($"{Brand} Oven uses {_energyPrice} kWh per day.");
        }
    }
}
