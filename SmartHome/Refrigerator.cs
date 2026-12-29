using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class Refrigerator {
        private double _energyPrice;
        public string Brand { get; set; }
        public int Temperature { get; set; }

        public Refrigerator(string brand, int temperature) {
            Brand = brand;
            Temperature = temperature;
            _energyPrice = 3.6;
        }

        public void StartCooling() {
            Console.WriteLine($"{Brand} Refrigerator starting!");
        }
        public void StopCooling() {
            Console.WriteLine($"{Brand} Refrigerator stopping!");
        }
        public void PrintCoolingEnergy() {
            Console.WriteLine($"{Brand} Refrigerator uses {_energyPrice} kWh per day.");
        }
    }
}
