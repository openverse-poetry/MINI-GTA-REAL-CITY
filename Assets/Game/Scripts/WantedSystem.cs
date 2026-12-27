using System;
using UnityEngine;

namespace MiniGTA {
    /// <summary>Arcade wanted level from zero to five stars. Crime sources call AddCrime.</summary>
    public class WantedSystem : MonoBehaviour {
        [Range(0,5)] public int Stars;
        public float quietSecondsToLoseStar = 35f;
        public event Action<int> WantedChanged;
        float quietTimer;

        void Update() {\n            if (Input.GetKeyDown(KeyCode.K)) AddCrime(1); // Prototype test: simulate a minor crime.
            if (Stars <= 0) return;
            quietTimer += Time.deltaTime;
            if (quietTimer >= quietSecondsToLoseStar) {
                quietTimer = 0;
                SetStars(Stars - 1);
            }
        }

        public void AddCrime(int severity) {
            quietTimer = 0;
            SetStars(Stars + Mathf.Clamp(severity, 1, 5));
        }
        public void PayFine(int amount, GameEconomy economy) {
            if (economy == null || amount < 0 || economy.Cash < amount) return;
            economy.Cash -= amount;
            SetStars(0);
        }
        public void Arrested() { SetStars(0); quietTimer = 0; }
        void SetStars(int value) {
            int next = Mathf.Clamp(value, 0, 5);
            if (next == Stars) return;
            Stars = next;
            WantedChanged?.Invoke(Stars);
        }
    }
}