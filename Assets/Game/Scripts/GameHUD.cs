using UnityEngine;
namespace MiniGTA {
 public class GameHUD:MonoBehaviour{
  public GameEconomy economy;public MissionSystem mission;public SurvivalNeeds needs;public WantedSystem wanted;public JobSystem jobs;
  public CityWorldClock clock;public CityNPCSpawner citizens;
  GUIStyle normal,heading;
  void OnGUI(){
   if(normal==null){normal=new GUIStyle(GUI.skin.label);normal.fontSize=15;normal.normal.textColor=Color.white;heading=new GUIStyle(normal);heading.fontSize=20;heading.fontStyle=FontStyle.Bold;}
   GUI.color=new Color(0,0,0,.72f);GUI.Box(new Rect(12,12,390,265),GUIContent.none);GUI.color=Color.white;
   GUI.Label(new Rect(25,18,360,28),"ZAVRIK CITY / MINI GTA",heading);
   GUI.Label(new Rect(25,51,350,22),"TIME  "+(clock?clock.TimeLabel:"07:30")+"  DAY "+(clock?clock.DayNumber:1),normal);
   GUI.Label(new Rect(25,75,350,22),"CASH  $"+(economy?economy.Cash:0),normal);
   GUI.Label(new Rect(25,99,350,22),"WANTED  "+(wanted?new string('★',wanted.Stars):"—"),normal);
   GUI.Label(new Rect(25,123,360,22),"HUNGER "+(needs?Mathf.RoundToInt(needs.Hunger):0)+"  THIRST "+(needs?Mathf.RoundToInt(needs.Thirst):0)+"  ENERGY "+(needs?Mathf.RoundToInt(needs.Energy):0),normal);
   GUI.Label(new Rect(25,147,360,22),"JOB "+(jobs?jobs.CurrentJob.ToString():"—")+(jobs&&jobs.OnShift?"  • ON SHIFT":""),normal);
   GUI.Label(new Rect(25,171,360,22),"CITIZENS "+(citizens?citizens.Population:0)+"  •  WILDLIFE IN THE CITY",normal);
   GUI.Label(new Rect(25,195,360,22),mission&&mission.IsNear?"F — DELIVERY (+$250)":"WASD move • Shift sprint • Space jump",normal);
   GUI.Label(new Rect(25,219,365,22),"T talk • R feed animal • B properties • V cars",normal);
   GUI.Label(new Rect(25,243,365,22),"F1/F2 job • H hunt • G fish • F5/F9 save/load",normal);
  }
 }
}