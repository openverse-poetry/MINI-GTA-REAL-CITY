using System;
using UnityEngine;
namespace MiniGTA {
 public class WantedSystem:MonoBehaviour {
  [Range(0,5)]public int Stars;public float quietSecondsToLoseStar=35;public event Action<int> WantedChanged;float quietTimer;
  void Update(){if(ZavrikGameApp.IsPaused||Cursor.lockState!=CursorLockMode.Locked)return;if(Input.GetKeyDown(KeyCode.K))AddCrime(1);if(Stars<=0)return;quietTimer+=Time.deltaTime;if(quietTimer>=quietSecondsToLoseStar){quietTimer=0;SetStars(Stars-1);}}
  public void AddCrime(int severity){quietTimer=0;SetStars(Stars+Mathf.Clamp(severity,1,5));}
  public void PayFine(int amount,GameEconomy economy){if(!economy||!economy.TrySpend(amount))return;SetStars(0);}
  public void Arrested(){SetStars(0);quietTimer=0;}
  public void RestoreStars(int value){SetStars(value);quietTimer=0;}
  void SetStars(int value){int next=Mathf.Clamp(value,0,5);if(next==Stars)return;Stars=next;WantedChanged?.Invoke(Stars);}
 }
}