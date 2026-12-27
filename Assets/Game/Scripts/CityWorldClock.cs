using UnityEngine;
namespace MiniGTA {
 /// <summary>Shared 24-hour city clock with a simple dynamic daylight cycle.</summary>
 public class CityWorldClock:MonoBehaviour {
  [Range(4,120)]public float dayLengthMinutes=24f;
  [Range(0,23.99f)]public float startHour=7.5f;
  public Light sun;
  public float CurrentHour{get;private set;}
  public int DayNumber{get;private set;}=1;
  public bool IsNight{get{return CurrentHour<6f||CurrentHour>=20f;}}
  public string TimeLabel{get{int h=Mathf.FloorToInt(CurrentHour);int m=Mathf.FloorToInt((CurrentHour-h)*60f);return h.ToString("00")+":"+m.ToString("00");}}
  void Awake(){CurrentHour=startHour;}
  void Update(){
   CurrentHour+=Time.deltaTime*24f/(Mathf.Max(4f,dayLengthMinutes)*60f);
   if(CurrentHour>=24f){CurrentHour%=24f;DayNumber++;}
   UpdateDaylight();
  }
  void UpdateDaylight(){
   float daylight=Mathf.Clamp01(Mathf.Sin((CurrentHour-6f)/12f*Mathf.PI));
   if(sun){sun.transform.rotation=Quaternion.Euler(CurrentHour/24f*360f-90f,170f,0);sun.intensity=Mathf.Lerp(.06f,1.1f,daylight);}
   RenderSettings.ambientLight=Color.Lerp(new Color(.12f,.15f,.23f),new Color(.62f,.64f,.67f),daylight);
  }
  public bool IsBetween(float start,float end){if(start<=end)return CurrentHour>=start&&CurrentHour<end;return CurrentHour>=start||CurrentHour<end;}
 }
}