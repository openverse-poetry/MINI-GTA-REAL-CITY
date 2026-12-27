using System;
using UnityEngine;

namespace MiniGTA {
    [Serializable]
    public class MiniGTASaveData {
        public int cash;
        public float hunger, thirst, energy;
        public int wantedStars;
        public int completedJobTasks;
        public float playerX, playerY, playerZ;
    }

    /// <summary>Local single-player save/load using Unity PlayerPrefs JSON.</summary>
    public class SaveGameSystem : MonoBehaviour {
        public GameEconomy economy;
        public SurvivalNeeds needs;
        public WantedSystem wanted;
        public JobSystem jobs;
        public Transform player;
        const string SaveKey="MINI_GTA_REAL_CITY_SAVE_V1";

        public void Save() {
            MiniGTASaveData data=new MiniGTASaveData();
            data.cash=economy?economy.Cash:0;
            if (needs) { data.hunger=needs.Hunger; data.thirst=needs.Thirst; data.energy=needs.Energy; }
            if (wanted) data.wantedStars=wanted.Stars;
            if (jobs) data.completedJobTasks=jobs.completedTasks;
            if (player) { data.playerX=player.position.x; data.playerY=player.position.y; data.playerZ=player.position.z; }
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
        public bool Load() {
            if (!PlayerPrefs.HasKey(SaveKey)) return false;
            MiniGTASaveData data=JsonUtility.FromJson<MiniGTASaveData>(PlayerPrefs.GetString(SaveKey));
            if (data==null) return false;
            if (economy) economy.Cash=data.cash;
            if (needs) { needs.Hunger=data.hunger; needs.Thirst=data.thirst; needs.Energy=data.energy; }
            if (wanted) wanted.Stars=Mathf.Clamp(data.wantedStars,0,5);\n            if (jobs) jobs.RestoreCompletedTasks(data.completedJobTasks);
            if (player) player.position=new Vector3(data.playerX,data.playerY,data.playerZ);
            return true;
        }
        void Update() {
            if (Input.GetKeyDown(KeyCode.F5)) Save();
            if (Input.GetKeyDown(KeyCode.F9)) Load();
        }
    }
}