using UnityEngine;
namespace MiniGTA {
 /// <summary>Spawns wildlife agents and connects them to the shared city clock and player.</summary>
 public class WildlifeSpawner:MonoBehaviour {
  public int animalsToSpawn=35;public Vector2 worldSize=new Vector2(6000,6000);public int seed=2027;
  public Transform player;public CityWorldClock clock;public int SpawnedCount{get;private set;}
  [ContextMenu("Spawn Wildlife")]
  public void Spawn(){
   if(SpawnedCount>0)return;Random.State previous=Random.state;Random.InitState(seed);
   for(int i=0;i<animalsToSpawn;i++){
    WildlifeKind kind;
    if(i<6)kind=(i%3==0)?WildlifeKind.Deer:((i%3==1)?WildlifeKind.Hare:WildlifeKind.Bird);
    else kind=(WildlifeKind)Random.Range(0,7);
    Vector2 point;
    if(player&&i<6){Vector2 offset=Random.insideUnitCircle.normalized*Random.Range(12f,28f);point=new Vector2(player.position.x+offset.x,player.position.z+offset.y);}
    else if(i<12){point=Random.insideUnitCircle*105f;}
    else point=new Vector2(Random.Range(-worldSize.x*.5f,worldSize.x*.5f),Random.Range(-worldSize.y*.5f,worldSize.y*.5f));
    GameObject animal=new GameObject(kind+" wildlife");animal.transform.position=new Vector3(point.x,-.35f,point.y);
    WildlifeAgent agent=animal.AddComponent<WildlifeAgent>();float speed=kind==WildlifeKind.Hare||kind==WildlifeKind.Fox?3.2f:1.8f;float radius=Random.Range(10f,32f);
    agent.Initialize(kind,speed,radius,player,clock);SpawnedCount++;
   }
   Random.state=previous;
  }
 }
}