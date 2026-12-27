using UnityEngine;
namespace MiniGTA {
 public enum CitizenRole { Shopkeeper, Builder, Doctor, Mechanic, Courier, Student, Security, Resident }
 public enum CitizenActivity { Sleeping, AtHome, Commuting, Working, Eating, Leisure, Talking }
 /// <summary>Autonomous town resident with a daily routine, simple collision-aware steering and procedural body animation.</summary>
 public class CitizenNPCAgent:MonoBehaviour {
  public string CitizenName;public CitizenRole Role;public Transform Player;public CityWorldClock Clock;
  public float walkSpeed=1.65f;public int Friendship{get;private set;}
  public CitizenActivity Activity{get;private set;}
  CharacterController controller;Vector3 home,work,leisure,destination;float verticalVelocity,thinkTimer,chatTimer,stepPhase;string activityText="At home";
  Transform torso,head,leftArm,rightArm,leftLeg,rightLeg;
  public string RoleLabel{get{return Role.ToString();}}
  public string ActivityLabel{get{return chatTimer>0?"Talking":activityText;}}
  public void Initialize(string displayName,CitizenRole role,Vector3 homePoint,Vector3 workPoint,Vector3 leisurePoint,Transform player,CityWorldClock clock){
   CitizenName=displayName;Role=role;home=homePoint;work=workPoint;leisure=leisurePoint;Player=player;Clock=clock;
   controller=gameObject.AddComponent<CharacterController>();controller.height=1.85f;controller.radius=.29f;controller.center=new Vector3(0,.92f,0);controller.stepOffset=.3f;
   BuildVisuals();SetSchedule(true);
  }
  void Update(){
   if(!Clock)return;
   thinkTimer-=Time.deltaTime;if(thinkTimer<=0){SetSchedule(false);thinkTimer=3f;}
   bool walking=Vector3.Distance(new Vector3(transform.position.x,0,transform.position.z),new Vector3(destination.x,0,destination.z))>.9f;
   if(chatTimer>0){chatTimer-=Time.deltaTime;FacePlayer();walking=false;}
   else if(walking)MoveToDestination();
   else if(Player&&Vector3.Distance(Player.position,transform.position)<5f)FacePlayer();
   Animate(walking&&chatTimer<=0);
  }
  void SetSchedule(bool force){
   if(!Clock)return;float h=Clock.CurrentHour;Vector3 next;CitizenActivity nextActivity;string label;
   if(h>=22f||h<5.5f){next=home;nextActivity=CitizenActivity.Sleeping;label="Sleeping at home";}
   else if(h<7f){next=home;nextActivity=CitizenActivity.AtHome;label="Getting ready for the day";}
   else if(h<8f){next=work;nextActivity=CitizenActivity.Commuting;label="Going to work";}
   else if(h<12f){next=work;nextActivity=CitizenActivity.Working;label=WorkLabel();}
   else if(h<13f){next=leisure;nextActivity=CitizenActivity.Eating;label="Having lunch";}
   else if(h<17.5f){next=work;nextActivity=CitizenActivity.Working;label=WorkLabel();}
   else if(h<20.5f){next=leisure;nextActivity=CitizenActivity.Leisure;label="Free time";}
   else{next=home;nextActivity=CitizenActivity.Commuting;label="Heading home";}
   if(force||nextActivity!=Activity||Vector3.Distance(destination,next)>2f){destination=next;Activity=nextActivity;activityText=label;}
  }
  string WorkLabel(){switch(Role){case CitizenRole.Shopkeeper:return "Working at the shop";case CitizenRole.Builder:return "Working on a building";case CitizenRole.Doctor:return "At the clinic";case CitizenRole.Mechanic:return "Repairing vehicles";case CitizenRole.Courier:return "Sorting deliveries";case CitizenRole.Student:return "Studying";case CitizenRole.Security:return "On security duty";default:return "At work";}}
  void MoveToDestination(){
   Vector3 offset=destination-transform.position;offset.y=0;if(offset.sqrMagnitude<.01f)return;
   Vector3 direction=offset.normalized;Vector3 origin=transform.position+Vector3.up*.75f;
   RaycastHit hit;
   if(Physics.Raycast(origin,direction,out hit,1.1f)){
    if(hit.transform!=transform&&!hit.transform.IsChildOf(transform)){
     Vector3 left=Quaternion.Euler(0,-55,0)*direction;Vector3 right=Quaternion.Euler(0,55,0)*direction;
     bool leftBlocked=Physics.Raycast(origin,left,.9f);bool rightBlocked=Physics.Raycast(origin,right,.9f);
     if(!leftBlocked)direction=left;else if(!rightBlocked)direction=right;else direction=Vector3.zero;
    }
   }
   if(direction.sqrMagnitude>.1f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(direction),180f*Time.deltaTime);
   if(controller){if(controller.isGrounded&&verticalVelocity<0)verticalVelocity=-2f;verticalVelocity-=22f*Time.deltaTime;controller.Move((direction*walkSpeed+Vector3.up*verticalVelocity)*Time.deltaTime);}
   else transform.position+=direction*walkSpeed*Time.deltaTime;
  }
  void FacePlayer(){if(!Player)return;Vector3 d=Player.position-transform.position;d.y=0;if(d.sqrMagnitude>.1f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(d),240f*Time.deltaTime);}
  public string TalkToPlayer(Transform player){
   Player=player;chatTimer=4.5f;Friendship=Mathf.Min(10,Friendship+1);FacePlayer();
   string greeting=Friendship>=4?"Хорошо снова тебя видеть!":"Привет! Рад встрече.";
   string detail;
   switch(Activity){case CitizenActivity.Working:detail=" Сейчас занят: "+activityText.ToLower()+".";
    break;case CitizenActivity.Sleeping:detail=" Я обычно уже сплю в это время.";
    break;case CitizenActivity.Eating:detail=" Сейчас у меня обеденный перерыв.";
    break;case CitizenActivity.Leisure:detail=" После работы люблю отдохнуть в городе.";
    break;default:detail=" Мой обычный маршрут зависит от времени суток.";break;}
   return greeting+" Я "+CitizenName+", работаю: "+RoleLabel+"."+detail;
  }
  void BuildVisuals(){
   Material skin=Make(new Color(.72f,.52f,.39f));Material shirt=Make(RoleColor());Material trousers=Make(new Color(.12f,.17f,.23f));Material hair=Make(new Color(.12f,.085f,.06f));
   torso=Part("Torso",transform,new Vector3(0,1.12f,0),PrimitiveType.Capsule,new Vector3(.42f,.52f,.27f),shirt);
   head=Part("Head",transform,new Vector3(0,1.82f,0),PrimitiveType.Sphere,new Vector3(.29f,.31f,.29f),skin);
   Part("Hair",head,new Vector3(0,.55f,0),PrimitiveType.Sphere,new Vector3(1.02f,.42f,1.02f),hair);
   leftArm=Limb("Left arm",new Vector3(-.43f,1.42f,0),skin);rightArm=Limb("Right arm",new Vector3(.43f,1.42f,0),skin);
   leftLeg=Limb("Left leg",new Vector3(-.17f,.78f,0),trousers);rightLeg=Limb("Right leg",new Vector3(.17f,.78f,0),trousers);
  }
  Color RoleColor(){switch(Role){case CitizenRole.Doctor:return new Color(.8f,.83f,.86f);case CitizenRole.Security:return new Color(.08f,.18f,.32f);case CitizenRole.Builder:return new Color(.82f,.42f,.12f);case CitizenRole.Mechanic:return new Color(.25f,.32f,.38f);case CitizenRole.Student:return new Color(.2f,.32f,.65f);case CitizenRole.Shopkeeper:return new Color(.18f,.48f,.34f);case CitizenRole.Courier:return new Color(.7f,.28f,.12f);default:return new Color(.38f,.34f,.52f);}}
  Transform Limb(string partName,Vector3 pos,Material mat){GameObject pivot=new GameObject(partName);pivot.transform.SetParent(transform,false);pivot.transform.localPosition=pos;GameObject mesh=GameObject.CreatePrimitive(PrimitiveType.Capsule);mesh.name="Mesh";mesh.transform.SetParent(pivot.transform,false);mesh.transform.localPosition=new Vector3(0,-.24f,0);mesh.transform.localScale=new Vector3(.16f,.29f,.16f);Collider c=mesh.GetComponent<Collider>();if(c)Destroy(c);mesh.GetComponent<Renderer>().sharedMaterial=mat;return pivot.transform;}
  Transform Part(string partName,Transform parent,Vector3 pos,PrimitiveType shape,Vector3 scale,Material mat){GameObject g=GameObject.CreatePrimitive(shape);g.name=partName;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=scale;Collider c=g.GetComponent<Collider>();if(c)Destroy(c);g.GetComponent<Renderer>().sharedMaterial=mat;return g.transform;}
  Material Make(Color color){Shader s=Shader.Find("Universal Render Pipeline/Lit");if(s==null)s=Shader.Find("Standard");Material m=new Material(s);m.color=color;return m;}
  void Animate(bool walking){stepPhase+=Time.deltaTime*(walking?walkSpeed*5f:1.6f);float swing=walking?Mathf.Sin(stepPhase)*.48f:Mathf.Sin(stepPhase)*.035f;if(leftLeg)leftLeg.localRotation=Quaternion.Euler(swing*Mathf.Rad2Deg,0,0);if(rightLeg)rightLeg.localRotation=Quaternion.Euler(-swing*Mathf.Rad2Deg,0,0);if(leftArm)leftArm.localRotation=Quaternion.Euler(-swing*35f,0,0);if(rightArm)rightArm.localRotation=Quaternion.Euler(swing*35f,0,0);if(torso)torso.localPosition=new Vector3(0,1.12f+(walking?Mathf.Abs(Mathf.Sin(stepPhase))*.035f:0),0);}
 }
}