using System;
using UnityEngine;
namespace MiniGTA {
 public class GameEconomy:MonoBehaviour {
  public int Cash=500;public event Action<int> Changed;
  public void AddCash(int amount){if(amount<=0)return;Cash+=amount;Changed?.Invoke(Cash);}
  public bool TrySpend(int amount){if(amount<0||Cash<amount)return false;Cash-=amount;Changed?.Invoke(Cash);return true;}
  public void SetCash(int amount){Cash=Mathf.Max(0,amount);Changed?.Invoke(Cash);}
 }
}