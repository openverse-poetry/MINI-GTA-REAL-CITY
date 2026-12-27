using UnityEngine;
namespace MiniGTA {
 /// <summary>Populates the central town with residents whose homes, workplaces and leisure spots lie along sidewalks.</summary>
 public class CityNPCSpawner:MonoBehaviour {
  public int citizenCount=20;public CityWorldClock clock;public Transform player;public int seed=2042;
  public int Population{get;private set;}
  static readonly string[] names={"Alex","Mila","Daniil","Sofia","Mark","Anya","Leo","Nika","Timur","Eva","Max","Lena","Ilya","Kira","Artem","Nora","Oleg","Mira","Ivan","Zoe","Kirill","Alina"};
  readonly CitizenRole[] roles={CitizenRole.Shopkeeper,CitizenRole.Builder,CitizenRole.Doctor,CitizenRole.Mechanic,CitizenRole.Courier,CitizenRole.Student,CitizenRole.Security,CitizenRole.Resident};
  void Start(){if(Population==0)Spawn();}
  public void Spawn(){
   if(Population>0)return;Random.State previous=Random.state;Random.InitState(seed);
   for(int i=0;i<citizenCount;i++){
    CitizenRole role=roles[i%roles.Length];Vector3 home=(player&&i<6)?player.position+new Vector3(Random.Range(-12f,12f),-1f,Random.Range(-12f,12f)):SidewalkPoint();Vector3 work=SidewalkPoint();Vector3 leisure=SidewalkPoint();
    GameObject citizen=new GameObject("Citizen "+names[i%names.Length]);citizen.transform.position=home;
    CitizenNPCAgent agent=citizen.AddComponent<CitizenNPCAgent>();agent.Initialize(names[i%names.Length],role,home,work,leisure,player,clock);Population++;
   }
   Random.state=previous;
  }
  Vector3 SidewalkPoint(){
   bool vertical=Random.value>.5f;int street=Random.Range(-3,4);float along=Random.Range(-205f,205f);float side=(Random.value>.5f?1f:-1f)*7.5f;
   return vertical?new Vector3(street*55f+side,0,along):new Vector3(along,0,street*55f+side);
  }
 }
}