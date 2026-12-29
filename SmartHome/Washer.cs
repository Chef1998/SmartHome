using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class Washer {
        private double _energyPrice;
        public string Brand { get; set; }
        public int CapacityKg { get; set; }

        public Washer(string brand, int capacity) {
            Brand = brand;
            CapacityKg = capacity;
            _energyPrice = 1.2;

        }

        public void StartWash() {
            Console.WriteLine($"{Brand} Washer starting!");
        }
        public void StopWash() {
            Console.WriteLine($"{Brand} Washer stopping!");
        }
        public void PrintWashEnergy() {
            Console.WriteLine($"{Brand} Washer uses {_energyPrice} kWh per day.");
        }
    }
}
