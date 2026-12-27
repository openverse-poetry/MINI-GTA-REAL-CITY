using UnityEngine;
namespace MiniGTA {
 public class CityBootstrap : MonoBehaviour {
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  static void StartGame() {
   if (FindObjectOfType<CityBootstrap>()) return;
   new GameObject("ZAVRIK CITY Bootstrap").AddComponent<CityBootstrap>();
  }

  void Start() {
   new GameObject("City Generator").AddComponent<CityGenerator>().Generate();

   var p=GameObject.CreatePrimitive(PrimitiveType.Capsule);
   p.name="Player";
   p.transform.position=new Vector3(0,1,8);
   Destroy(p.GetComponent<CapsuleCollider>());
   p.AddComponent<CharacterController>();
   p.AddComponent<PlayerController>();

   var cameraObject=new GameObject("Main Camera");
   cameraObject.tag="MainCamera";
   cameraObject.AddComponent<Camera>().fieldOfView=70;
   cameraObject.AddComponent<AudioListener>();
   cameraObject.AddComponent<ThirdPersonCamera>().target=p.transform;

   var car=GameObject.CreatePrimitive(PrimitiveType.Cube);
   car.name="Starter Car";
   car.transform.position=new Vector3(5,.8f,0);
   car.transform.localScale=new Vector3(2,1,4);
   car.GetComponent<Renderer>().material.color=new Color(.08f,.28f,.72f);
   car.AddComponent<ArcadeCarController>();

   var economy=new GameObject("Economy").AddComponent<GameEconomy>();

   var needs=p.AddComponent<SurvivalNeeds>();
   var wanted=new GameObject("Wanted System").AddComponent<WantedSystem>();
   var jobs=new GameObject("Job System").AddComponent<JobSystem>();
   jobs.economy=economy;
   var propertySystem=new GameObject("Property Business System").AddComponent<PropertyBusinessSystem>();
   propertySystem.economy=economy;
   var hunting=p.AddComponent<HuntingFishingSystem>();
   hunting.economy=economy;
   var policeCar=GameObject.CreatePrimitive(PrimitiveType.Cube);\n   policeCar.name="Police Patrol (prototype)";\n   policeCar.transform.position=new Vector3(0,.7f,-45);\n   policeCar.transform.localScale=new Vector3(2.2f,1.2f,4.2f);\n   policeCar.GetComponent<Renderer>().material.color=new Color(.04f,.12f,.32f);\n   var policeAI=policeCar.AddComponent<PolicePursuitAI>();\n   policeAI.target=p.transform; policeAI.wanted=wanted;\n\n   var phone=new GameObject("ZAVRIK OS").AddComponent<ZavrikPhone>();
   phone.economy=economy; phone.wanted=wanted; phone.needs=needs;

   var save=new GameObject("Save System").AddComponent<SaveGameSystem>();
   save.economy=economy; save.needs=needs; save.wanted=wanted; save.jobs=jobs; save.player=p.transform;

   var world=p.AddComponent<WorldChunkStreamer>();
   world.worldSizeMeters=6000f;
   world.chunkSizeMeters=250f;
   world.loadRadius=2;

   var wildlife=new GameObject("Wildlife Spawner").AddComponent<WildlifeSpawner>();
   wildlife.animalsToSpawn=45;
   wildlife.worldSize=new Vector2(6000,6000);
   wildlife.Spawn();

   var marker=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
   marker.name="Delivery Mission";
   marker.transform.position=new Vector3(0,.15f,-18);
   marker.transform.localScale=new Vector3(2,.2f,2);
   marker.GetComponent<Renderer>().material.color=Color.yellow;
   var mission=marker.AddComponent<MissionSystem>();
   mission.economy=economy; mission.player=p.transform;

   var hud=new GameObject("HUD").AddComponent<GameHUD>();
   hud.economy=economy; hud.mission=mission;

   var sun=new GameObject("Sun");
   sun.AddComponent<Light>().type=LightType.Directional;
   sun.transform.rotation=Quaternion.Euler(50,-30,0);
   RenderSettings.ambientLight=new Color(.55f,.58f,.62f);
   Cursor.lockState=CursorLockMode.Locked;
  }
 }
}