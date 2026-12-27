using UnityEngine;
namespace MiniGTA {
 public class CityBootstrap:MonoBehaviour{
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  static void StartGame(){if(FindObjectOfType<CityBootstrap>())return;new GameObject("ZAVRIK CITY Bootstrap").AddComponent<CityBootstrap>();}
  void Start(){
   new GameObject("City Generator").AddComponent<CityGenerator>().Generate();
   CityWorldClock clock=new GameObject("City World Clock").AddComponent<CityWorldClock>();clock.dayLengthMinutes=24f;
   GameObject p=GameObject.CreatePrimitive(PrimitiveType.Capsule);p.name="Player";p.transform.position=new Vector3(0,1,8);Destroy(p.GetComponent<CapsuleCollider>());p.AddComponent<CharacterController>();PlayerController player=p.AddComponent<PlayerController>();SurvivalNeeds needs=p.AddComponent<SurvivalNeeds>();player.needs=needs;
   GameObject cameraObject=new GameObject("Main Camera");cameraObject.tag="MainCamera";cameraObject.AddComponent<Camera>().fieldOfView=70;cameraObject.AddComponent<AudioListener>();ThirdPersonCamera cameraRig=cameraObject.AddComponent<ThirdPersonCamera>();cameraRig.target=p.transform;
   GameObject economyObject=new GameObject("Economy");GameEconomy economy=economyObject.AddComponent<GameEconomy>();
   WantedSystem wanted=new GameObject("Wanted System").AddComponent<WantedSystem>();
   JobSystem jobs=new GameObject("Job System").AddComponent<JobSystem>();jobs.economy=economy;
   PropertyBusinessSystem properties=new GameObject("Property Business System").AddComponent<PropertyBusinessSystem>();properties.economy=economy;
   HuntingFishingSystem hunting=p.AddComponent<HuntingFishingSystem>();hunting.economy=economy;
   WorldChunkStreamer world=gameObject.AddComponent<WorldChunkStreamer>();world.followTarget=p.transform;world.worldSizeMeters=6000;world.chunkSizeMeters=250;world.loadRadius=2;
   CityNPCSpawner citizens=new GameObject("Living City Residents").AddComponent<CityNPCSpawner>();citizens.clock=clock;citizens.player=p.transform;citizens.citizenCount=20;citizens.Spawn();
   NPCInteractionSystem interaction=p.AddComponent<NPCInteractionSystem>();interaction.economy=economy;
   GameObject car=GameObject.CreatePrimitive(PrimitiveType.Cube);car.name="Starter Car";car.transform.position=new Vector3(5,.8f,0);car.transform.localScale=new Vector3(2,1,4);car.GetComponent<Renderer>().material.color=new Color(.08f,.28f,.72f);
   ArcadeCarController carController=car.AddComponent<ArcadeCarController>();carController.cameraRig=cameraRig;carController.worldStreamer=world;
   GameObject policeCar=GameObject.CreatePrimitive(PrimitiveType.Cube);policeCar.name="Police Patrol (prototype)";policeCar.transform.position=new Vector3(0,.7f,-45);policeCar.transform.localScale=new Vector3(2.2f,1.2f,4.2f);policeCar.GetComponent<Renderer>().material.color=new Color(.04f,.12f,.32f);
   PolicePursuitAI policeAI=policeCar.AddComponent<PolicePursuitAI>();policeAI.target=p.transform;policeAI.wanted=wanted;carController.police=policeAI;
   ZavrikPhone phone=new GameObject("ZAVRIK OS").AddComponent<ZavrikPhone>();phone.economy=economy;phone.wanted=wanted;phone.needs=needs;
   SaveGameSystem save=new GameObject("Save System").AddComponent<SaveGameSystem>();save.economy=economy;save.needs=needs;save.wanted=wanted;save.jobs=jobs;save.properties=properties;save.hunting=hunting;save.player=p.transform;
   WildlifeSpawner wildlife=new GameObject("Wildlife Spawner").AddComponent<WildlifeSpawner>();wildlife.animalsToSpawn=45;wildlife.worldSize=new Vector2(6000,6000);wildlife.player=p.transform;wildlife.clock=clock;wildlife.Spawn();
   GameObject marker=GameObject.CreatePrimitive(PrimitiveType.Cylinder);marker.name="Delivery Mission";marker.transform.position=new Vector3(0,.15f,-18);marker.transform.localScale=new Vector3(2,.2f,2);marker.GetComponent<Renderer>().material.color=Color.yellow;MissionSystem mission=marker.AddComponent<MissionSystem>();mission.economy=economy;mission.player=p.transform;carController.mission=mission;
   GameHUD hud=new GameObject("HUD").AddComponent<GameHUD>();hud.economy=economy;hud.mission=mission;hud.needs=needs;hud.wanted=wanted;hud.jobs=jobs;hud.clock=clock;hud.citizens=citizens;
   CitySystemsPanel panel=new GameObject("City Systems UI").AddComponent<CitySystemsPanel>();panel.economy=economy;panel.properties=properties;panel.jobs=jobs;panel.needs=needs;panel.player=p.transform;panel.cameraRig=cameraRig;panel.worldStreamer=world;panel.police=policeAI;panel.mission=mission;
   GameObject sun=new GameObject("Sun");Light sunLight=sun.AddComponent<Light>();sunLight.type=LightType.Directional;clock.sun=sunLight;sun.transform.rotation=Quaternion.Euler(50,-30,0);RenderSettings.ambientLight=new Color(.55f,.58f,.62f);Cursor.lockState=CursorLockMode.Locked;
  }
 }
}