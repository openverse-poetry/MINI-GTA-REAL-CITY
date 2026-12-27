using UnityEngine;
namespace MiniGTA {
 /// <summary>Player-facing proximity prompts: T talks to residents, R feeds nearby wildlife.</summary>
 public class NPCInteractionSystem:MonoBehaviour {
  public GameEconomy economy;public float interactionRadius=3.4f;
  CitizenNPCAgent nearestCitizen;WildlifeAgent nearestAnimal;
  CitizenNPCAgent[] citizens=new CitizenNPCAgent[0];WildlifeAgent[] animals=new WildlifeAgent[0];
  float scanTimer,messageTimer;string message="";GUIStyle promptStyle,dialogStyle;
  void Update(){
   if(ZavrikGameApp.IsPaused||Cursor.lockState!=CursorLockMode.Locked)return;
   messageTimer-=Time.deltaTime;scanTimer-=Time.deltaTime;
   if(scanTimer<=0){citizens=FindObjectsOfType<CitizenNPCAgent>();animals=FindObjectsOfType<WildlifeAgent>();scanTimer=.25f;FindNearest();}
   if(Input.GetKeyDown(KeyCode.T)){
    if(nearestCitizen)Show(nearestCitizen.TalkToPlayer(transform));
    else if(nearestAnimal)Show("Это "+nearestAnimal.kind+". "+AnimalText(nearestAnimal.Behaviour));
    else Show("Рядом никого нет.");
   }
   if(Input.GetKeyDown(KeyCode.R)){
    if(nearestAnimal&&nearestAnimal.CanBeFed&&economy&&economy.TrySpend(10)){nearestAnimal.Feed(transform);Show("Ты покормил(а) "+nearestAnimal.kind+". Животное запомнило тебя и будет держаться рядом.");}
    else if(nearestAnimal)Show("Животное пока не готово подойти ближе.");
    else Show("Подойди поближе к животному, чтобы покормить его ($10).");
   }
  }
  void FindNearest(){
   nearestCitizen=null;nearestAnimal=null;float cd=interactionRadius,ad=interactionRadius;
   foreach(CitizenNPCAgent citizen in citizens){if(!citizen)continue;float d=Vector3.Distance(transform.position,citizen.transform.position);if(d<cd){cd=d;nearestCitizen=citizen;}}
   foreach(WildlifeAgent animal in animals){if(!animal)continue;float d=Vector3.Distance(transform.position,animal.transform.position);if(d<ad){ad=d;nearestAnimal=animal;}}
  }
  string AnimalText(WildlifeBehaviour b){switch(b){case WildlifeBehaviour.Fleeing:return "Оно испугано и пытается убежать.";case WildlifeBehaviour.Defending:return "Осторожно: животное защищает свою территорию.";case WildlifeBehaviour.Resting:return "Оно отдыхает.";case WildlifeBehaviour.Grazing:return "Оно ищет корм.";case WildlifeBehaviour.Drinking:return "Оно ищет воду.";case WildlifeBehaviour.Friendly:return "Оно привыкло к тебе.";default:return "Оно исследует окрестности.";}}
  void Show(string text){message=text;messageTimer=5f;}
  void OnGUI(){
   if(promptStyle==null){promptStyle=new GUIStyle(GUI.skin.label);promptStyle.fontSize=16;promptStyle.normal.textColor=Color.white;dialogStyle=new GUIStyle(promptStyle);dialogStyle.wordWrap=true;dialogStyle.fontSize=15;}
   bool hasPrompt=nearestCitizen||nearestAnimal;
   if(hasPrompt){GUI.color=new Color(0,0,0,.72f);GUI.Box(new Rect(12,Screen.height-92,520,72),GUIContent.none);GUI.color=Color.white;string line="";if(nearestCitizen)line+="T — поговорить: "+nearestCitizen.CitizenName+" ("+nearestCitizen.RoleLabel+" · "+nearestCitizen.ActivityLabel+")";if(nearestAnimal){if(line.Length>0)line+="   |   ";line+="R — покормить "+nearestAnimal.kind+" ($10)";}GUI.Label(new Rect(25,Screen.height-84,495,52),line,promptStyle);}
   if(messageTimer>0){GUI.color=new Color(0,0,0,.82f);GUI.Box(new Rect(Screen.width*.5f-260,Screen.height-210,520,104),GUIContent.none);GUI.color=Color.white;GUI.Label(new Rect(Screen.width*.5f-245,Screen.height-198,490,82),message,dialogStyle);}
  }
 }
}