using UnityEngine;
namespace MiniGTA {
 public class GameHUD : MonoBehaviour {
  public GameEconomy economy; public MissionSystem mission; GUIStyle normal,heading;
  void OnGUI(){if(normal==null){normal=new GUIStyle(GUI.skin.label);normal.fontSize=18;normal.normal.textColor=Color.white;heading=new GUIStyle(normal);heading.fontSize=23;heading.fontStyle=FontStyle.Bold;}GUI.color=new Color(0,0,0,.7f);GUI.Box(new Rect(15,15,340,140),GUIContent.none);GUI.color=Color.white;GUI.Label(new Rect(28,22,320,32),"MINI GTA: REAL CITY",heading);GUI.Label(new Rect(28,58,300,26),"CASH: $"+(economy?economy.Cash:0),normal);GUI.Label(new Rect(28,88,310,25),mission&&mission.IsNear?"F — DELIVERY (+$250)":"WASD move | Shift sprint | Space jump",normal);GUI.Label(new Rect(28,116,310,25),"E near car to enter/exit | Mouse camera",normal);}
 }
}