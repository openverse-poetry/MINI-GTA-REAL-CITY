using System.Collections.Generic;
using UnityEngine;

namespace MiniGTA {
    /// <summary>Lightweight 6x6 km placeholder world. Loads terrain tiles around the player.</summary>
    public class WorldChunkStreamer : MonoBehaviour {
        public float worldSizeMeters = 6000f;
        public float chunkSizeMeters = 250f;
        [Range(1,4)] public int loadRadius = 2;
        public int seed = 2028;
        readonly Dictionary<Vector2Int, GameObject> loaded = new Dictionary<Vector2Int, GameObject>();
        Vector2Int lastCenter = new Vector2Int(int.MinValue, int.MinValue);
        Material grass, forest, road, water, trunk, leaves;

        void Awake() {
            grass = Make(new Color(.25f,.42f,.22f));
            forest = Make(new Color(.16f,.31f,.17f));
            road = Make(new Color(.12f,.13f,.14f));
            water = Make(new Color(.12f,.35f,.52f));
            trunk = Make(new Color(.25f,.15f,.08f));
            leaves = Make(new Color(.12f,.34f,.13f));
        }
        Material Make(Color color) {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader); material.color = color; return material;
        }
        void Start() { Refresh(true); }
        void Update() { Refresh(false); }

        void Refresh(bool force) {
            float half = worldSizeMeters * .5f;
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x, -half + 1, half - 1);
            position.z = Mathf.Clamp(position.z, -half + 1, half - 1);
            Vector2Int center = new Vector2Int(Mathf.FloorToInt((position.x + half) / chunkSizeMeters), Mathf.FloorToInt((position.z + half) / chunkSizeMeters));
            if (!force && center == lastCenter) return;
            lastCenter = center;
            for (int x = -loadRadius; x <= loadRadius; x++)
                for (int z = -loadRadius; z <= loadRadius; z++) {
                    Vector2Int key = center + new Vector2Int(x,z);
                    if (!loaded.ContainsKey(key)) loaded.Add(key, BuildChunk(key));
                }
            List<Vector2Int> remove = new List<Vector2Int>();
            foreach (var pair in loaded)
                if (Mathf.Abs(pair.Key.x-center.x) > loadRadius || Mathf.Abs(pair.Key.y-center.y) > loadRadius) remove.Add(pair.Key);
            foreach (Vector2Int key in remove) { Destroy(loaded[key]); loaded.Remove(key); }
        }

        GameObject BuildChunk(Vector2Int key) {
            GameObject root = new GameObject("World Chunk " + key.x + " " + key.y);
            float half = worldSizeMeters * .5f;
            float x = key.x * chunkSizeMeters - half + chunkSizeMeters * .5f;
            float z = key.y * chunkSizeMeters - half + chunkSizeMeters * .5f;
            root.transform.position = new Vector3(x, -.35f, z);
            GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Plane);
            tile.name = "Ground"; tile.transform.SetParent(root.transform, false);
            tile.transform.localScale = Vector3.one * (chunkSizeMeters / 10f);
            bool city = Mathf.Abs(x) < 700 && Mathf.Abs(z) < 700;
            tile.GetComponent<Renderer>().sharedMaterial = city ? grass : forest;
            tile.transform.localPosition = Vector3.zero;
            if (city) {
                CreateRoad(root.transform, new Vector3(0,.08f,0), new Vector3(chunkSizeMeters,.12f,12));
                CreateRoad(root.transform, new Vector3(0,.08f,0), new Vector3(12,.12f,chunkSizeMeters));
            } else {
                Random.State old = Random.state;
                Random.InitState(seed + key.x * 73856093 ^ key.y * 19349663);
                int count = Random.Range(12, 24);
                for (int i=0;i<count;i++) {
                    Vector3 p = new Vector3(Random.Range(-chunkSizeMeters*.46f,chunkSizeMeters*.46f),0,Random.Range(-chunkSizeMeters*.46f,chunkSizeMeters*.46f));
                    if (Mathf.Abs(p.x) < 18 || Mathf.Abs(p.z) < 18) continue;
                    CreateTree(root.transform,p);
                }
                Random.state = old;
                if (Mathf.Abs(key.x-key.y) <= 1 && key.x % 5 == 0) {
                    GameObject river = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    river.name = "River"; river.transform.SetParent(root.transform,false);
                    river.transform.localPosition = new Vector3(0,.03f,0);
                    river.transform.localScale = new Vector3(chunkSizeMeters,.08f,18);
                    river.GetComponent<Renderer>().sharedMaterial = water;
                }
            }
            return root;
        }
        void CreateRoad(Transform parent, Vector3 pos, Vector3 scale) {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name="Road"; obj.transform.SetParent(parent,false); obj.transform.localPosition=pos; obj.transform.localScale=scale;
            obj.GetComponent<Renderer>().sharedMaterial=road;
        }
        void CreateTree(Transform parent, Vector3 pos) {
            GameObject tree = new GameObject("Tree"); tree.transform.SetParent(parent,false); tree.transform.localPosition=pos;
            GameObject stem=GameObject.CreatePrimitive(PrimitiveType.Cylinder); stem.name="Trunk"; stem.transform.SetParent(tree.transform,false); stem.transform.localPosition=new Vector3(0,3,0); stem.transform.localScale=new Vector3(.65f,3,.65f); stem.GetComponent<Renderer>().sharedMaterial=trunk;
            GameObject crown=GameObject.CreatePrimitive(PrimitiveType.Sphere); crown.name="Leaves"; crown.transform.SetParent(tree.transform,false); crown.transform.localPosition=new Vector3(0,7,0); crown.transform.localScale=new Vector3(5,6,5); crown.GetComponent<Renderer>().sharedMaterial=leaves;
        }
        void OnDestroy() {
            foreach (var material in new[]{grass,forest,road,water,trunk,leaves}) if (material) Destroy(material);
        }
    }
}