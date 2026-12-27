using UnityEngine;
namespace MiniGTA {
 public enum WildlifeKind{Wolf,Bear,Fox,Hare,Deer,Boar,Bird}
 public enum WildlifeBehaviour{Wandering,Grazing,Drinking,Resting,Fleeing,Defending,Friendly}
 /// <summary>Wild animal AI with day/night activity, food-seeking, threat responses and procedural gait.</summary>
 public class WildlifeAgent:MonoBehaviour {
  public WildlifeKind kind;public WildlifeBehaviour Behaviour{get;private set;}=WildlifeBehaviour.Wandering;
  public float moveSpeed=2f,roamRadius=18f,awarenessRadius=10f;public Transform Player;public CityWorldClock Clock;
  public bool CanBeFed{get{return Time.time>=friendlyUntil;}}
  Vector3 home,destination;float chooseTimer,friendlyUntil,fleeTimer,stepPhase,dwellTimer;Transform body,head,leftFront,rightFront,leftBack,rightBack,leftWing,rightWing;
  public void Initialize(WildlifeKind animal,float speed,float radius,Transform player,CityWorldClock clock){
   kind=animal;moveSpeed=speed;roamRadius=radius;Player=player;Clock=clock;home=transform.position;BuildVisuals();PickDestination();
  }
  void Update(){
   chooseTimer-=Time.deltaTime;
   if(Player){
    float distance=Vector3.Distance(transform.position,Player.position);
    if(Time.time<friendlyUntil){Behaviour=WildlifeBehaviour.Friendly;destination=Player.position+Player.right*1.7f;if(distance>2.3f)MoveTo(destination,moveSpeed*.85f);else Face(Player.position);Animate(distance>2.5f);return;}
    if(distance<awarenessRadius){
     if(IsAggressive()){Behaviour=WildlifeBehaviour.Defending;if(distance>2.8f)MoveTo(Player.position,moveSpeed*1.25f);else Face(Player.position);Animate(distance>3f);return;}
     Behaviour=WildlifeBehaviour.Fleeing;Vector3 away=(transform.position-Player.position);away.y=0;if(away.sqrMagnitude<.1f)away=transform.forward;destination=transform.position+away.normalized*roamRadius;fleeTimer=4f;MoveTo(destination,moveSpeed*2.2f);Animate(true);return;
    }
   }
   if(fleeTimer>0){fleeTimer-=Time.deltaTime;Behaviour=WildlifeBehaviour.Fleeing;MoveTo(destination,moveSpeed*1.5f);Animate(true);return;}
   ChooseDailyBehaviour();
   if(Behaviour==WildlifeBehaviour.Wandering||Behaviour==WildlifeBehaviour.Grazing||Behaviour==WildlifeBehaviour.Drinking){
    if(FlatDistance(destination,transform.position)>1.1f){MoveTo(destination,Behaviour==WildlifeBehaviour.Grazing?moveSpeed*.45f:moveSpeed);Animate(true);}
    else{dwellTimer-=Time.deltaTime;Animate(false);if(dwellTimer<=0)chooseTimer=0;}
   }else Animate(false);
  }
  void ChooseDailyBehaviour(){
   if(Clock&&Clock.IsNight&&kind!=WildlifeKind.Wolf&&kind!=WildlifeKind.Fox){Behaviour=WildlifeBehaviour.Resting;return;}
   if(chooseTimer>0)return;
   int action=Random.Range(0,4);Behaviour=action==0?WildlifeBehaviour.Grazing:(action==1?WildlifeBehaviour.Drinking:WildlifeBehaviour.Wandering);
   Vector2 p=Random.insideUnitCircle*roamRadius;destination=home+new Vector3(p.x,0,p.y);
   chooseTimer=Random.Range(8f,15f);dwellTimer=Random.Range(3f,7f);
  }
  bool IsAggressive(){return kind==WildlifeKind.Wolf||kind==WildlifeKind.Bear||kind==WildlifeKind.Boar;}
  void PickDestination(){Vector2 p=Random.insideUnitCircle*roamRadius;destination=home+new Vector3(p.x,0,p.y);chooseTimer=Random.Range(5f,11f);}
  float FlatDistance(Vector3 a,Vector3 b){a.y=0;b.y=0;return Vector3.Distance(a,b);}
  void MoveTo(Vector3 point,float speed){
   Vector3 d=point-transform.position;d.y=0;if(d.sqrMagnitude<.02f)return;Vector3 dir=d.normalized;transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(dir),220f*Time.deltaTime);transform.position+=dir*speed*Time.deltaTime;
  }
  void Face(Vector3 point){Vector3 d=point-transform.position;d.y=0;if(d.sqrMagnitude>.05f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(d),180f*Time.deltaTime);}
  public void Feed(Transform feeder){if(!feeder||!CanBeFed)return;Player=feeder;friendlyUntil=Time.time+45f;Behaviour=WildlifeBehaviour.Friendly;destination=feeder.position;chooseTimer=0;}
  void BuildVisuals(){
   Material fur=Make(FurColor());Material light=Make(new Color(.82f,.75f,.61f));Material dark=Make(new Color(.16f,.13f,.12f));
   if(kind==WildlifeKind.Bird){
    body=Part("Body",new Vector3(0,1.15f,0),PrimitiveType.Sphere,new Vector3(.42f,.36f,.56f),fur);
    head=Part("Head",new Vector3(0,1.42f,.37f),PrimitiveType.Sphere,new Vector3(.28f,.27f,.28f),fur);
    leftWing=Wing("Left wing",new Vector3(-.32f,1.23f,0),fur);rightWing=Wing("Right wing",new Vector3(.32f,1.23f,0),fur);
    Part("Beak",new Vector3(0,1.39f,.64f),PrimitiveType.Cube,new Vector3(.12f,.1f,.24f),light);
   }else{
    body=Part("Body",new Vector3(0,.64f,0),PrimitiveType.Capsule,new Vector3(.64f,.55f,1.12f),fur);body.localRotation=Quaternion.Euler(90,0,0);
    head=Part("Head",new Vector3(0,.83f,.68f),PrimitiveType.Sphere,new Vector3(.42f,.4f,.42f),fur);
    Part("Muzzle",new Vector3(0,.72f,.94f),PrimitiveType.Sphere,new Vector3(.24f,.2f,.3f),light);
    Part("Tail",new Vector3(0,.65f,-.7f),PrimitiveType.Capsule,new Vector3(.14f,.38f,.14f),dark).localRotation=Quaternion.Euler(35,0,0);
    leftFront=Limb("Front left",new Vector3(-.28f,.5f,.42f),dark);rightFront=Limb("Front right",new Vector3(.28f,.5f,.42f),dark);
    leftBack=Limb("Back left",new Vector3(-.28f,.5f,-.42f),dark);rightBack=Limb("Back right",new Vector3(.28f,.5f,-.42f),dark);
   }
  }
  Color FurColor(){switch(kind){case WildlifeKind.Wolf:return new Color(.36f,.38f,.4f);case WildlifeKind.Bear:return new Color(.25f,.16f,.1f);case WildlifeKind.Fox:return new Color(.75f,.32f,.08f);case WildlifeKind.Hare:return new Color(.58f,.52f,.43f);case WildlifeKind.Deer:return new Color(.55f,.34f,.17f);case WildlifeKind.Boar:return new Color(.32f,.22f,.17f);default:return new Color(.2f,.3f,.34f);}}
  Transform Part(string n,Vector3 pos,PrimitiveType type,Vector3 scale,Material mat){GameObject g=GameObject.CreatePrimitive(type);g.name=n;g.transform.SetParent(transform,false);g.transform.localPosition=pos;g.transform.localScale=scale;Collider c=g.GetComponent<Collider>();if(c)Destroy(c);g.GetComponent<Renderer>().sharedMaterial=mat;return g.transform;}
  Transform Limb(string n,Vector3 pos,Material mat){GameObject p=new GameObject(n);p.transform.SetParent(transform,false);p.transform.localPosition=pos;GameObject mesh=GameObject.CreatePrimitive(PrimitiveType.Capsule);mesh.transform.SetParent(p.transform,false);mesh.transform.localPosition=new Vector3(0,-.24f,0);mesh.transform.localScale=new Vector3(.14f,.29f,.14f);Collider c=mesh.GetComponent<Collider>();if(c)Destroy(c);mesh.GetComponent<Renderer>().sharedMaterial=mat;return p.transform;}
  Transform Wing(string n,Vector3 pos,Material mat){GameObject p=new GameObject(n);p.transform.SetParent(transform,false);p.transform.localPosition=pos;GameObject mesh=GameObject.CreatePrimitive(PrimitiveType.Capsule);mesh.transform.SetParent(p.transform,false);mesh.transform.localPosition=new Vector3(0,0,.03f);mesh.transform.localScale=new Vector3(.12f,.12f,.48f);mesh.transform.localRotation=Quaternion.Euler(0,0,90);Collider c=mesh.GetComponent<Collider>();if(c)Destroy(c);mesh.GetComponent<Renderer>().sharedMaterial=mat;return p.transform;}
  Material Make(Color c){Shader s=Shader.Find("Universal Render Pipeline/Lit");if(s==null)s=Shader.Find("Standard");Material m=new Material(s);m.color=c;return m;}
  void Animate(bool moving){stepPhase+=Time.deltaTime*(moving?moveSpeed*5f:1.5f);float a=moving?Mathf.Sin(stepPhase)*.55f:Mathf.Sin(stepPhase)*.025f;if(head)head.localRotation=Quaternion.Euler(!moving&&(Behaviour==WildlifeBehaviour.Grazing||Behaviour==WildlifeBehaviour.Drinking)?Mathf.Sin(stepPhase*2)*12f:0,0,0);if(leftFront)leftFront.localRotation=Quaternion.Euler(a*Mathf.Rad2Deg,0,0);if(rightFront)rightFront.localRotation=Quaternion.Euler(-a*Mathf.Rad2Deg,0,0);if(leftBack)leftBack.localRotation=Quaternion.Euler(-a*Mathf.Rad2Deg,0,0);if(rightBack)rightBack.localRotation=Quaternion.Euler(a*Mathf.Rad2Deg,0,0);if(body&&kind==WildlifeKind.Bird){body.localPosition=new Vector3(0,1.15f+(moving?Mathf.Abs(Mathf.Sin(stepPhase))*.06f:0),0);if(leftWing)leftWing.localRotation=Quaternion.Euler(0,0,Mathf.Sin(stepPhase*2)*35f);if(rightWing)rightWing.localRotation=Quaternion.Euler(0,0,-Mathf.Sin(stepPhase*2)*35f);}else if(body)body.localPosition=new Vector3(0,.64f+(moving?Mathf.Abs(Mathf.Sin(stepPhase))*.025f:0),0);}
 }
}