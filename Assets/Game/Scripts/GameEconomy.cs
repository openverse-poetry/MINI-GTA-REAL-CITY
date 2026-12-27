using System; using UnityEngine;
namespace MiniGTA {
 public class GameEconomy : MonoBehaviour {public int Cash=500; public event Action<int> Changed; public void AddCash(int amount){if(amount<=0)return;Cash+=amount;Changed?.Invoke(Cash);}}
}