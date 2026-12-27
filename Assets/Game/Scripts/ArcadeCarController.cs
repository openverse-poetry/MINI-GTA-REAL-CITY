using UnityEngine;
namespace MiniGTA {
 public class ArcadeCarController : MonoBehaviour {
  public float maxSpeed=22,acceleration=18,turnSpeed=90,enterDistance=4;
  public ThirdPersonCamera cameraRig; public WorldChunkStreamer worldStreamer; public PolicePursuitAI police; public MissionSystem mission;
  PlayerController driver; float speed;
  public bool HasDriver { get { return driver != null; } }
  void Update() {
   if(ZavrikGameApp.IsPaused||Cursor.lockState!=CursorLockMode.Locked)return;
   if (!HasDriver) {
    PlayerController nearby=FindObjectOfType<PlayerController>();
    if (nearby && Input.GetKeyDown(KeyCode.E) && Vector3.Distance(nearby.transform.position,transform.position)<enterDistance) Enter(nearby);
    return;
   }
   float throttle=Input.GetAxisRaw("Vertical"), steer=Input.GetAxisRaw("Horizontal");
   speed=Mathf.MoveTowards(speed,throttle*maxSpeed,acceleration*Time.deltaTime);
   transform.position+=transform.forward*speed*Time.deltaTime;
   transform.Rotate(0,steer*turnSpeed*Mathf.Clamp01(Mathf.Abs(speed)/5f)*Time.deltaTime*Mathf.Sign(speed),0);
   if(Input.GetKeyDown(KeyCode.E)) Exit();
  }
  public bool Enter(PlayerController player) {
   if(HasDriver||!player)return false;
   driver=player;
   CharacterController controller=driver.GetComponent<CharacterController>();
   if(controller)controller.enabled=false;
   driver.IsDriving=true; driver.gameObject.SetActive(false);
   if(cameraRig)cameraRig.SetTarget(transform);
   if(worldStreamer)worldStreamer.followTarget=transform;
   if(police)police.target=transform;
   if(mission)mission.player=transform;
   return true;
  }
  void Exit() {
   if(!driver)return;
   driver.gameObject.SetActive(true);
   driver.transform.position=transform.position+transform.right*2+Vector3.up*.2f;
   CharacterController controller=driver.GetComponent<CharacterController>();
   if(controller)controller.enabled=true;
   driver.IsDriving=false;
   if(cameraRig)cameraRig.SetTarget(driver.transform);
   if(worldStreamer)worldStreamer.followTarget=driver.transform;
   if(police)police.target=driver.transform;
   if(mission)mission.player=driver.transform;
   driver=null; speed=0;
  }
  public void ApplySpec(VehicleSpec spec) {
   if(spec==null)return;
   maxSpeed=Mathf.Max(8,spec.maxSpeedKph/12f);
   acceleration=Mathf.Max(3,spec.acceleration*1.5f);
   gameObject.name=spec.displayName;
  }
 }
}