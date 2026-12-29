using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class RobotVacuum : Appliance {
        private double _energyPrice;
        //public string Brand { get; set; }
        public int BatteryLevel { get; set; }

        public RobotVacuum(string brand, string room, int level)
            : base(brand, room) {
           // Brand = brand;
            BatteryLevel = level;
            _energyPrice = 0.4;
        }

        public override void TurnOn() {
            base.TurnOn();
            Console.WriteLine($"{Brand} vacuum starts cleaning.");
        }
        public override void TurnOff() {
            base.TurnOff();
            Console.WriteLine($"{Brand} vacuum stops cleaning.");
        }
        public override double GetDailyEnergyUsage() {
            return _energyPrice;
        }
        public void PrintCleaningEnergy() {
            Console.WriteLine($"{Brand} vacuum uses {_energyPrice} kWh per day.");
        }
    }
}
