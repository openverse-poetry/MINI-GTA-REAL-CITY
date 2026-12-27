using UnityEngine;
namespace MiniGTA {
 public class MissionSystem : MonoBehaviour {
  public GameEconomy economy; public Transform player; public int reward=250; public float radius=4,cooldown=15; float next; public bool IsNear;
  void Update(){IsNear=player&&Vector3.Distance(player.position,transform.position)<radius;if(ZavrikGameApp.IsPaused||Cursor.lockState!=CursorLockMode.Locked)return;if(IsNear&&Time.time>=next&&Input.GetKeyDown(KeyCode.F)){economy.AddCash(reward);next=Time.time+cooldown;}}
  void OnDrawGizmos(){Gizmos.color=Color.yellow;Gizmos.DrawWireSphere(transform.position,radius);}
 }
}