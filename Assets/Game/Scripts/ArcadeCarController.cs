using UnityEngine;
namespace MiniGTA {
 public class ArcadeCarController : MonoBehaviour {
  public float maxSpeed=22,acceleration=18,turnSpeed=90,enterDistance=4; public bool HasDriver{get;private set;} PlayerController driver; float speed;
  void Update(){
   if(!HasDriver){var nearby=FindObjectOfType<PlayerController>();if(nearby&&Input.GetKeyDown(KeyCode.E)&&Vector3.Distance(nearby.transform.position,transform.position)<enterDistance)Enter(nearby);return;}
   float t=Input.GetAxisRaw("Vertical"),s=Input.GetAxisRaw("Horizontal");speed=Mathf.MoveTowards(speed,t*maxSpeed,acceleration*Time.deltaTime);transform.position+=transform.forward*speed*Time.deltaTime;transform.Rotate(0,s*turnSpeed*Mathf.Clamp01(Mathf.Abs(speed)/5)*Time.deltaTime*Mathf.Sign(speed));if(Input.GetKeyDown(KeyCode.E))Exit();
  }
  public bool Enter(PlayerController p){if(HasDriver||!p)return false;driver=p;HasDriver=true;p.IsDriving=true;p.GetComponent<CharacterController>().enabled=false;p.gameObject.SetActive(false);return true;}
  void Exit(){if(!driver)return;driver.gameObject.SetActive(true);driver.transform.position=transform.position+transform.right*2+Vector3.up*.2f;driver.GetComponent<CharacterController>().enabled=true;driver.IsDriving=false;driver=null;HasDriver=false;speed=0;}
 }
}