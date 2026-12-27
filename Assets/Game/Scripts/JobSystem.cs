using System;
using UnityEngine;

namespace MiniGTA {
    public enum CityJob { TaxiDriver, Trucker, PoliceOfficer, Mechanic, Courier, Farmer, Entrepreneur }

    /// <summary>Small job loop. Attach to a scene object and call StartShift/CompleteShift from UI or NPCs.</summary>
    public class JobSystem : MonoBehaviour {
        public GameEconomy economy;
        public CityJob CurrentJob = CityJob.Courier;
        public bool OnShift { get; private set; }
        public int completedTasks { get; private set; }
        public event Action<CityJob,bool> ShiftChanged;
        public event Action<int> TaskPaid;

        void Update() {
            if (Input.GetKeyDown(KeyCode.F1)) { if (OnShift) EndShift(); else StartShift(); }
            if (Input.GetKeyDown(KeyCode.F2)) CompleteTask();
        }

        public int RewardForCurrentJob {
            get {
                switch (CurrentJob) {
                    case CityJob.TaxiDriver: return 180;
                    case CityJob.Trucker: return 420;
                    case CityJob.PoliceOfficer: return 260;
                    case CityJob.Mechanic: return 220;
                    case CityJob.Farmer: return 160;
                    case CityJob.Entrepreneur: return 500;
                    default: return 140;
                }
            }
        }

        public void RestoreCompletedTasks(int value) { completedTasks = Mathf.Max(0, value); }\n        public void SetJob(CityJob job) { if (OnShift) EndShift(); CurrentJob = job; }
        public void StartShift() { if (OnShift) return; OnShift = true; ShiftChanged?.Invoke(CurrentJob, true); }
        public void EndShift() { if (!OnShift) return; OnShift = false; ShiftChanged?.Invoke(CurrentJob, false); }
        public bool CompleteTask() {
            if (!OnShift || economy == null) return false;
            int reward = RewardForCurrentJob;
            economy.AddCash(reward);
            completedTasks++;
            TaskPaid?.Invoke(reward);
            return true;
        }
    }
}