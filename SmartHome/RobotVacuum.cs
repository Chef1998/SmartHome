using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class RobotVacuum {
        private double _energyPrice;
        public string Brand { get; set; }
        public int BatteryLevel { get; set; }

        public RobotVacuum(string brand, int level) {
            Brand = brand;
            BatteryLevel = level;
            _energyPrice = 0.4;
        }

        public void StartCleaning() {
            Console.WriteLine($"{Brand} Vacuum starting!");
        }
        public void StopCleaning() {
            Console.WriteLine($"{Brand} Vacuum stopping!");
        }
        public void PrintCleaningEnergy() {
            Console.WriteLine($"{Brand} Vacuum uses {_energyPrice} kWh per day.");
        }
    }
}
