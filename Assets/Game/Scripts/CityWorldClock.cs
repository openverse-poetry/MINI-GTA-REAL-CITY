using UnityEngine;
namespace MiniGTA {
 /// <summary>Shared 24-hour city clock. One complete in-game day takes dayLengthMinutes of real time.</summary>
 public class CityWorldClock:MonoBehaviour {
  [Range(4,120)]public float dayLengthMinutes=24f;
  [Range(0,23.99f)]public float startHour=7.5f;
  public float CurrentHour{get;private set;}
  public int DayNumber{get;private set;}=1;
  public bool IsNight{get{return CurrentHour<6f||CurrentHour>=20f;}}
  public string TimeLabel{get{int h=Mathf.FloorToInt(CurrentHour);int m=Mathf.FloorToInt((CurrentHour-h)*60f);return h.ToString("00")+":"+m.ToString("00");}}
  void Awake(){CurrentHour=startHour;}
  void Update(){float previous=CurrentHour;CurrentHour+=Time.deltaTime*24f/(Mathf.Max(4f,dayLengthMinutes)*60f);if(CurrentHour>=24f){CurrentHour%=24f;DayNumber++;}}
  public bool IsBetween(float start,float end){if(start<=end)return CurrentHour>=start&&CurrentHour<end;return CurrentHour>=start||CurrentHour<end;}
 }
}