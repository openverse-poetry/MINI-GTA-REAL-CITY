using System;
using UnityEngine;
namespace MiniGTA {
 [Serializable]public class MiniGTASaveData{
  public int cash,wantedStars,completedJobTasks,ownedProperties,fishCaught,trophiesSold;
  public float hunger,thirst,energy,playerX,playerY,playerZ;
  public int currentJob;
 }
 public class SaveGameSystem:MonoBehaviour{
  public GameEconomy economy;public SurvivalNeeds needs;public WantedSystem wanted;public JobSystem jobs;public PropertyBusinessSystem properties;public HuntingFishingSystem hunting;public Transform player;
  public float autoSaveInterval=180f;float autoSaveTimer;
  const string SaveKey="MINI_GTA_REAL_CITY_SAVE_V2";
  public void Save(){
   MiniGTASaveData d=new MiniGTASaveData();d.cash=economy?economy.Cash:0;
   if(needs){d.hunger=needs.Hunger;d.thirst=needs.Thirst;d.energy=needs.Energy;}
   if(wanted)d.wantedStars=wanted.Stars;if(jobs){d.completedJobTasks=jobs.completedTasks;d.currentJob=(int)jobs.CurrentJob;}
   if(properties)d.ownedProperties=properties.GetOwnedMask();if(hunting){d.fishCaught=hunting.fishCaught;d.trophiesSold=hunting.trophiesSold;}
   if(player){d.playerX=player.position.x;d.playerY=player.position.y;d.playerZ=player.position.z;}
   PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(d));PlayerPrefs.Save();
  }
  public bool Load(){
   if(!PlayerPrefs.HasKey(SaveKey))return false;
   MiniGTASaveData d=JsonUtility.FromJson<MiniGTASaveData>(PlayerPrefs.GetString(SaveKey));if(d==null)return false;
   if(economy)economy.SetCash(d.cash);if(needs)needs.Restore(d.hunger,d.thirst,d.energy);if(wanted)wanted.RestoreStars(d.wantedStars);
   if(jobs){jobs.RestoreCompletedTasks(d.completedJobTasks);jobs.SetJob((CityJob)Mathf.Clamp(d.currentJob,0,System.Enum.GetValues(typeof(CityJob)).Length-1));}
   if(properties)properties.RestoreOwnedMask(d.ownedProperties);if(hunting)hunting.RestoreProgress(d.fishCaught,d.trophiesSold);
   if(player)player.position=new Vector3(d.playerX,d.playerY,d.playerZ);return true;
  }
  void Update(){
   if(Input.GetKeyDown(KeyCode.F5))Save();
   if(Input.GetKeyDown(KeyCode.F9))Load();
   if(!ZavrikGameApp.IsPaused){autoSaveTimer+=Time.deltaTime;if(autoSaveTimer>=Mathf.Max(30f,autoSaveInterval)){autoSaveTimer=0;Save();}}
  }
  void OnApplicationPause(bool paused){if(paused)Save();}
  void OnApplicationQuit(){Save();}
 }
}