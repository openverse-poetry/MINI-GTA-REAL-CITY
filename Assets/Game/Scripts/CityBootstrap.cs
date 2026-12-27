using UnityEngine;
namespace MiniGTA {
 public class CityBootstrap : MonoBehaviour {
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void StartGame(){if(FindObjectOfType<CityBootstrap>())return;new GameObject("MINI GTA Bootstrap").AddComponent<CityBootstrap>();}
  void Start(){
   new GameObject("City Generator").AddComponent<CityGenerator>().Generate();
   var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);ground.name="Ground";ground.transform.localScale=new Vector3(120,1,120);ground.GetComponent<Renderer>().material.color=new Color(.2f,.34f,.22f);
   var p=GameObject.CreatePrimitive(PrimitiveType.Capsule);p.name="Player";p.transform.position=new Vector3(0,1,8);Destroy(p.GetComponent<CapsuleCollider>());p.AddComponent<CharacterController>();var pc=p.AddComponent<PlayerController>();
   var co=new GameObject("Main Camera");co.tag="MainCamera";co.AddComponent<Camera>().fieldOfView=70;co.AddComponent<AudioListener>();co.AddComponent<ThirdPersonCamera>().target=p.transform;
   var car=GameObject.CreatePrimitive(PrimitiveType.Cube);car.name="Starter Car";car.transform.position=new Vector3(5,.8f,0);car.transform.localScale=new Vector3(2,1,4);car.GetComponent<Renderer>().material.color=new Color(.08f,.28f,.72f);car.AddComponent<ArcadeCarController>();
   var economy=new GameObject("Economy").AddComponent<GameEconomy>();
   var marker=GameObject.CreatePrimitive(PrimitiveType.Cylinder);marker.name="Delivery Mission";marker.transform.position=new Vector3(0,.15f,-18);marker.transform.localScale=new Vector3(2,.2f,2);marker.GetComponent<Renderer>().material.color=Color.yellow;var mission=marker.AddComponent<MissionSystem>();mission.economy=economy;mission.player=p.transform;
   var hud=new GameObject("HUD").AddComponent<GameHUD>();hud.economy=economy;hud.mission=mission;
   var sun=new GameObject("Sun");sun.AddComponent<Light>().type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(50,-30,0);RenderSettings.ambientLight=new Color(.55f,.58f,.62f);Cursor.lockState=CursorLockMode.Locked;
  }
 }
}