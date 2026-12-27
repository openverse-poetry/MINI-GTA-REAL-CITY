using UnityEngine;

namespace MiniGTA {
    public enum WildlifeKind { Wolf, Bear, Fox, Hare, Deer, Boar, Bird }
    public class WildlifeAgent : MonoBehaviour {
        public WildlifeKind kind;
        public float moveSpeed = 2f;
        public float roamRadius = 18f;
        Vector3 home;
        Vector3 destination;
        float chooseTimer;

        public void Initialize(WildlifeKind animal, float speed, float radius) {
            kind = animal; moveSpeed = speed; roamRadius = radius;
            home = transform.position; PickDestination();
        }
        void Update() {
            chooseTimer -= Time.deltaTime;
            Vector3 flat = destination - transform.position; flat.y = 0;
            if (chooseTimer <= 0 || flat.sqrMagnitude < 1.5f) PickDestination();
            if (flat.sqrMagnitude > .1f) {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), Time.deltaTime * 3f);
                transform.position += transform.forward * moveSpeed * Time.deltaTime;
            }
        }
        void PickDestination() {
            Vector2 point = Random.insideUnitCircle * roamRadius;
            destination = home + new Vector3(point.x, 0, point.y);
            chooseTimer = Random.Range(4f, 9f);
        }
    }

    /// <summary>Creates simple placeholder wildlife. Replace primitive visuals with licensed animal prefabs.</summary>
    public class WildlifeSpawner : MonoBehaviour {
        public int animalsToSpawn = 35;
        public Vector2 worldSize = new Vector2(6000, 6000);
        public int seed = 2027;

        [ContextMenu("Spawn Wildlife")]
        public void Spawn() {
            Random.InitState(seed);
            for (int i = 0; i < animalsToSpawn; i++) {
                WildlifeKind kind = (WildlifeKind)Random.Range(0, 7);
                GameObject animal = GameObject.CreatePrimitive(kind == WildlifeKind.Bird ? PrimitiveType.Sphere : PrimitiveType.Capsule);
                animal.name = kind.ToString() + " (placeholder)";
                Vector2 spawnPoint = i < 12 ? Random.insideUnitCircle * 100f : new Vector2(Random.Range(-worldSize.x/2, worldSize.x/2), Random.Range(-worldSize.y/2, worldSize.y/2));\n                animal.transform.position = new Vector3(spawnPoint.x, 1, spawnPoint.y);
                float scale = kind == WildlifeKind.Bear ? 1.5f : (kind == WildlifeKind.Hare ? .55f : 1f);
                animal.transform.localScale = new Vector3(scale, scale, scale);
                WildlifeAgent agent = animal.AddComponent<WildlifeAgent>();
                float speed = kind == WildlifeKind.Hare || kind == WildlifeKind.Fox ? 3.2f : 1.8f;
                agent.Initialize(kind, speed, Random.Range(8f, 28f));
            }
        }
    }
}