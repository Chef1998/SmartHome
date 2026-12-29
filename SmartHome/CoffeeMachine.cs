using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class CoffeeMachine : Appliance {
        private double _energyPrice;
        //public string Brand { get; set; }
        public int CupsPerBrew { get; set; }

        public CoffeeMachine(string brand, string room, int cups)
            : base(brand, room) {
            //Brand = brand;
            CupsPerBrew = cups;
            _energyPrice = 0.3;
        }

        public override void TurnOn() {
            base.TurnOn();
            Console.WriteLine($"{Brand} coffe machine starts brewing.");
        }
        public override void TurnOff() {
            base.TurnOff();
            Console.WriteLine($"{Brand} coffee machine stops brewing.");
        }
        public override double GetDailyEnergyUsage() {
            return _energyPrice;
        }
        public void PrintBrewingEnergy() {
            Console.WriteLine($"{Brand} coffee machine uses {_energyPrice} kWh per day.");
        }
    }
}
