using UnityEngine;
namespace MiniGTA {
 /// <summary>In-game property, dealership, job and survival menu. B opens properties; V opens dealership.</summary>
 public class CitySystemsPanel:MonoBehaviour {
  public GameEconomy economy;public PropertyBusinessSystem properties;public JobSystem jobs;public SurvivalNeeds needs;
  public Transform player;public ThirdPersonCamera cameraRig;public WorldChunkStreamer worldStreamer;public PolicePursuitAI police;public MissionSystem mission;
  VehicleCatalog catalog;bool visible;int tab;Vector2 scroll;GUIStyle title,body;
  public bool IsOpen { get { return visible; } }
  void Awake(){catalog=Resources.Load<VehicleCatalog>("VehicleCatalog");if(!catalog){catalog=ScriptableObject.CreateInstance<VehicleCatalog>();catalog.hideFlags=HideFlags.DontSave;}}
  void Update(){
   if(ZavrikGameApp.IsPaused)return;
   if(Input.GetKeyDown(KeyCode.B))Open(0);
   if(Input.GetKeyDown(KeyCode.V))Open(1);
   if(visible&&Input.GetKeyDown(KeyCode.Escape))Close();
  }
  void Open(int next){if(visible&&tab==next){Close();return;}visible=true;tab=next;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
  void Close(){visible=false;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;ZavrikGameApp.SuppressPauseForFrame();}
  void OnGUI(){
   if(!visible)return;
   if(title==null){title=new GUIStyle(GUI.skin.label);title.fontSize=22;title.fontStyle=FontStyle.Bold;title.normal.textColor=Color.white;body=new GUIStyle(GUI.skin.label);body.fontSize=15;body.normal.textColor=Color.white;}
   float w=560,h=520,x=(Screen.width-w)*.5f,y=(Screen.height-h)*.5f;
   GUI.color=new Color(.025f,.035f,.07f,.97f);GUI.Box(new Rect(x,y,w,h),GUIContent.none);GUI.color=Color.white;
   GUI.Label(new Rect(x+22,y+15,w-44,32),tab==0?"ZAVRIK CITY — REAL ESTATE & SERVICES":"ZAVRIK CITY — VEHICLE DEALERSHIP",title);
   if(GUI.Button(new Rect(x+w-45,y+15,28,28),"X")){Close();return;}
   if(tab==0)DrawProperties(x,y,w);else DrawVehicles(x,y,w);
   GUI.Label(new Rect(x+22,y+h-35,w-44,24),"B: properties  •  V: dealership  •  ESC: close",body);
  }
  void DrawProperties(float x,float y,float w){
   GUI.Label(new Rect(x+22,y+55,w-44,24),"Balance: $"+(economy?economy.Cash:0),body);
   scroll=GUI.BeginScrollView(new Rect(x+18,y+82,w-36,220),scroll,new Rect(0,0,w-70,properties.listings.Count*54));
   for(int i=0;i<properties.listings.Count;i++){
    PropertyListing item=properties.listings[i];float rowY=i*54;
    GUI.Label(new Rect(8,rowY+4,280,23),item.title+"  •  +$"+item.incomePerMinute+"/min",body);
    GUI.Label(new Rect(8,rowY+27,280,20),"Price: $"+item.price,body);
    GUI.enabled=!item.owned&&economy&&economy.Cash>=item.price;
    if(GUI.Button(new Rect(320,rowY+9,150,32),item.owned?"OWNED":"BUY"))properties.BuyProperty(i);
    GUI.enabled=true;
   }
   GUI.EndScrollView();
   GUI.Label(new Rect(x+22,y+315,w-44,24),"Work: "+(jobs?jobs.CurrentJob.ToString():"—")+(jobs&&jobs.OnShift?" (ON SHIFT)":" (OFF SHIFT)"),body);
   if(GUI.Button(new Rect(x+22,y+345,150,34),"Previous job")&&jobs)jobs.SetJob((CityJob)(((int)jobs.CurrentJob+System.Enum.GetValues(typeof(CityJob)).Length-1)%System.Enum.GetValues(typeof(CityJob)).Length));
   if(GUI.Button(new Rect(x+180,y+345,150,34),"Next job")&&jobs)jobs.SetJob((CityJob)(((int)jobs.CurrentJob+1)%System.Enum.GetValues(typeof(CityJob)).Length));
   if(GUI.Button(new Rect(x+338,y+345,175,34),jobs&&jobs.OnShift?"End shift (F1)":"Start shift (F1)")&&jobs){if(jobs.OnShift)jobs.EndShift();else jobs.StartShift();}
   GUI.Label(new Rect(x+22,y+390,w-44,24),"Needs & supplies",body);
   if(GUI.Button(new Rect(x+22,y+420,150,34),"Meal  $25")&&economy&&needs&&economy.Cash>=25){economy.TrySpend(25);needs.Eat(35);}
   if(GUI.Button(new Rect(x+180,y+420,150,34),"Water  $15")&&economy&&needs&&economy.Cash>=15){economy.TrySpend(15);needs.Drink(40);}
   if(GUI.Button(new Rect(x+338,y+420,175,34),"Rest  +50 energy")&&needs)needs.Sleep(50f/12f);
  }
  void DrawVehicles(float x,float y,float w){
   GUI.Label(new Rect(x+22,y+55,w-44,24),"Balance: $"+(economy?economy.Cash:0)+"  •  Vehicles are spawned beside you",body);
   VehicleSpec[] specs=catalog?catalog.vehicles:null;if(specs==null)return;
   scroll=GUI.BeginScrollView(new Rect(x+18,y+85,w-36,365),scroll,new Rect(0,0,w-70,specs.Length*58));
   for(int i=0;i<specs.Length;i++){
    VehicleSpec spec=specs[i];if(spec==null)continue;float rowY=i*58;
    GUI.Label(new Rect(8,rowY+3,300,23),spec.displayName+"  •  "+spec.vehicleClass,body);
    GUI.Label(new Rect(8,rowY+28,300,20),Mathf.RoundToInt(spec.maxSpeedKph)+" km/h  •  $"+spec.purchasePrice,body);
    GUI.enabled=economy&&economy.Cash>=spec.purchasePrice;
    if(GUI.Button(new Rect(320,rowY+11,150,34),"BUY & SPAWN"))BuyVehicle(spec);
    GUI.enabled=true;
   }
   GUI.EndScrollView();
  }
  void BuyVehicle(VehicleSpec spec){
   if(!economy||!player||economy.Cash<spec.purchasePrice)return;
   if(!economy.TrySpend(spec.purchasePrice))return;
   GameObject car=GameObject.CreatePrimitive(PrimitiveType.Cube);car.transform.position=player.position+player.forward*5+player.right*2;car.transform.rotation=player.rotation;car.transform.localScale=new Vector3(2,1,4);
   car.GetComponent<Renderer>().material.color=new Color(Random.Range(.15f,.9f),Random.Range(.15f,.9f),Random.Range(.15f,.9f));
   ArcadeCarController controller=car.AddComponent<ArcadeCarController>();controller.ApplySpec(spec);controller.cameraRig=cameraRig;controller.worldStreamer=worldStreamer;controller.police=police;controller.mission=mission;
  }
 }
}