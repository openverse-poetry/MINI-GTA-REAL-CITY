using System;
using UnityEngine;

namespace MiniGTA {
    public enum VehicleClass { Supercar, Sport, SUV, OffRoad, Sedan, Utility }
    [Serializable]
    public class VehicleSpec {
        public string displayName;
        public VehicleClass vehicleClass;
        [Range(20,360)] public float maxSpeedKph = 120;
        [Range(1,20)] public float acceleration = 6;
        [Range(10,100)] public float handling = 55;
        [Range(0,10)] public float durability = 5;
        public int purchasePrice = 25000;
    }

    /// <summary>Starter vehicle data. Brand names are fictional in-game catalog labels; add licensed assets separately.</summary>
    [CreateAssetMenu(menuName = "Mini GTA/Vehicle Catalog", fileName = "VehicleCatalog")]
    public class VehicleCatalog : ScriptableObject {
        public VehicleSpec[] vehicles = {
            new VehicleSpec { displayName="Vortex S", vehicleClass=VehicleClass.Supercar, maxSpeedKph=330, acceleration=15, handling=78, purchasePrice=250000 },
            new VehicleSpec { displayName="Rosso GT", vehicleClass=VehicleClass.Supercar, maxSpeedKph=315, acceleration=14, handling=82, purchasePrice=230000 },
            new VehicleSpec { displayName="Chiron X", vehicleClass=VehicleClass.Supercar, maxSpeedKph=350, acceleration=16, handling=70, purchasePrice=500000 },
            new VehicleSpec { displayName="G-Force 4x4", vehicleClass=VehicleClass.OffRoad, maxSpeedKph=190, acceleration=7, handling=58, purchasePrice=95000 },
            new VehicleSpec { displayName="Bavaria M", vehicleClass=VehicleClass.Sport, maxSpeedKph=280, acceleration=11, handling=86, purchasePrice=110000 },
            new VehicleSpec { displayName="Land Cruiser", vehicleClass=VehicleClass.OffRoad, maxSpeedKph=180, acceleration=6, handling=62, purchasePrice=80000 },
            new VehicleSpec { displayName="Stuttgart 911", vehicleClass=VehicleClass.Sport, maxSpeedKph=295, acceleration=12, handling=90, purchasePrice=145000 },
            new VehicleSpec { displayName="Volga Classic", vehicleClass=VehicleClass.Sedan, maxSpeedKph=145, acceleration=4, handling=42, purchasePrice=4500 },
            new VehicleSpec { displayName="Zhiguli 2107", vehicleClass=VehicleClass.Sedan, maxSpeedKph=135, acceleration=4, handling=40, purchasePrice=3200 },
            new VehicleSpec { displayName="Taiga Niva", vehicleClass=VehicleClass.OffRoad, maxSpeedKph=150, acceleration=5, handling=68, purchasePrice=12000 },
            new VehicleSpec { displayName="Ural 4x4", vehicleClass=VehicleClass.Utility, maxSpeedKph=125, acceleration=4, handling=55, purchasePrice=18000 }
        };
        public VehicleSpec Find(string name) {
            if (vehicles == null) return null;
            foreach (VehicleSpec item in vehicles)
                if (item != null && string.Equals(item.displayName, name, StringComparison.OrdinalIgnoreCase)) return item;
            return null;
        }
    }
}