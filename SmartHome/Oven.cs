using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class Oven {
        private double _energyPrice;
        public string Brand { get; set; }
        public int MaxTemperature { get; set; }

        public Oven(string brand, int max) {
            Brand = brand;
            MaxTemperature = max;
            _energyPrice = 2.5;
        }

        public void StartHeating() {
            Console.WriteLine($"{Brand} Oven starting!");
        }
        public void StopHeating() {
            Console.WriteLine($"{Brand} Oven stopping!");
        }
        public void PrintHeatingEnergy() {
            Console.WriteLine($"{Brand} Oven uses {_energyPrice} kWh per day.");
        }
    }
}
