using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class CoffeeMachine {
        private double _energyPrice;
        public string Brand { get; set; }
        public int CupsPerBrew { get; set; }

        public CoffeeMachine(string brand, int cups) {
            Brand = brand;
            CupsPerBrew = cups;
            _energyPrice = 0.3;
        }

        public void TurnOn() {
            Console.WriteLine($"{Brand} Coffee Machine starting!");
        }
        public void TurnOff() {
            Console.WriteLine($"{Brand} Coffee Machine stopping!");
        }
        public void PrintBrewingEnergy() {
            Console.WriteLine($"{Brand} Coffee Machine uses {_energyPrice} kWh per day.");
        }
    }
}
