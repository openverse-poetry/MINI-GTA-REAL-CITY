using System;
using System.Collections.Generic;
using UnityEngine;

namespace MiniGTA {
    public enum PropertyKind { House, Garage, Shop, GasStation, Factory }
    [Serializable]
    public class PropertyListing {
        public string title;
        public PropertyKind kind;
        public int price;
        public int incomePerMinute;
        [NonSerialized] public bool owned;
    }

    /// <summary>Buyable properties and simple passive income. Hook listing UI to BuyProperty.</summary>
    public class PropertyBusinessSystem : MonoBehaviour {
        public GameEconomy economy;
        public List<PropertyListing> listings = new List<PropertyListing> {
            new PropertyListing{title="Small house",kind=PropertyKind.House,price=25000,incomePerMinute=0},
            new PropertyListing{title="City garage",kind=PropertyKind.Garage,price=18000,incomePerMinute=80},
            new PropertyListing{title="Corner shop",kind=PropertyKind.Shop,price=55000,incomePerMinute=220},
            new PropertyListing{title="Fuel station",kind=PropertyKind.GasStation,price=140000,incomePerMinute=650},
            new PropertyListing{title="Workshop factory",kind=PropertyKind.Factory,price=220000,incomePerMinute=1100}
        };
        public event Action<PropertyListing> PropertyPurchased;
        float incomeTimer;

        void Update() {
            incomeTimer += Time.deltaTime;
            if (incomeTimer < 60f) return;
            incomeTimer -= 60f;
            if (!economy) return;
            int income = 0;
            foreach (PropertyListing item in listings) if (item.owned) income += item.incomePerMinute;
            if (income > 0) economy.AddCash(income);
        }
        public bool BuyProperty(int index) {
            if (!economy || index < 0 || index >= listings.Count) return false;
            PropertyListing item = listings[index];
            if (item.owned || economy.Cash < item.price) return false;
            economy.Cash -= item.price;
            item.owned = true;
            PropertyPurchased?.Invoke(item);
            return true;
        }
    }
}