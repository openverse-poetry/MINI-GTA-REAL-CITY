using System;
using UnityEngine;

namespace MiniGTA {
    /// <summary>Basic hunger, thirst and energy simulation for the player.</summary>
    public class SurvivalNeeds : MonoBehaviour {
        [Range(0,100)] public float Hunger = 100f;
        [Range(0,100)] public float Thirst = 100f;
        [Range(0,100)] public float Energy = 100f;
        public float hungerLossPerMinute = 2.5f;
        public float thirstLossPerMinute = 4f;
        public float energyLossPerMinute = 1.5f;
        public event Action<float,float,float> Changed;

        void Update() {
            float scale = Time.deltaTime / 60f;
            Hunger = Mathf.Max(0, Hunger - hungerLossPerMinute * scale);
            Thirst = Mathf.Max(0, Thirst - thirstLossPerMinute * scale);
            Energy = Mathf.Max(0, Energy - energyLossPerMinute * scale);
            if (Time.frameCount % 15 == 0) Changed?.Invoke(Hunger, Thirst, Energy);
        }

        public void Eat(float amount) { Hunger = Mathf.Clamp(Hunger + Mathf.Max(0, amount), 0, 100); Notify(); }
        public void Drink(float amount) { Thirst = Mathf.Clamp(Thirst + Mathf.Max(0, amount), 0, 100); Notify(); }
        public void Sleep(float gameHours) { Energy = Mathf.Clamp(Energy + Mathf.Max(0, gameHours) * 12f, 0, 100); Notify(); }
        public bool IsExhausted { get { return Energy <= 5f || Hunger <= 2f || Thirst <= 2f; } }
        void Notify() { Changed?.Invoke(Hunger, Thirst, Energy); }
    }
}