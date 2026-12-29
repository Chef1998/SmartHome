using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome {
    public class Appliance {
        public string Brand { get; }
        public string Room { get; }
        public bool IsOn { get; protected set; }
        public Appliance(string brand, string room) {
            // Spara märke och rum. Apparaten ska vara avstängd.
            Brand = brand;
            Room = room;
            IsOn = false;
        }
        public virtual string GetInfo() {
            // Returnera märke och rum, t.ex. "LG in Laundry room".
            return $"{Brand} in {Room} room";
            //throw new NotImplementedException();
        }
        public virtual void TurnOn() {
            // Sätt IsOn till true.
            IsOn = true;
        }
        public virtual void TurnOff() {
            // Sätt IsOn till false.
            IsOn = false;
        }
        public virtual double GetDailyEnergyUsage() {
            // Returnera 0 tills vidare.
            return 0;
            //throw new NotImplementedException();
        }
    }

}
