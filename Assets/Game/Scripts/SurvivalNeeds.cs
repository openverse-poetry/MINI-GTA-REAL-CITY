using System;
using UnityEngine;
namespace MiniGTA {
 public class SurvivalNeeds:MonoBehaviour {
  [Range(0,100)]public float Hunger=100,Thirst=100,Energy=100;
  public float hungerLossPerMinute=2.5f,thirstLossPerMinute=4,energyLossPerMinute=1.5f;
  public event Action<float,float,float> Changed;
  public bool IsExhausted{get{return Energy<=5||Hunger<=2||Thirst<=2;}}
  public float MovementMultiplier{get{float penalty=0;if(Energy<=5)penalty+=.35f;if(Hunger<=2)penalty+=.2f;if(Thirst<=2)penalty+=.25f;return Mathf.Clamp01(1-penalty);}}
  void Update(){float scale=Time.deltaTime/60f;Hunger=Mathf.Max(0,Hunger-hungerLossPerMinute*scale);Thirst=Mathf.Max(0,Thirst-thirstLossPerMinute*scale);Energy=Mathf.Max(0,Energy-energyLossPerMinute*scale);if(Time.frameCount%15==0)Notify();}
  public void Eat(float amount){Hunger=Mathf.Clamp(Hunger+Mathf.Max(0,amount),0,100);Notify();}
  public void Drink(float amount){Thirst=Mathf.Clamp(Thirst+Mathf.Max(0,amount),0,100);Notify();}
  public void Sleep(float hours){Energy=Mathf.Clamp(Energy+Mathf.Max(0,hours)*12,0,100);Notify();}
  public void Restore(float hunger,float thirst,float energy){Hunger=Mathf.Clamp(hunger,0,100);Thirst=Mathf.Clamp(thirst,0,100);Energy=Mathf.Clamp(energy,0,100);Notify();}
  void Notify(){Changed?.Invoke(Hunger,Thirst,Energy);}
 }
}