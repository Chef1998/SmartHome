using System;
using System.Collections.Generic;

namespace SmartHome {
    class Program {
        static void Main() {
            List<object> devices = new List<object>();
            // Skapa en av varje apparat och lägg dem i devices.
            devices.Add(new Washer("LG", 8));
            devices.Add(new Refrigerator("Samsung", 4));
            devices.Add(new Oven("Electrolux", 250));
            devices.Add(new RobotVacuum("Xiaomi", 80));
            
            RunMorningRoutine(devices);
            Console.WriteLine();
            ReportAllEnergy(devices);
        }
        static void RunMorningRoutine(List<object> devices) {
            foreach (object device in devices) {
                if (device is Washer) {
                    Console.WriteLine("Jag hittade en tvättmaskin.");
                }
                // TODO: Kontrollera typen med is.
                // Casta till rätt typ och anropa start- och stoppmetoden.
            }
        }
        static void ReportAllEnergy(List<object> devices) {
            foreach (object device in devices) {
                // TODO: Kontrollera typen och casta.
                // Anropa rätt metod för att skriva ut energiförbrukningen.
            }
        }
    }
}