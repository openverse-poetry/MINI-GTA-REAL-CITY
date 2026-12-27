using UnityEngine;

namespace MiniGTA {
    /// <summary>Prototype interactions: H hunts a nearby wildlife animal; G fishes near water.</summary>
    public class HuntingFishingSystem : MonoBehaviour {
        public GameEconomy economy;
        public float interactionDistance = 5f;
        public int fishReward = 90;
        public int trophyReward = 180;
        public int fishCaught { get; private set; }
        public int trophiesSold { get; private set; }
        string status = "G near water: fish | H near animal: hunt";
        public string Status { get { return status; } }
        public void RestoreProgress(int fish, int trophies) { fishCaught = Mathf.Max(0, fish); trophiesSold = Mathf.Max(0, trophies); }

        void Update() {
            if (ZavrikGameApp.IsPaused || Cursor.lockState != CursorLockMode.Locked) return;
            if (Input.GetKeyDown(KeyCode.H)) HuntNearby();
            if (Input.GetKeyDown(KeyCode.G)) FishNearby();
        }
        public bool HuntNearby() {
            WildlifeAgent[] animals = FindObjectsOfType<WildlifeAgent>();
            WildlifeAgent nearest = null; float best = interactionDistance;
            foreach (WildlifeAgent animal in animals) {
                float distance = Vector3.Distance(transform.position, animal.transform.position);
                if (distance < best) { best = distance; nearest = animal; }
            }
            if (!nearest) { status = "No animal nearby"; return false; }
            string trophy = nearest.kind.ToString();
            Destroy(nearest.gameObject);
            trophiesSold++;
            if (economy) economy.AddCash(trophyReward);
            status = trophy + " trophy collected: +$" + trophyReward;
            return true;
        }
        public bool FishNearby() {
            Collider[] hits = Physics.OverlapSphere(transform.position, interactionDistance);
            bool nearWater = false;
            foreach (Collider hit in hits) if (hit.name == "River" || hit.transform.root.name.Contains("River")) { nearWater = true; break; }
            if (!nearWater) { status = "Find a river to fish"; return false; }
            fishCaught++;
            if (economy) economy.AddCash(fishReward);
            status = "Fish caught: +$" + fishReward;
            return true;
        }
    }
}