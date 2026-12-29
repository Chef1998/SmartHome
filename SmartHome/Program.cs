using System;
using System.Collections.Generic;

namespace SmartHome {
    class Program {
        static void Main() {
            List<object> devices = new List<object>();
            // Skapa en av varje apparat och lägg dem i devices.
            devices.Add(new Washer("LG", "A", 8));
            devices.Add(new Refrigerator("Samsung", 4));
            devices.Add(new Oven("Electrolux", 250));
            devices.Add(new RobotVacuum("Xiaomi", 80));
            devices.Add(new CoffeeMachine("Moccamaster", 6));

            Washer testWasher = new Washer("LG", "Laundry room", 8);
            testWasher.TurnOn();
            Console.WriteLine(testWasher.IsOn);


            RunMorningRoutine(devices);
            Console.WriteLine();
            ReportAllEnergy(devices);
        }
        static void RunMorningRoutine(List<object> devices) {

            // TODO: Kontrollera typen med is.
            // Casta till rätt typ och anropa start- och stoppmetoden.
            foreach (object device in devices) {

                if (device is Washer) {
                    Washer washer = (Washer)device;
                    washer.TurnOn();
                    washer.TurnOff();
                }
                else if (device is Refrigerator) {
                    // Washer test = (Washer)device;
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.TurnOn();
                    refrigerator.TurnOff();
                }
                else if (device is Oven) {
                    Oven oven = (Oven)device;
                    oven.TurnOn();
                    oven.TurnOff();
                }
                else if (device is RobotVacuum) {
                    RobotVacuum vacuum = (RobotVacuum)device;
                    vacuum.TurnOn();
                    vacuum.TurnOff();
                }
                else if (device is CoffeeMachine) {
                    CoffeeMachine coffeMachine = (CoffeeMachine)device;
                    coffeMachine.TurnOn();
                    coffeMachine.TurnOff();
                }
            }
        }
        static void ReportAllEnergy(List<object> devices) {
            foreach (object device in devices) {
                // Kontrollera typen och casta.
                // Anropa rätt metod för att skriva ut energiförbrukningen.
                if (device is Washer washer) {
                    washer.PrintWashEnergy();
                }
                else if (device is Refrigerator) {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.PrintCoolingEnergy();
                }
                else if (device is Oven) {
                    Oven oven = (Oven)device;
                    oven.PrintHeatingEnergy();
                }
                else if (device is RobotVacuum) {
                    RobotVacuum vacuum = (RobotVacuum)device;
                    vacuum.PrintCleaningEnergy();
                }
                else if (device is CoffeeMachine) { 
                    CoffeeMachine coffeMachine = (CoffeeMachine)device;
                    coffeMachine.PrintBrewingEnergy();
                }
            }
        }
    }
}